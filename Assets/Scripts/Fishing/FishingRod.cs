using FishingVoyage.Core;
using FishingVoyage.Data;
using FishingVoyage.Player;
using FishingVoyage.UI;
using FishingVoyage.World;
using UnityEngine;

namespace FishingVoyage.Fishing
{
    /// <summary>Cast → wait → bite → reel (tension mini-game) → catch → learn → release.</summary>
    public sealed class FishingRod : MonoBehaviour
    {
        enum State { Idle, Casting, Waiting, Bite, Reeling, Showing }

        const float CastDistance = 10f;
        State state;
        Transform tip, bobber;
        LineRenderer line;
        Vector3 castFrom, castTo;
        float timer, tension, progress, fishStrength;
        FishingSpot spot;
        FishSpecies hooked;
        float hookedLength, nextTick;
        GameObject shownFish;
        FishCard card;
        Transform head;

        public void Init(Transform headTransform)
        {
            head = headTransform;
            var rod = Mat.Prim(PrimitiveType.Cylinder, transform, new Vector3(0, 0, 0.6f), new Vector3(0.025f, 0.65f, 0.025f),
                Mat.Lit(new Color(0.25f, 0.18f, 0.1f)), Quaternion.Euler(70, 0, 0));
            Mat.Prim(PrimitiveType.Cylinder, transform, new Vector3(0, -0.02f, 0.05f), new Vector3(0.05f, 0.05f, 0.05f), Mat.Lit(Color.gray), Quaternion.Euler(0, 0, 90));
            tip = new GameObject("Tip").transform;
            tip.SetParent(rod.transform, false);
            tip.localPosition = new Vector3(0, 1f, 0);

            bobber = new GameObject("Bobber").transform;
            Mat.Prim(PrimitiveType.Sphere, bobber, new Vector3(0, 0.04f, 0), Vector3.one * 0.12f, Mat.Glow(new Color(1f, 0.15f, 0.1f), 1.5f));
            Mat.Prim(PrimitiveType.Sphere, bobber, new Vector3(0, -0.02f, 0), Vector3.one * 0.11f, Mat.Lit(Color.white));
            bobber.gameObject.SetActive(false);

            line = gameObject.AddComponent<LineRenderer>();
            line.positionCount = 2;
            line.startWidth = line.endWidth = 0.006f;
            line.material = Mat.Unlit(new Color(0.9f, 0.9f, 0.9f));
            line.enabled = false;

            card = FishCard.Create(head);
            SetIdle();
        }

        void SetIdle()
        {
            state = State.Idle;
            bobber.gameObject.SetActive(false);
            line.enabled = false;
            Hud.Instance.ShowMeters(false);
            if (BoatController.Instance) BoatController.Instance.InputLocked = false;
        }

        void Update()
        {
            var boatPos = BoatController.Instance.transform.position;
            var zone = Ocean.ZoneAt(boatPos);
            Hud.Instance.SetZone(Ocean.ZoneName(zone), zone);
            bool press = GameInput.ActionPressed;
            bool held = GameInput.ActionHeld;

            switch (state)
            {
                case State.Idle:
                    var nearestSpot = FishingSpotManager.Instance.Nearest(boatPos, out float dist);
                    Hud.Instance.SetTarget(nearestSpot && dist >= CastDistance + FishingSpot.Radius ? nearestSpot.transform.position : null);
                    Hud.Instance.SetStatus(dist < CastDistance + FishingSpot.Radius
                        ? $"A glowing spot is in range! {GameInput.ActionHint} to cast."
                        : $"Sail to a glowing spot ({dist:0} m away). {GameInput.SteerHint}.");
                    if (press) Cast();
                    break;

                case State.Casting:
                    timer += Time.deltaTime / 0.8f;
                    var p = Vector3.Lerp(castFrom, castTo, timer);
                    p.y += Mathf.Sin(Mathf.Clamp01(timer) * Mathf.PI) * 3f;
                    bobber.position = p;
                    if (timer >= 1f) Landed();
                    break;

                case State.Waiting:
                    FloatBobber(0);
                    timer -= Time.deltaTime;
                    if (press) { Hud.Instance.Toast("Reeled in early — nothing bit."); SetIdle(); break; }
                    if (spot == null) { if (timer <= 0) { Hud.Instance.Toast("No fish here. Cast into a glowing spot!"); SetIdle(); } break; }
                    if (timer <= 0) { Debug.Log("[Fishing] Bite"); state = State.Bite; timer = 1.6f; GameInput.Haptic(0.9f, 0.3f); SoundFx.Play(SoundFx.Plink); Fx.Ripple(bobber.position, Color.white, 1.5f, 0.6f); Hud.Instance.Toast($"BITE! Quick, {GameInput.ActionHint}!", 1.6f); }
                    break;

                case State.Bite:
                    FloatBobber(-0.25f + Mathf.Sin(Time.time * 30f) * 0.08f);
                    timer -= Time.deltaTime;
                    if (press) StartReeling();
                    else if (timer <= 0) { Hud.Instance.Toast("Too slow — the fish got away."); spot = null; SetIdle(); }
                    break;

                case State.Reeling:
                    Reel(held);
                    break;

                case State.Showing:
                    if (shownFish)
                    {
                        timer += Time.deltaTime;
                        var target = head.position + Vector3.ProjectOnPlane(head.forward, Vector3.up).normalized * 1.4f + Vector3.up * 0.3f - Vector3.Cross(Vector3.up, head.forward).normalized * 0.25f;
                        shownFish.transform.position = Vector3.Lerp(shownFish.transform.position, target, Time.deltaTime * 3f);
                        shownFish.transform.Rotate(0, 40f * Time.deltaTime, 0, Space.World);
                    }
                    if (timer > 0.8f && (GameInput.Confirm.WasPressedThisFrame() || press)) Release();
                    break;
            }

            if (line.enabled) { line.SetPosition(0, tip.position); line.SetPosition(1, bobber.position + Vector3.up * 0.06f); }
            if (GameInput.Menu.WasPressedThisFrame()) FindAnyObjectByType<FishpediaPanel>(FindObjectsInactive.Include)?.Toggle();
        }

