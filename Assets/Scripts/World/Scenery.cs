using System.Collections.Generic;
using FishingVoyage.Core;
using UnityEngine;

namespace FishingVoyage.World
{
    /// <summary>Procedural low-poly islands, trees, mountains and buoys.</summary>
    public static class Scenery
    {
        static Material vertexMat;
        static Material VMat => vertexMat ??= Mat.VertexLit(0.1f);

        static readonly Color Sand = new(0.9f, 0.82f, 0.6f), Grass = new(0.32f, 0.58f, 0.25f), DarkGrass = new(0.2f, 0.42f, 0.2f),
            Rock = new(0.45f, 0.44f, 0.46f), DarkRock = new(0.3f, 0.31f, 0.36f), Snow = new(0.96f, 0.97f, 1f);

        public static void Island(Transform parent, Vector3 pos, float size, bool tropical, System.Random rng)
        {
            int seed = rng.Next();
            var mesh = MeshKit.Mound(seed, 18, 6, size, size * (tropical ? 0.28f : 0.45f), (h, ny) =>
            {
                if (h < 0.22f) return Sand;
                if (ny < 0.55f && !tropical) return Color.Lerp(Rock, DarkRock, h);
                return Color.Lerp(Grass, DarkGrass, h + ny * 0.2f - 0.3f);
            }, 0.3f);
            var go = Mat.MeshObject("Island", parent, mesh, VMat);
            go.transform.localPosition = pos + Vector3.down * 0.6f;
            int trees = 3 + rng.Next(5);
            for (int i = 0; i < trees; i++)
            {
                float a = (float)rng.NextDouble() * Mathf.PI * 2, d = (float)rng.NextDouble() * size * 0.45f;
                float h = size * (tropical ? 0.28f : 0.45f) * Mathf.Pow(Mathf.Cos(d / size * Mathf.PI * 0.5f), 2f) * 0.85f;
                var tp = pos + new Vector3(Mathf.Cos(a) * d, h - 0.6f, Mathf.Sin(a) * d);
                var tree = tropical ? Palm(rng) : Pine(rng);
                tree.transform.SetParent(go.transform.parent, false);
                tree.transform.localPosition = tp;
                tree.transform.localRotation = Quaternion.Euler(0, (float)rng.NextDouble() * 360f, 0);
            }
            if (!tropical)
                for (int i = 0; i < 3; i++)
                {
                    float a = (float)rng.NextDouble() * Mathf.PI * 2;
                    var rock = Mat.MeshObject("Rock", parent, MeshKit.Mound(rng.Next(), 7, 2, 1.2f, 1.1f, (h, ny) => Color.Lerp(DarkRock, Rock, ny), 0.4f), VMat);
                    rock.transform.localPosition = pos + new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * size * 0.95f + Vector3.down * 0.3f;
                }
        }

        public static GameObject Pine(System.Random rng)
        {
            float h = 4f + (float)rng.NextDouble() * 3f;
            var meshes = new List<CombineInstance>();
            var bark = new Color(0.36f, 0.24f, 0.14f);
            meshes.Add(Ci(Cone(0.25f, h * 0.35f, 6, bark, bark), Vector3.zero));
            for (int i = 0; i < 4; i++)
            {
                float y = h * (0.22f + i * 0.2f), r = h * (0.3f - i * 0.06f);
                var green = Color.Lerp(new Color(0.12f, 0.36f, 0.2f), new Color(0.22f, 0.5f, 0.26f), i / 3f);
                meshes.Add(Ci(Cone(r, h * 0.35f, 9, MeshKit.Shade(green, 0.7f), green), new Vector3(0, y, 0)));
            }
            return Combine("Pine", meshes);
        }

