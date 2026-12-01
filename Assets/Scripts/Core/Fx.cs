using FishingVoyage.World;
using UnityEngine;

namespace FishingVoyage.Core
{
    /// <summary>Runtime particle and ripple effects (splashes, sparkles, wake, birds).</summary>
    public static class Fx
    {
        static Mesh quad;
        static Mesh Quad
        {
            get
            {
                if (quad) return quad;
                var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
                quad = go.GetComponent<MeshFilter>().sharedMesh;
                Object.Destroy(go);
                return quad;
            }
        }

        public static ParticleSystem Particles(string name, Transform parent, Color color, int max = 200)
        {
            var go = new GameObject(name);
            if (parent) go.transform.SetParent(parent, false);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.maxParticles = max;
            main.startColor = color;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.playOnAwake = false;
            var emission = ps.emission; emission.rateOverTime = 0;
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = Mat.Additive(Color.white, 3);
            return ps;
        }

        public static void Splash(Vector3 pos, float size = 1f)
        {
            var ps = Particles("Splash", null, new Color(0.85f, 0.95f, 1f, 0.9f), 80);
            ps.transform.position = pos;
            var main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.5f, 0.9f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(1.5f * size, 4f * size);
            main.startSize = new ParticleSystem.MinMaxCurve(0.06f * size, 0.16f * size);
            main.gravityModifier = 1f;
            main.stopAction = ParticleSystemStopAction.Destroy;
            var shape = ps.shape; shape.shapeType = ParticleSystemShapeType.Cone; shape.angle = 25f; shape.radius = 0.1f * size;
            shape.rotation = new Vector3(-90, 0, 0);
            var col = ps.colorOverLifetime; col.enabled = true;
            col.color = new Gradient { colorKeys = new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
                alphaKeys = new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(0, 1) } };
            ps.Emit((int)(30 * size) + 10);
            ps.Play();
            Ripple(pos, new Color(0.8f, 0.95f, 1f, 0.8f), 2.5f * size);
            SoundFx.Play(SoundFx.Splash, pos, Mathf.Clamp01(0.5f + size * 0.3f));
        }

        public static void Ripple(Vector3 pos, Color color, float size, float duration = 1.2f)
        {
            var go = new GameObject("Ripple", typeof(MeshFilter), typeof(MeshRenderer));
            go.GetComponent<MeshFilter>().sharedMesh = Quad;
            go.GetComponent<MeshRenderer>().sharedMaterial = Mat.Additive(color, 1, 0.12f);
            go.transform.SetPositionAndRotation(pos + Vector3.up * 0.03f, Quaternion.Euler(90, 0, 0));
            go.AddComponent<RippleRing>().Init(size, duration, color);
        }

