using System.Collections.Generic;
using FishingVoyage.Core;
using FishingVoyage.Data;
using FishingVoyage.World;
using UnityEngine;

namespace FishingVoyage.Fishing
{
    /// <summary>A glowing "puddle" on the water where fish bite. Visible from afar thanks to a light beam.</summary>
    public sealed class FishingSpot : MonoBehaviour
    {
        public const float Radius = 3.5f;
        public Habitat Habitat { get; private set; }

        Transform ring, pool;
        Material ringMat, poolMat;
        Color baseColor;
        float phase, nextJump;

        public void Init(Habitat habitat)
        {
            Habitat = habitat;
            baseColor = habitat == Habitat.Freshwater ? new Color(0.25f, 1f, 0.85f, 1f) : new Color(1f, 0.78f, 0.25f, 1f);
            phase = Random.value * 10f;
            nextJump = Time.time + Random.Range(2f, 6f);
            pool = Fx.Disc(transform, baseColor * 0.6f, Radius * 2.6f, 3).transform;
            poolMat = pool.GetComponent<MeshRenderer>().sharedMaterial;
            ring = Fx.Disc(transform, baseColor * 1.6f, Radius * 2, 1, 0.08f).transform;
            ringMat = ring.GetComponent<MeshRenderer>().sharedMaterial;
            Fx.Disc(transform, baseColor * 1.2f, Radius * 2.1f, 1, 0.05f);
            Fx.Beam(transform, new Color(baseColor.r, baseColor.g, baseColor.b, 0.35f), 1.6f, 34f);
            Fx.Sparkles(transform, baseColor * 2f, Radius * 0.8f);
        }

        void Update()
        {
            var p = transform.position;
            p.y = Ocean.WaveHeight(p.x, p.z, Time.time) + 0.05f;
            transform.position = p;
            float pulse = Mathf.Repeat(Time.time * 0.45f + phase, 1f);
            ring.localScale = Vector3.one * Radius * 2 * (0.25f + pulse * 0.9f);
            var c = baseColor * 1.6f; c.a = 1 - pulse; ringMat.SetColor("_BaseColor", c);
            var pc = baseColor * 0.6f; pc.a = 0.55f + 0.2f * Mathf.Sin(Time.time * 2f + phase); poolMat.SetColor("_BaseColor", pc);
            if (Time.time > nextJump) { nextJump = Time.time + Random.Range(4f, 9f); StartCoroutine(Jump()); }
        }

        System.Collections.IEnumerator Jump()
        {
            var species = FishDatabase.Pick(Habitat, Random.value * 0.7f);
            var fish = FishModel.Build(species, Mathf.Lerp(species.MinLengthCm, species.MaxLengthCm, 0.4f), transform);
            float a = Random.value * Mathf.PI * 2, r = Random.Range(0.5f, Radius * 0.7f);
            var dir = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            var start = new Vector3(Mathf.Sin(a) * r, -0.2f, -Mathf.Cos(a) * r) - dir * 0.8f;
            var end = start + dir * 1.6f;
            Fx.Splash(transform.TransformPoint(start + Vector3.up * 0.2f), 0.5f);
            for (float t = 0; t < 1f; t += Time.deltaTime / 0.8f)
            {
                if (!fish) yield break;
                var pos = Vector3.Lerp(start, end, t) + Vector3.up * Mathf.Sin(t * Mathf.PI) * 1.3f;
                var vel = (end - start) + Vector3.up * Mathf.Cos(t * Mathf.PI) * 1.3f * Mathf.PI;
                fish.transform.localPosition = pos;
                fish.transform.localRotation = Quaternion.LookRotation(vel);
                yield return null;
            }
            Fx.Splash(transform.TransformPoint(end + Vector3.up * 0.2f), 0.6f);
            Destroy(fish);
        }
    }

    /// <summary>Keeps a set of fishing spots alive in both zones and respawns them after a catch.</summary>
    public sealed class FishingSpotManager : MonoBehaviour
    {
        public static FishingSpotManager Instance { get; private set; }
        public Transform Player;
        const int SpotsPerZone = 6;
        readonly List<FishingSpot> spots = new();

        void Awake() => Instance = this;

        void Start()
        {
            for (int i = 0; i < SpotsPerZone; i++) { Spawn(Habitat.Freshwater, true); Spawn(Habitat.Saltwater, true); }
        }

        void Spawn(Habitat habitat, bool initial)
        {
            Vector3 pos = Vector3.zero;
            for (int attempt = 0; attempt < 30; attempt++)
            {
                float d = Random.Range(initial ? 15f : 40f, Ocean.WorldRadius - 20f);
                float a = Random.Range(-80f, 80f) * Mathf.Deg2Rad + (habitat == Habitat.Freshwater ? Mathf.PI : 0f);
                pos = new Vector3(Mathf.Cos(a) * d, 0, Mathf.Sin(a) * d);
                if (Mathf.Abs(pos.x) < 8f) continue;
                if (Player && Vector3.Distance(pos, Player.position) < 25f) continue;
                bool clash = false;
                foreach (var s in spots) if (Vector3.Distance(s.transform.position, pos) < 25f) { clash = true; break; }
                if (!clash) break;
            }
            var go = new GameObject($"FishingSpot_{habitat}");
            go.transform.SetParent(transform, false);
            go.transform.position = pos;
            var spot = go.AddComponent<FishingSpot>();
            spot.Init(habitat);
            spots.Add(spot);
        }

        public FishingSpot SpotAt(Vector3 p)
        {
            foreach (var s in spots)
            {
                var d = s.transform.position - p; d.y = 0;
                if (d.magnitude <= FishingSpot.Radius + 0.5f) return s;
            }
            return null;
        }

        public FishingSpot Nearest(Vector3 p, out float distance)
        {
            FishingSpot best = null; distance = float.MaxValue;
            foreach (var s in spots)
            {
                float d = Vector3.Distance(s.transform.position, p);
                if (d < distance) { distance = d; best = s; }
            }
            return best;
        }

        public void Consume(FishingSpot spot)
        {
            spots.Remove(spot);
            var habitat = spot.Habitat;
            Destroy(spot.gameObject);
            Spawn(habitat, false);
        }
    }
}
