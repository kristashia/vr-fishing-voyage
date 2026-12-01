using FishingVoyage.Core;
using FishingVoyage.Data;
using UnityEngine;

namespace FishingVoyage.World
{
    /// <summary>Animated wave mesh that follows the player, plus the world layout (zones, islands, buoys).</summary>
    public sealed class Ocean : MonoBehaviour
    {
        public const float WorldRadius = 260f;
        const int Res = 160;
        const float Size = 220f;

        public static Ocean Instance { get; private set; }
        public Transform Follow;

        Mesh mesh;
        Vector3[] baseVerts, verts;
        Material waterMat;
        static readonly Color LakeColor = new(0.1f, 0.42f, 0.45f);
        static readonly Color SeaColor = new(0.05f, 0.45f, 0.65f);

        public static float WaveHeight(float x, float z, float t) =>
            0.18f * Mathf.Sin(x * 0.11f + t * 1.1f) + 0.12f * Mathf.Sin(z * 0.17f + t * 0.8f) + 0.06f * Mathf.Sin((x + z) * 0.35f + t * 2.1f);

        public static Habitat ZoneAt(Vector3 p) => p.x < 0 ? Habitat.Freshwater : Habitat.Saltwater;
        public static string ZoneName(Habitat h) => h == Habitat.Freshwater ? "Mirror Lake (freshwater)" : "Coral Bay (saltwater)";

        void Awake()
        {
            Instance = this;
            BuildWaterMesh();
            BuildWorld();
        }

        void BuildWaterMesh()
        {
            mesh = new Mesh { name = "Ocean" };
            mesh.MarkDynamic();
            baseVerts = new Vector3[(Res + 1) * (Res + 1)];
            var tris = new int[Res * Res * 6];
            for (int z = 0, i = 0; z <= Res; z++)
                for (int x = 0; x <= Res; x++, i++)
                    baseVerts[i] = new Vector3((x / (float)Res - 0.5f) * Size, 0, (z / (float)Res - 0.5f) * Size);
            for (int z = 0, t = 0; z < Res; z++)
                for (int x = 0; x < Res; x++)
                {
                    int i = z * (Res + 1) + x;
                    tris[t++] = i; tris[t++] = i + Res + 1; tris[t++] = i + 1;
                    tris[t++] = i + 1; tris[t++] = i + Res + 1; tris[t++] = i + Res + 2;
                }
            verts = (Vector3[])baseVerts.Clone();
            mesh.vertices = verts;
            mesh.triangles = tris;
            mesh.RecalculateNormals();
            mesh.bounds = new Bounds(Vector3.zero, new Vector3(Size, 4, Size));

            var water = new GameObject("Water", typeof(MeshFilter), typeof(MeshRenderer));
            water.transform.SetParent(transform, false);
            water.GetComponent<MeshFilter>().sharedMesh = mesh;
            waterMat = new Material(Shader.Find("FV/Water"));
            water.GetComponent<MeshRenderer>().sharedMaterial = waterMat;
            waterObject = water.transform;
        }

        Transform waterObject;

        void BuildWorld()
        {
            var rng = new System.Random(7);
            for (int i = 0; i < 16; i++)
            {
                float a = (float)rng.NextDouble() * Mathf.PI * 2, d = 55 + (float)rng.NextDouble() * 175;
                var pos = new Vector3(Mathf.Cos(a) * d, 0, Mathf.Sin(a) * d);
                Scenery.Island(transform, pos, 8 + (float)rng.NextDouble() * 16, pos.x >= 0, rng);
            }
            for (float z = -WorldRadius; z <= WorldRadius; z += 20)
                Scenery.Buoy(transform, new Vector3(0, 0, z)).AddComponent<Bobbing>();
            for (int i = 0; i < 30; i++)
            {
                float a = i / 30f * Mathf.PI * 2 + (float)rng.NextDouble() * 0.1f;
                var p = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * (WorldRadius + 70 + (float)rng.NextDouble() * 40);
                Scenery.Mountain(transform, p, 45 + (float)rng.NextDouble() * 30, 45 + (float)rng.NextDouble() * 60, rng);
            }
        }

        void Update()
        {
            float t = Time.time;
            Vector3 center = Follow ? Follow.position : Vector3.zero;
            float cell = Size / Res;
            center = new Vector3(Mathf.Round(center.x / cell) * cell, 0, Mathf.Round(center.z / cell) * cell);
            waterObject.position = center;
            Shader.SetGlobalFloat("_WaveTime", t);

            if (Follow)
            {
                bool lake = ZoneAt(Follow.position) == Habitat.Freshwater;
                float k = Time.deltaTime * 0.8f;
                waterMat.SetColor("_ShallowColor", Color.Lerp(waterMat.GetColor("_ShallowColor"), lake ? LakeColor : SeaColor, k));
                waterMat.SetColor("_DeepColor", Color.Lerp(waterMat.GetColor("_DeepColor"), lake ? new Color(0.02f, 0.16f, 0.2f) : new Color(0.01f, 0.1f, 0.3f), k));
            }
        }
    }

    public sealed class Bobbing : MonoBehaviour
    {
        Vector3 start;
        void Start() => start = transform.position;
        void Update()
        {
            var p = start;
            p.y = start.y + Ocean.WaveHeight(start.x, start.z, Time.time);
            transform.position = p;
        }
    }
}
