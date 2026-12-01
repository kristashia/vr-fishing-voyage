using FishingVoyage.Core;
using FishingVoyage.Data;
using UnityEngine;

namespace FishingVoyage.Fishing
{
    /// <summary>Builds a stylised fish out of primitives, coloured and proportioned per species.</summary>
    public static class FishModel
    {
        public static GameObject Build(FishSpecies s, float lengthCm, Transform parent)
        {
            var root = new GameObject(s.CommonName);
            root.transform.SetParent(parent, false);
            float len = Mathf.Clamp(lengthCm / 100f, 0.18f, 1.6f);
            var body = new Color(s.BodyR, s.BodyG, s.BodyB);
            var accent = new Color(s.StripeR, s.StripeG, s.StripeB);
            float height = len / (2.6f * s.Slenderness);
            float width = height * 0.45f;

            var model = new GameObject("Model").transform;
            model.SetParent(root.transform, false);
            Mat.Prim(PrimitiveType.Sphere, model, Vector3.zero, new Vector3(width, height, len * 0.8f), Mat.Lit(body, 0.7f));
            Mat.Prim(PrimitiveType.Sphere, model, new Vector3(0, -height * 0.12f, 0), new Vector3(width * 0.92f, height * 0.75f, len * 0.7f), Mat.Lit(Color.Lerp(body, Color.white, 0.55f), 0.6f));
            for (int i = -1; i <= 1; i++)
                Mat.Prim(PrimitiveType.Cube, model, new Vector3(0, 0, i * len * 0.14f), new Vector3(width * 1.02f, height * 0.75f, len * 0.035f), Mat.Lit(accent));
            var tail = new GameObject("Tail").transform;
            tail.SetParent(model, false);
            tail.localPosition = new Vector3(0, 0, -len * 0.38f);
            Mat.Prim(PrimitiveType.Cube, tail, new Vector3(0, 0, -len * 0.1f), new Vector3(width * 0.15f, height * 0.85f, len * 0.22f), Mat.Lit(accent), Quaternion.Euler(45, 0, 0));
            Mat.Prim(PrimitiveType.Cube, model, new Vector3(0, height * 0.5f, -len * 0.02f), new Vector3(width * 0.12f, height * 0.35f, len * 0.3f), Mat.Lit(accent));
            foreach (float side in new[] { -1f, 1f })
            {
                Mat.Prim(PrimitiveType.Sphere, model, new Vector3(side * width * 0.42f, height * 0.12f, len * 0.28f), Vector3.one * height * 0.16f, Mat.Lit(Color.white));
                Mat.Prim(PrimitiveType.Sphere, model, new Vector3(side * width * 0.48f, height * 0.12f, len * 0.3f), Vector3.one * height * 0.09f, Mat.Lit(Color.black));
                Mat.Prim(PrimitiveType.Cube, model, new Vector3(side * width * 0.5f, -height * 0.15f, len * 0.12f), new Vector3(width * 0.05f, height * 0.12f, len * 0.12f), Mat.Lit(accent), Quaternion.Euler(0, side * 25f, 0));
            }
            root.AddComponent<FishWiggle>().Tail = tail;
            return root;
        }
    }

    public sealed class FishWiggle : MonoBehaviour
    {
        public Transform Tail;
        public float Speed = 9f;
        void Update()
        {
            if (Tail) Tail.localRotation = Quaternion.Euler(0, Mathf.Sin(Time.time * Speed) * 30f, 0);
        }
    }
}