        public static GameObject Disc(Transform parent, Color color, float size, float shape, float ringWidth = 0.15f)
        {
            var go = new GameObject("Disc", typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(parent, false);
            go.GetComponent<MeshFilter>().sharedMesh = Quad;
            go.GetComponent<MeshRenderer>().sharedMaterial = Mat.Additive(color, shape, ringWidth);
            go.transform.localRotation = Quaternion.Euler(90, 0, 0);
            go.transform.localScale = Vector3.one * size;
            return go;
        }

        public static GameObject Beam(Transform parent, Color color, float width, float height)
        {
            var root = new GameObject("Beam").transform;
            root.SetParent(parent, false);
            var mat = Mat.Additive(color, 2);
            for (int i = 0; i < 2; i++)
            {
                var go = new GameObject("Plane", typeof(MeshFilter), typeof(MeshRenderer));
                go.transform.SetParent(root, false);
                go.GetComponent<MeshFilter>().sharedMesh = Quad;
                go.GetComponent<MeshRenderer>().sharedMaterial = mat;
                go.transform.localPosition = new Vector3(0, height / 2, 0);
                go.transform.localRotation = Quaternion.Euler(0, i * 90, 0);
                go.transform.localScale = new Vector3(width, height, 1);
            }
            return root.gameObject;
        }

        public static ParticleSystem Sparkles(Transform parent, Color color, float radius)
        {
            var ps = Particles("Sparkles", parent, color, 120);
            var main = ps.main;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1f, 2.2f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.2f, 0.8f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.22f);
            main.gravityModifier = -0.05f;
            main.loop = true;
            var emission = ps.emission; emission.rateOverTime = 22;
            var shape = ps.shape; shape.shapeType = ParticleSystemShapeType.Circle; shape.radius = radius; shape.rotation = new Vector3(-90, 0, 0);
            var col = ps.colorOverLifetime; col.enabled = true;
            col.color = new Gradient { colorKeys = new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
                alphaKeys = new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(1, 0.3f), new GradientAlphaKey(0, 1) } };
            var sz = ps.sizeOverLifetime; sz.enabled = true; sz.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0, 1, 1, 0));
            ps.Play();
            return ps;
        }

        public static ParticleSystem Wake(Transform boat)
        {
            var ps = Particles("Wake", boat, new Color(0.9f, 0.97f, 1f, 0.55f), 400);
            ps.transform.localPosition = new Vector3(0, 0.05f, -2.3f);
            var main = ps.main;
            main.startLifetime = 2.5f;
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.3f, 0.9f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.3f, 0.7f);
            main.loop = true;
            var emission = ps.emission; emission.rateOverDistance = 6;
            var shape = ps.shape; shape.shapeType = ParticleSystemShapeType.SingleSidedEdge; shape.radius = 0.7f;
            var col = ps.colorOverLifetime; col.enabled = true;
            col.color = new Gradient { colorKeys = new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
                alphaKeys = new[] { new GradientAlphaKey(0.8f, 0), new GradientAlphaKey(0, 1) } };
            var sz = ps.sizeOverLifetime; sz.enabled = true; sz.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0, 0.6f, 1, 2.2f));
            ps.GetComponent<ParticleSystemRenderer>().renderMode = ParticleSystemRenderMode.HorizontalBillboard;
            ps.Play();
            return ps;
        }

        public static void Birds(Transform parent, int count)
        {
            for (int i = 0; i < count; i++)
            {
                var bird = new GameObject("Gull");
                bird.transform.SetParent(parent, false);
                bird.AddComponent<Gull>().Init(i);
            }
        }
    }

    sealed class RippleRing : MonoBehaviour
    {
        float size, duration, t; Color color; Material mat;
        public void Init(float s, float d, Color c) { size = s; duration = d; color = c; mat = GetComponent<MeshRenderer>().sharedMaterial; }
        void Update()
        {
            t += Time.deltaTime / duration;
            if (t >= 1) { Destroy(mat); Destroy(gameObject); return; }
            transform.localScale = Vector3.one * Mathf.Lerp(0.2f, size, 1 - (1 - t) * (1 - t));
            var c = color; c.a *= 1 - t; mat.SetColor("_BaseColor", c);
        }
    }

    sealed class Gull : MonoBehaviour
    {
        Transform left, right; float radius, height, speed, phase; Vector3 center;
        public void Init(int i)
        {
            var m = Mat.Lit(new Color(0.95f, 0.95f, 0.95f), 0.1f);
            Mat.Prim(PrimitiveType.Sphere, transform, Vector3.zero, new Vector3(0.18f, 0.16f, 0.55f), m);
            left = new GameObject("L").transform; left.SetParent(transform, false);
            right = new GameObject("R").transform; right.SetParent(transform, false);
            var wing = Mat.Lit(new Color(0.85f, 0.86f, 0.88f), 0.1f);
            Mat.Prim(PrimitiveType.Cube, left, new Vector3(-0.45f, 0, 0), new Vector3(0.9f, 0.02f, 0.28f), wing);
            Mat.Prim(PrimitiveType.Cube, right, new Vector3(0.45f, 0, 0), new Vector3(0.9f, 0.02f, 0.28f), wing);
            Mat.Prim(PrimitiveType.Cube, left, new Vector3(-0.85f, 0, -0.02f), new Vector3(0.12f, 0.025f, 0.2f), Mat.Lit(new Color(0.15f, 0.15f, 0.15f)));
            Mat.Prim(PrimitiveType.Cube, right, new Vector3(0.85f, 0, -0.02f), new Vector3(0.12f, 0.025f, 0.2f), Mat.Lit(new Color(0.15f, 0.15f, 0.15f)));
            radius = 12 + i * 5; height = 9 + i * 2.5f; speed = 0.25f + i * 0.04f; phase = i * 2.1f;
        }
        void Update()
        {
            if (Ocean.Instance && Ocean.Instance.Follow) center = Vector3.Lerp(center, Ocean.Instance.Follow.position, Time.deltaTime * 0.3f);
            float a = Time.time * speed + phase;
            var p = center + new Vector3(Mathf.Cos(a) * radius, height + Mathf.Sin(a * 2.3f) * 1.5f, Mathf.Sin(a) * radius);
            var tangent = new Vector3(-Mathf.Sin(a), 0, Mathf.Cos(a));
            transform.SetPositionAndRotation(p, Quaternion.LookRotation(tangent) * Quaternion.Euler(0, 0, -15));
            float flap = Mathf.Sin(Time.time * 7f + phase) * 25f;
            left.localRotation = Quaternion.Euler(0, 0, -flap); right.localRotation = Quaternion.Euler(0, 0, flap);
        }
    }
}