        public static GameObject Palm(System.Random rng)
        {
            float h = 5f + (float)rng.NextDouble() * 2.5f, lean = 0.6f + (float)rng.NextDouble() * 0.8f;
            var meshes = new List<CombineInstance>();
            var trunk = MeshKit.Loft(8, 7, t => t * h, (t, a) => new Vector2(Mathf.Cos(a) * Mathf.Lerp(0.28f, 0.16f, t) + lean * t * t, Mathf.Sin(a) * Mathf.Lerp(0.28f, 0.16f, t)),
                (t, a, p) => Mathf.Repeat(t * 9f, 1f) < 0.25f ? new Color(0.42f, 0.3f, 0.18f) : new Color(0.55f, 0.42f, 0.27f), false);
            meshes.Add(Ci(trunk, Vector3.zero, Quaternion.Euler(-90, 0, 0)));
            var top = new Vector3(lean, h, 0);
            for (int i = 0; i < 7; i++)
            {
                var rot = Quaternion.Euler(0, i * 360f / 7f + (float)rng.NextDouble() * 15f, 0);
                var leaf = new List<Vector3>();
                int n = 6; float len = 2.6f;
                for (int k = 0; k <= n; k++) { float t = k / (float)n; leaf.Add(new Vector3(-Mathf.Sin(t * Mathf.PI) * 0.45f, -t * t * 1.4f, t * len)); }
                for (int k = n - 1; k > 0; k--) { float t = k / (float)n; leaf.Add(new Vector3(Mathf.Sin(t * Mathf.PI) * 0.45f, -t * t * 1.4f, t * len)); }
                meshes.Add(Ci(MeshKit.Polygon(leaf, Color.Lerp(new Color(0.18f, 0.5f, 0.2f), new Color(0.3f, 0.62f, 0.22f), (float)rng.NextDouble())), top, rot));
            }
            return Combine("Palm", meshes);
        }

        public static void Mountain(Transform parent, Vector3 pos, float radius, float height, System.Random rng)
        {
            var mesh = MeshKit.Mound(rng.Next(), 14, 7, radius, height, (h, ny) =>
            {
                if (h > 0.7f && ny > 0.35f) return Snow;
                if (h < 0.25f && ny > 0.6f) return DarkGrass;
                return Color.Lerp(DarkRock, Rock, ny * 0.8f + h * 0.3f);
            }, 0.45f);
            var go = Mat.MeshObject("Mountain", parent, mesh, VMat);
            go.transform.localPosition = pos + Vector3.down * 2f;
        }

        public static GameObject Buoy(Transform parent, Vector3 pos)
        {
            var root = new GameObject("Buoy").transform;
            root.SetParent(parent, false);
            root.localPosition = pos;
            var red = new Color(0.95f, 0.3f, 0.12f); var white = new Color(0.95f, 0.95f, 0.95f);
            var body = MeshKit.Loft(10, 12, t => t * 1.6f - 0.4f, (t, a) => { float r = t < 0.5f ? 0.5f : Mathf.Lerp(0.5f, 0.12f, (t - 0.5f) * 2f); return new Vector2(Mathf.Cos(a) * r, Mathf.Sin(a) * r); },
                (t, a, p) => t > 0.35f && t < 0.55f ? white : red);
            var go = Mat.MeshObject("Body", root, body, VMat);
            go.transform.localRotation = Quaternion.Euler(-90, 0, 0);
            Mat.Prim(PrimitiveType.Sphere, root, new Vector3(0, 1.3f, 0), Vector3.one * 0.18f, Mat.Glow(new Color(1f, 0.6f, 0.2f), 4f));
            return root.gameObject;
        }

        static Mesh Cone(float r, float h, int sides, Color bottom, Color top) =>
            MeshKit.Loft(1, sides, t => t * h, (t, a) => new Vector2(Mathf.Cos(a) * r * (1 - t), Mathf.Sin(a) * r * (1 - t)), (t, a, p) => Color.Lerp(bottom, top, t), true);

        static CombineInstance Ci(Mesh m, Vector3 pos, Quaternion? rot = null)
        {
            // Cone/loft meshes are built along +Z; stand them upright.
            var r = rot ?? Quaternion.Euler(-90, 0, 0);
            return new CombineInstance { mesh = m, transform = Matrix4x4.TRS(pos, r, Vector3.one) };
        }

        static GameObject Combine(string name, List<CombineInstance> parts)
        {
            var mesh = new Mesh();
            mesh.CombineMeshes(parts.ToArray(), true, true);
            var go = Mat.MeshObject(name, null, mesh, VMat);
            var m = new Material(VMat); m.SetFloat("_Cull", 0);
            go.GetComponent<MeshRenderer>().sharedMaterial = m;
            return go;
        }
    }
}
