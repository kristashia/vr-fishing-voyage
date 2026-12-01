using System.Collections.Generic;
using UnityEngine;

namespace FishingVoyage.Core
{
    public static class Mat
    {
        static readonly Dictionary<Color, Material> cache = new();
        static Shader standard, unlit;

        public static Material Lit(Color c, float gloss = 0.3f)
        {
            if (cache.TryGetValue(c, out var m) && m) return m;
            standard ??= Shader.Find("Standard");
            m = new Material(standard) { color = c };
            m.SetFloat("_Glossiness", gloss);
            cache[c] = m;
            return m;
        }

        public static Material Glow(Color c, float intensity = 2f)
        {
            standard ??= Shader.Find("Standard");
            var m = new Material(standard) { color = c };
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", c * intensity);
            return m;
        }

        public static Material Transparent(Color c, bool emissive = false)
        {
            standard ??= Shader.Find("Standard");
            var m = new Material(standard) { color = c };
            m.SetFloat("_Mode", 3);
            m.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            m.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.SetInt("_ZWrite", 0);
            m.EnableKeyword("_ALPHABLEND_ON");
            if (emissive) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", new Color(c.r, c.g, c.b) * 1.5f); }
            m.renderQueue = 3000;
            return m;
        }

        public static Material Unlit(Color c)
        {
            unlit ??= Shader.Find("Unlit/Color");
            return new Material(unlit) { color = c };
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
    }
}