        void Cast()
        {
            var dir = Vector3.ProjectOnPlane(head.forward, Vector3.up).normalized;
            castFrom = tip.position;
            castTo = new Vector3(castFrom.x, 0, castFrom.z) + dir * CastDistance;
            var nearest = FishingSpotManager.Instance.Nearest(castFrom, out float dist);
            if (nearest && dist < CastDistance + FishingSpot.Radius)
                castTo = new Vector3(nearest.transform.position.x, 0, nearest.transform.position.z);
            castTo.y = Ocean.WaveHeight(castTo.x, castTo.z, Time.time);
            bobber.gameObject.SetActive(true);
            line.enabled = true;
            timer = 0;
            state = State.Casting;
            GameInput.Haptic(0.3f, 0.1f);
            Hud.Instance.SetTarget(null);
            SoundFx.Play(SoundFx.Cast, 0.6f);
            Hud.Instance.SetStatus("Casting…");
        }

        void Landed()
        {
            spot = FishingSpotManager.Instance.SpotAt(castTo);
            Fx.Splash(bobber.position, 0.35f);
            state = State.Waiting;
            timer = spot ? Random.Range(1.5f, 5f) : 2f;
            if (BoatController.Instance) BoatController.Instance.InputLocked = true;
            Hud.Instance.SetStatus(spot ? "Waiting for a bite… keep still." : "Hmm, this water looks empty…");
        }

        void FloatBobber(float dip)
        {
            var p = bobber.position;
            p.y = Ocean.WaveHeight(p.x, p.z, Time.time) + dip;
            bobber.position = p;
        }

        void StartReeling()
        {
            hooked = FishDatabase.Pick(spot.Habitat, Random.value);
            hookedLength = Mathf.Lerp(hooked.MinLengthCm, hooked.MaxLengthCm, Mathf.Pow(Random.value, 1.6f));
            fishStrength = 0.35f + 0.15f * (int)hooked.Rarity + 0.25f * Mathf.InverseLerp(0, 300, hookedLength);
            tension = 0.2f; progress = 0.1f;
            state = State.Reeling;
            Hud.Instance.ShowMeters(true);
            Hud.Instance.SetStatus($"{GameInput.HoldHint} to reel. Let go when the line turns red or it will snap!");
        }

        void Reel(bool reeling)
        {
            float pull = fishStrength * (0.4f + 1.2f * Mathf.PerlinNoise(Time.time * 1.3f, 0.5f));
            if (reeling)
            {
                progress += (0.22f - 0.08f * pull) * Time.deltaTime;
                tension += (0.15f + 0.45f * pull) * Time.deltaTime;
            }
            else
            {
                progress -= 0.04f * pull * Time.deltaTime;
                tension -= 0.45f * Time.deltaTime;
            }
            tension = Mathf.Clamp01(tension); progress = Mathf.Clamp01(progress);
            Hud.Instance.SetMeters(tension, progress);
            GameInput.Haptic(tension * 0.6f, 0.05f);

            var toBoat = (tip.position - bobber.position); toBoat.y = 0;
            bobber.position += toBoat.normalized * (reeling ? 0.6f : -0.2f) * Time.deltaTime + Random.insideUnitSphere * pull * 0.02f;
            FloatBobber(-0.15f);

            if (reeling && Time.time > nextTick) { nextTick = Time.time + 0.09f; SoundFx.Play(SoundFx.Tick, 0.35f, 0.9f + tension * 0.5f); }
            if (Random.value < Time.deltaTime * 2f) Fx.Ripple(bobber.position, Color.white, 1f, 0.5f);
            if (tension >= 1f) { Debug.Log("[Fishing] Snap"); SoundFx.Play(SoundFx.Snap); Hud.Instance.Toast("SNAP! The line broke. Try again."); SetIdle(); }
            else if (progress >= 1f) Catch();
        }

        void Catch()
        {
            Debug.Log($"[Fishing] Caught {hooked.CommonName}");
            bool isNew = Fishpedia.Record(hooked, hookedLength);
            shownFish = FishModel.Build(hooked, hookedLength, null);
            shownFish.transform.position = bobber.position;
            Fx.Splash(bobber.position, 1.2f);
            SoundFx.Play(SoundFx.Fanfare, 0.7f);
            FishingSpotManager.Instance.Consume(spot);
            spot = null;
            line.enabled = false;
            bobber.gameObject.SetActive(false);
            Hud.Instance.ShowMeters(false);
            Hud.Instance.SetStatus("");
            card.Show(hooked, hookedLength, isNew);
            GameInput.Haptic(1f, 0.4f);
            timer = 0;
            state = State.Showing;
        }

        void Release()
        {
            card.Hide();
            if (shownFish) { Fx.Splash(bobber.position, 0.8f); Destroy(shownFish); }
            Hud.Instance.Toast($"You released the {hooked.CommonName}. Fishpedia {Fishpedia.Count}/{FishDatabase.All.Count}");
            SetIdle();
        }
    }
}
