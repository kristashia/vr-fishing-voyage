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

        Transform ring;
        Material ringMat;
        Color baseColor;
        float phase;

        public void Init(Habitat habitat)
        {
            Habitat = habitat;
            baseColor = habitat == Habitat.Freshwater ? new Color(0.2f, 1f, 0.85f, 0.45f) : new Color(1f, 0.8f, 0.2f, 0.45f);
            phase = Random.value * 10f;
            ringMat = Mat.Transparent(baseColor, true);
            Mat.Prim(PrimitiveType.Cylinder, transform, Vector3.zero, new Vector3(Radius * 2, 0.02f, Radius * 2), ringMat);
            ring = Mat.Prim(PrimitiveType.Cylinder, transform, Vector3.zero, new Vector3(Radius * 2, 0.01f, Radius * 2),
                Mat.Transparent(new Color(baseColor.r, baseColor.g, baseColor.b, 0.6f), true)).transform;
            Mat.Prim(PrimitiveType.Cylinder, transform, new Vector3(0, 15f, 0), new Vector3(0.6f, 15f, 0.6f),
                Mat.Transparent(new Color(baseColor.r, baseColor.g, baseColor.b, 0.18f), true));
            for (int i = 0; i < 5; i++)
            {
                var bubble = Mat.Prim(PrimitiveType.Sphere, transform, Vector3.zero, Vector3.one * 0.15f, Mat.Transparent(new Color(1, 1, 1, 0.6f)));
                bubble.AddComponent<Bubble>().Init(Radius * 0.7f);
            }
        }

        void Update()
        {
            var p = transform.position;
            p.y = Ocean.WaveHeight(p.x, p.z, Time.time) + 0.05f;
            transform.position = p;
            float pulse = Mathf.Repeat(Time.time * 0.5f + phase, 1f);
            ring.localScale = new Vector3(Radius * 2 * (0.3f + pulse), 0.01f, Radius * 2 * (0.3f + pulse));
            var c = baseColor; c.a = 0.35f + 0.15f * Mathf.Sin(Time.time * 2f + phase);
            ringMat.color = c;
        }
    }

    sealed class Bubble : MonoBehaviour
    {
        float radius, t, speed;
        Vector3 offset;
        public void Init(float r) { radius = r; Reset(); t = Random.value; }
        void Reset() { offset = Random.insideUnitSphere * radius; offset.y = 0; speed = 0.5f + Random.value; t = 0; }
        void Update()
        {
            t += Time.deltaTime * speed;
            if (t > 1f) Reset();
            transform.localPosition = offset + Vector3.up * (t * 0.3f);
            transform.localScale = Vector3.one * (0.15f * (1 - t));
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
