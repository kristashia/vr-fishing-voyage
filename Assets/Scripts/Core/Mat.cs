using System.Collections.Generic;
using UnityEngine;

namespace FishingVoyage.Core
{
    public static class Mat
    {
        static readonly Dictionary<(Color, float), Material> cache = new();
        static Shader stylized, glow;
        static Shader Stylized => stylized ??= Shader.Find("FV/Stylized");
        static Shader GlowShader => glow ??= Shader.Find("FV/Glow");

        public static Material Lit(Color c, float gloss = 0.3f)
        {
            if (cache.TryGetValue((c, gloss), out var m) && m) return m;
            m = new Material(Stylized);
            m.SetColor("_BaseColor", c);
            m.SetFloat("_Gloss", gloss);
            cache[(c, gloss)] = m;
            return m;
        }

        /// <summary>Lit material that multiplies by mesh vertex colours (procedural meshes).</summary>
        public static Material VertexLit(float gloss = 0.2f, float swim = 0f)
        {
            var m = new Material(Stylized);
            m.SetFloat("_UseVertexColor", 1);
            m.SetFloat("_Gloss", gloss);
            m.SetFloat("_Swim", swim);
            return m;
        }

        public static Material Glow(Color c, float intensity = 2f)
        {
            var m = new Material(Stylized);
            m.SetColor("_BaseColor", c);
            m.SetColor("_EmissionColor", c * intensity);
            return m;
        }

        /// <summary>Additive glow. Shape: 0 plain, 1 ring, 2 beam, 3 soft dot.</summary>
        public static Material Additive(Color c, float shape = 0, float ringWidth = 0.15f)
        {
            var m = new Material(GlowShader);
            m.SetColor("_BaseColor", c);
            m.SetFloat("_Shape", shape);
            m.SetFloat("_RingWidth", ringWidth);
            return m;
        }

        public static Material Transparent(Color c, bool emissive = false) => Additive(emissive ? c * 1.5f : c);

        public static Material Unlit(Color c)
        {
            var m = new Material(Stylized);
            m.SetColor("_BaseColor", Color.black);
            m.SetColor("_EmissionColor", c);
            m.SetFloat("_Rim", 0);
            m.SetFloat("_Gloss", 0);
            return m;
        }

        public static GameObject Prim(PrimitiveType type, Transform parent, Vector3 pos, Vector3 scale, Material m, Quaternion? rot = null)
        {
            var go = GameObject.CreatePrimitive(type);
            Object.Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = rot ?? Quaternion.identity;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = m;
            return go;
        }

        public static GameObject MeshObject(string name, Transform parent, Mesh mesh, Material m)
        {
            var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(parent, false);
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            go.GetComponent<MeshRenderer>().sharedMaterial = m;
            return go;
        }
    }
}
