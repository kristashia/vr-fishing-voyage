using System.Collections.Generic;
using FishingVoyage.Core;
using FishingVoyage.Data;
using UnityEngine;

namespace FishingVoyage.Fishing
{
    /// <summary>Builds a smooth procedural fish mesh with species-specific shape, colours and markings.</summary>
    public static class FishModel
    {
        enum Pattern { Bars, LateralStripe, Spots, Plain, Bands, Blotches }

        static Pattern PatternFor(string id) => id switch
        {
            "bluegill" => Pattern.Bars,
            "largemouth_bass" => Pattern.LateralStripe,
            "rainbow_trout" => Pattern.Spots,
            "northern_pike" => Pattern.Spots,
            "atlantic_salmon" => Pattern.Spots,
            "clownfish" => Pattern.Bands,
            "coelacanth" => Pattern.Blotches,
            "pufferfish" => Pattern.Spots,
            _ => Pattern.Plain,
        };

        static float Hash(float x, float y) => Mathf.Repeat(Mathf.Sin(x * 127.1f + y * 311.7f) * 43758.55f, 1f);

        public static GameObject Build(FishSpecies s, float lengthCm, Transform parent)
        {
            var root = new GameObject(s.CommonName);
            root.transform.SetParent(parent, false);
            float len = Mathf.Clamp(lengthCm / 100f, 0.18f, 1.6f);
            var body = new Color(s.BodyR, s.BodyG, s.BodyB);
            var accent = new Color(s.StripeR, s.StripeG, s.StripeB);
            var belly = Color.Lerp(body, new Color(0.9f, 0.88f, 0.8f), 0.55f);
            var back = MeshKit.Shade(body, 0.55f);
            bool round = s.Id == "pufferfish";
            float height = len / (2.6f * s.Slenderness) * (round ? 1.6f : 1f);
            float width = height * (round ? 0.85f : 0.42f);
            var pattern = PatternFor(s.Id);
            float half = len * 0.5f;

            float Profile(float t) => round ? Mathf.Pow(Mathf.Sin(Mathf.PI * Mathf.Lerp(0.08f, 1f, t)), 0.6f) * 0.95f + 0.05f
                                            : Mathf.Pow(Mathf.Sin(Mathf.PI * Mathf.Lerp(0.04f, 1f, Mathf.Pow(t, 0.75f))), 0.8f) * 0.95f + 0.05f;

            Color BodyColor(float t, float a, Vector3 p)
            {
                float side = Mathf.Sin(a);                       // -1 belly … +1 back
                var c = Color.Lerp(belly, body, Mathf.SmoothStep(0, 1, side * 0.9f + 0.55f));
                c = Color.Lerp(c, back, Mathf.SmoothStep(0, 1, side * 1.6f - 0.6f));
                float u = t * 10f;
                switch (pattern)
                {
                    case Pattern.Bars: if (side > -0.4f && Mathf.Repeat(u * 0.8f, 1f) < 0.32f && t > 0.15f && t < 0.8f) c = Color.Lerp(c, back, 0.55f);
                        if (t > 0.85f && side < 0.2f) c = Color.Lerp(c, accent, 0.6f); break;
                    case Pattern.LateralStripe: if (Mathf.Abs(side - 0.05f + Mathf.Sin(u * 2.5f) * 0.08f) < 0.16f && t > 0.08f && t < 0.86f) c = Color.Lerp(c, accent, 0.85f); break;
                    case Pattern.Spots:
                        if (s.Id == "rainbow_trout" && Mathf.Abs(side) < 0.25f) c = Color.Lerp(c, new Color(0.95f, 0.45f, 0.5f), 0.65f);
                        if (side > -0.2f && Hash(Mathf.Floor(u * 3f), Mathf.Floor(a * 4f)) > 0.72f) c = Color.Lerp(c, accent, 0.8f); break;
                    case Pattern.Bands:
                        float band = Mathf.Min(Mathf.Abs(t - 0.82f), Mathf.Min(Mathf.Abs(t - 0.5f), Mathf.Abs(t - 0.12f)));
                        if (band < 0.07f) c = band > 0.055f ? Color.black : accent; break;
                    case Pattern.Blotches: if (Hash(Mathf.Floor(u * 1.5f), Mathf.Floor(a * 2.5f)) > 0.7f) c = Color.Lerp(c, accent, 0.75f); break;
                }
                return c;
            }

            var meshes = new List<CombineInstance>();
            void Add(Mesh m, Vector3 pos = default, Quaternion? rot = null) =>
                meshes.Add(new CombineInstance { mesh = m, transform = Matrix4x4.TRS(pos, rot ?? Quaternion.identity, Vector3.one) });

            Add(MeshKit.Loft(28, 20, t => Mathf.Lerp(-half, half, t),
                (t, a) => { float k = Profile(t); return new Vector2(Mathf.Cos(a) * width * 0.5f * k, Mathf.Sin(a) * height * 0.5f * k - (1 - t) * height * 0.03f); },
                BodyColor));

            var fin = Color.Lerp(accent, body, 0.35f);
            float tailZ = -half * 0.96f, th = height * (round ? 0.35f : 0.6f);
            Add(MeshKit.Polygon(new[] {
                new Vector3(0, 0, tailZ + len * 0.02f), new Vector3(0, th, tailZ - len * 0.2f), new Vector3(0, th * 0.25f, tailZ - len * 0.1f),
                new Vector3(0, -th * 0.25f, tailZ - len * 0.1f), new Vector3(0, -th, tailZ - len * 0.2f) }, fin));
            if (!round)
            {
                float dTop = height * 0.45f;
                Add(MeshKit.Polygon(new[] {
                    new Vector3(0, dTop * 0.9f, half * 0.3f), new Vector3(0, dTop + height * 0.32f, half * 0.05f),
                    new Vector3(0, dTop + height * 0.18f, -half * 0.35f), new Vector3(0, dTop * 0.55f, -half * 0.5f) }, fin));
                Add(MeshKit.Polygon(new[] {
                    new Vector3(0, -height * 0.4f, -half * 0.2f), new Vector3(0, -height * 0.62f, -half * 0.35f), new Vector3(0, -height * 0.3f, -half * 0.55f) }, fin));
            }
            foreach (float side in new[] { -1f, 1f })
            {
                Add(MeshKit.Polygon(new[] {
                    new Vector3(side * width * 0.45f, -height * 0.12f, half * 0.45f), new Vector3(side * width * 1.2f, -height * 0.3f, half * 0.2f),
                    new Vector3(side * width * 0.9f, -height * 0.12f, half * 0.12f) }, fin));
                var eyePos = new Vector3(side * width * 0.36f * (round ? 1.6f : 1f), height * 0.1f, half * 0.68f);
                Add(Sphere(height * 0.085f, new Color(0.95f, 0.85f, 0.5f)), eyePos);
                Add(Sphere(height * 0.055f, new Color(0.02f, 0.02f, 0.03f)), eyePos + new Vector3(side * height * 0.045f, 0, height * 0.01f));
            }
            if (s.Id == "channel_catfish")
                foreach (float side in new[] { -1f, 1f })
                    Add(MeshKit.Polygon(new[] { new Vector3(side * width * 0.2f, -height * 0.05f, half * 0.95f), new Vector3(side * width * 1.6f, -height * 0.5f, half * 0.75f),
                        new Vector3(side * width * 0.2f, -height * 0.1f, half * 0.9f) }, MeshKit.Shade(body, 0.4f)));

            var mesh = new Mesh();
            mesh.CombineMeshes(meshes.ToArray(), true, true);
            var normals = mesh.normals;
            for (int i = 0; i < normals.Length; i++)
                if (float.IsNaN(normals[i].x) || float.IsNaN(normals[i].y) || float.IsNaN(normals[i].z) || normals[i].sqrMagnitude < 1e-6f) normals[i] = Vector3.up;
            mesh.normals = normals;
            var model = Mat.MeshObject("Model", root.transform, mesh, Mat.VertexLit(0.35f, len * 0.07f));
            var mat = model.GetComponent<MeshRenderer>().sharedMaterial;
            mat.SetFloat("_Cull", 0);
            mat.SetFloat("_SwimFreq", 10f);
            return root;
        }

        static Mesh Sphere(float r, Color c) =>
            MeshKit.Loft(8, 10, t => Mathf.Lerp(-r, r, t), (t, a) => { float k = Mathf.Max(0.08f, Mathf.Sin(Mathf.PI * t)); return new Vector2(Mathf.Cos(a) * r * k, Mathf.Sin(a) * r * k); }, (t, a, p) => c, false);
    }
}
