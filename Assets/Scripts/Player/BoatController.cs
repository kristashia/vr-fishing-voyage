using System.Collections.Generic;
using FishingVoyage.Core;
using FishingVoyage.World;
using UnityEngine;

namespace FishingVoyage.Player
{
    /// <summary>Simple arcade sailboat: joystick / WASD / gaze sets throttle and rudder; the hull rides the waves.</summary>
    public sealed class BoatController : MonoBehaviour
    {
        public static BoatController Instance { get; private set; }
        public Transform Seat { get; private set; }
        public float Speed { get; private set; }
        public bool InputLocked;

        const float MaxSpeed = 9f;
        const float TurnRate = 40f;
        float heading;
        Transform sail;

        void Awake()
        {
            Instance = this;
            BuildModel();
        }

        const float HullLength = 4.6f;

        static float HullWidth(float t) => 0.95f * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * (0.25f + 0.75f * t))), 0.7f);
        static float Sheer(float t) => 0.7f + 0.3f * t * t * t;

        void BuildModel()
        {
            var hull = new GameObject("Hull").transform;
            hull.SetParent(transform, false);
            var paint = new Color(0.94f, 0.94f, 0.9f); var stripe = new Color(0.1f, 0.35f, 0.6f); var bottom = new Color(0.6f, 0.15f, 0.12f);
            var wood = new Color(0.62f, 0.42f, 0.24f); var darkWood = new Color(0.36f, 0.23f, 0.13f);
            float Z(float t) => (t - 0.5f) * HullLength;

            var hullMesh = MeshKit.Loft(24, 16, Z, (t, a) =>
            {
                float ang = Mathf.PI + a * 0.5f, d = 1f - 0.3f * t * t;
                return new Vector2(Mathf.Cos(ang) * HullWidth(t), Sheer(t) + Mathf.Sin(ang) * d);
            }, (t, a, p) => p.y < 0.12f ? bottom : p.y > Sheer(t) - 0.14f ? stripe : paint, false);
            var hullMat = Mat.VertexLit(0.55f); hullMat.SetFloat("_Cull", 0);
            Mat.MeshObject("HullShell", hull, hullMesh, hullMat);

            var transom = new List<Vector3>();
            for (int i = 0; i <= 12; i++) { float ang = Mathf.PI + i / 12f * Mathf.PI; transom.Add(new Vector3(Mathf.Cos(ang) * HullWidth(0), Sheer(0) + Mathf.Sin(ang), Z(0))); }
            Mat.MeshObject("Transom", hull, MeshKit.Polygon(transom, paint), hullMat);

            // Deck planks follow the hull outline.
            var v = new List<Vector3>(); var c = new List<Color>(); var tris = new List<int>();
            const int planks = 7, steps = 16; const float deckY = 0.42f;
            for (int p = 0; p < planks; p++)
            {
                var col = p % 2 == 0 ? wood : MeshKit.Shade(wood, 0.85f);
                int start = v.Count;
                for (int k = 0; k <= steps; k++)
                {
                    float t = k / (float)steps * 0.97f, w = HullWidth(t) * 0.97f;
                    v.Add(new Vector3(Mathf.Lerp(-w, w, p / (float)planks) + 0.01f, deckY, Z(t)));
                    v.Add(new Vector3(Mathf.Lerp(-w, w, (p + 1) / (float)planks) - 0.01f, deckY, Z(t)));
                    c.Add(col); c.Add(col);
                    if (k > 0) { int i = start + k * 2; tris.AddRange(new[] { i - 2, i, i - 1, i - 1, i, i + 1 }); }
                }
            }
            Mat.MeshObject("Deck", hull, MeshKit.Build(v, c, tris, false), Mat.VertexLit(0.15f));

            var dark = Mat.Lit(darkWood, 0.35f);
            foreach (float side in new[] { -1f, 1f })
                for (int k = 0; k < 12; k++)
                {
                    float t0 = k / 12f, t1 = (k + 1) / 12f;
                    var a0 = new Vector3(side * HullWidth(t0), Sheer(t0) + 0.03f, Z(t0)); var a1 = new Vector3(side * HullWidth(t1), Sheer(t1) + 0.03f, Z(t1));
                    Mat.Prim(PrimitiveType.Cube, hull, (a0 + a1) / 2, new Vector3(0.08f, 0.06f, Vector3.Distance(a0, a1) + 0.02f), dark, Quaternion.LookRotation(a1 - a0));
                }
            Mat.Prim(PrimitiveType.Cylinder, hull, new Vector3(0, 3f, 0.6f), new Vector3(0.13f, 2.6f, 0.13f), dark);
            Mat.Prim(PrimitiveType.Cylinder, hull, new Vector3(0, 1.55f, -0.45f), new Vector3(0.08f, 1.05f, 0.08f), dark, Quaternion.Euler(90, 0, 0));
            Mat.Prim(PrimitiveType.Cube, hull, new Vector3(0, 0.62f, -1.6f), new Vector3(1.5f, 0.08f, 0.45f), Mat.Lit(wood, 0.3f));
            Mat.Prim(PrimitiveType.Cube, hull, new Vector3(0, 0.62f, 0.9f), new Vector3(1.6f, 0.08f, 0.4f), Mat.Lit(wood, 0.3f));
            var lantern = new GameObject("Lantern").transform;
            lantern.SetParent(hull, false); lantern.localPosition = new Vector3(-0.7f, 0.95f, -2.05f);
            Mat.Prim(PrimitiveType.Cylinder, lantern, new Vector3(0, -0.2f, 0), new Vector3(0.04f, 0.2f, 0.04f), dark);
            Mat.Prim(PrimitiveType.Sphere, lantern, new Vector3(0, 0.05f, 0), Vector3.one * 0.14f, Mat.Glow(new Color(1f, 0.7f, 0.3f), 5f));
            var light = lantern.gameObject.AddComponent<Light>();
            light.type = LightType.Point; light.color = new Color(1f, 0.7f, 0.35f); light.range = 4f; light.intensity = 1.2f;

            sail = new GameObject("Sail").transform;
            sail.SetParent(hull, false);
            sail.localPosition = new Vector3(0, 0, 0.55f);
            var sv = new List<Vector3>(); var sc = new List<Color>(); var st = new List<int>();
            const int nu = 10, nv = 14;
            for (int j = 0; j <= nv; j++)
                for (int i = 0; i <= nu; i++)
                {
                    float u = i / (float)nu, vv = j / (float)nv;
                    float y = Mathf.Lerp(1.65f, 5.4f, vv), z = -u * 2.3f * (1f - vv * 0.88f);
                    float billow = 0.38f * Mathf.Sin(Mathf.PI * u) * Mathf.Sin(Mathf.PI * Mathf.Clamp01(vv * 1.1f));
                    sv.Add(new Vector3(billow, y, z));
                    bool band = vv > 0.18f && vv < 0.26f;
                    sc.Add(band ? new Color(0.15f, 0.55f, 0.75f) : Color.Lerp(new Color(0.98f, 0.96f, 0.9f), new Color(0.9f, 0.86f, 0.78f), u * 0.6f));
                    if (i > 0 && j > 0) { int k = j * (nu + 1) + i; st.AddRange(new[] { k - nu - 2, k - 1, k - nu - 1, k - nu - 1, k - 1, k }); }
                }
            var sailMat = Mat.VertexLit(0.1f); sailMat.SetFloat("_Cull", 0);
            Mat.MeshObject("Canvas", sail, MeshKit.Build(sv, sc, st, true), sailMat);

            var ropeMat = Mat.Lit(new Color(0.75f, 0.68f, 0.5f), 0.1f);
            foreach (var end in new[] { new Vector3(0, Sheer(1), HullLength / 2), new Vector3(0.85f, Sheer(0.1f), -1.9f), new Vector3(-0.85f, Sheer(0.1f), -1.9f) })
            {
                var top = new Vector3(0, 5.5f, 0.6f);
                Mat.Prim(PrimitiveType.Cylinder, hull, (top + end) / 2, new Vector3(0.015f, Vector3.Distance(top, end) / 2, 0.015f), ropeMat,
                    Quaternion.FromToRotation(Vector3.up, end - top));
            }

            Seat = new GameObject("Seat").transform;
            Seat.SetParent(transform, false);
            Seat.localPosition = new Vector3(0.4f, 0.45f, -1.6f);
        }

        Vector2 SteerInput()
        {
            if (GameInput.Mode != ControlMode.Cardboard || PlayerRig.Instance == null) return GameInput.Steer.ReadValue<Vector2>();
            var look = PlayerRig.Instance.Head.transform.forward;
            float lookPitch = Mathf.Asin(Mathf.Clamp(look.y, -1f, 1f)) * Mathf.Rad2Deg;
            float angle = Vector3.SignedAngle(Quaternion.Euler(0, heading, 0) * Vector3.forward, Vector3.ProjectOnPlane(look, Vector3.up), Vector3.up);
            bool sail = lookPitch > -30f && Mathf.Abs(angle) < 80f;
            return sail ? new Vector2(Mathf.Clamp(angle / 40f, -1f, 1f), 0.7f) : Vector2.zero;
        }

        void Update()
        {
            Vector2 input = InputLocked ? Vector2.zero : SteerInput();
            float targetSpeed = Mathf.Clamp(input.y, -0.3f, 1f) * MaxSpeed;
            Speed = Mathf.MoveTowards(Speed, targetSpeed, (Mathf.Abs(targetSpeed) > Mathf.Abs(Speed) ? 2.5f : 3.5f) * Time.deltaTime);
            float turnScale = Mathf.Clamp01(Mathf.Abs(Speed) / 2f + 0.25f);
            heading += input.x * TurnRate * turnScale * Time.deltaTime;

            var pos = transform.position;
            pos += Quaternion.Euler(0, heading, 0) * Vector3.forward * (Speed * Time.deltaTime);
            var flat = new Vector2(pos.x, pos.z);
            if (flat.magnitude > Ocean.WorldRadius) { flat = flat.normalized * Ocean.WorldRadius; Speed *= 0.5f; }
            float t = Time.time;
            pos = new Vector3(flat.x, Ocean.WaveHeight(flat.x, flat.y, t), flat.y);

            // Pitch and roll follow the wave slope, kept gentle for VR comfort.
            float dz = Ocean.WaveHeight(pos.x, pos.z + 1, t) - Ocean.WaveHeight(pos.x, pos.z - 1, t);
            float dx = Ocean.WaveHeight(pos.x + 1, pos.z, t) - Ocean.WaveHeight(pos.x - 1, pos.z, t);
            var tilt = Quaternion.Euler(-dz * 6f, 0, dx * 6f);
            transform.SetPositionAndRotation(pos, Quaternion.Euler(0, heading, 0) * tilt);

            if (sail) sail.localRotation = Quaternion.Euler(0, Mathf.Sin(t * 0.7f) * 6f + input.x * 12f, 0);
        }
    }
}
