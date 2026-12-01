using FishingVoyage.Core;
using FishingVoyage.Data;
using UnityEngine;

namespace FishingVoyage.World
{
    /// <summary>Animated wave mesh that follows the player, plus the world layout (zones, islands, buoys).</summary>
    public sealed class Ocean : MonoBehaviour
    {
        public const float WorldRadius = 260f;
        const int Res = 48;
        const float Size = 220f;

        public static Ocean Instance { get; private set; }
        public Transform Follow;

        Mesh mesh;
        Vector3[] baseVerts, verts;
        Material waterMat;
        static readonly Color LakeColor = new(0.12f, 0.38f, 0.42f);
        static readonly Color SeaColor = new(0.05f, 0.35f, 0.6f);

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
            waterMat = Mat.Lit(LakeColor, 0.85f);
            waterMat = new Material(waterMat);
            water.GetComponent<MeshRenderer>().sharedMaterial = waterMat;
            waterObject = water.transform;
        }

        Transform waterObject;

        void BuildWorld()
        {
            var rng = new System.Random(7);
            // Islands
            for (int i = 0; i < 14; i++)
            {
                float a = (float)rng.NextDouble() * Mathf.PI * 2, d = 60 + (float)rng.NextDouble() * 170;
                var pos = new Vector3(Mathf.Cos(a) * d, -2f, Mathf.Sin(a) * d);
                float s = 8 + (float)rng.NextDouble() * 18;
                bool sea = pos.x >= 0;
                Mat.Prim(PrimitiveType.Sphere, transform, pos, new Vector3(s, s * 0.45f, s), Mat.Lit(sea ? new Color(0.86f, 0.8f, 0.6f) : new Color(0.3f, 0.5f, 0.25f)));
                for (int t = 0; t < 3; t++)
                {
                    var tp = pos + new Vector3(((float)rng.NextDouble() - 0.5f) * s * 0.4f, s * 0.2f, ((float)rng.NextDouble() - 0.5f) * s * 0.4f);
                    Mat.Prim(PrimitiveType.Cylinder, transform, tp + Vector3.up * 2, new Vector3(0.5f, 2.5f, 0.5f), Mat.Lit(new Color(0.4f, 0.28f, 0.15f)));
                    Mat.Prim(sea ? PrimitiveType.Sphere : PrimitiveType.Capsule, transform, tp + Vector3.up * 5,
                        sea ? new Vector3(4, 1, 4) : new Vector3(3, 3, 3), Mat.Lit(new Color(0.15f, 0.5f, 0.2f)));
                }
            }
            // Zone border buoys along x = 0
            for (float z = -WorldRadius; z <= WorldRadius; z += 20)
            {
                var b = Mat.Prim(PrimitiveType.Capsule, transform, new Vector3(0, 0.3f, z), new Vector3(0.8f, 0.7f, 0.8f), Mat.Glow(new Color(1f, 0.35f, 0.1f), 0.6f));
                b.AddComponent<Bobbing>();
            }
            // Distant boundary mountains
            for (int i = 0; i < 36; i++)
            {
                float a = i / 36f * Mathf.PI * 2;
                var p = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * (WorldRadius + 60);
                float h = 40 + (float)rng.NextDouble() * 50;
                Mat.Prim(PrimitiveType.Cube, transform, p, new Vector3(70, h, 70), Mat.Lit(new Color(0.35f, 0.4f, 0.45f)), Quaternion.Euler(0, a * Mathf.Rad2Deg + 45, 45));
            }
        }

        void Update()
        {
            float t = Time.time;
            Vector3 center = Follow ? Follow.position : Vector3.zero;
            float cell = Size / Res;
            center = new Vector3(Mathf.Round(center.x / cell) * cell, 0, Mathf.Round(center.z / cell) * cell);
            waterObject.position = center;
            for (int i = 0; i < verts.Length; i++)
            {
                var v = baseVerts[i];
                v.y = WaveHeight(v.x + center.x, v.z + center.z, t);
                verts[i] = v;
            }
            mesh.vertices = verts;
            mesh.RecalculateNormals();

            if (Follow)
            {
                var target = ZoneAt(Follow.position) == Habitat.Freshwater ? LakeColor : SeaColor;
                waterMat.color = Color.Lerp(waterMat.color, target, Time.deltaTime * 0.8f);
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
