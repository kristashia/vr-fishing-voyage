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

        void BuildModel()
        {
            var wood = Mat.Lit(new Color(0.55f, 0.36f, 0.2f));
            var darkWood = Mat.Lit(new Color(0.35f, 0.22f, 0.12f));
            var hull = new GameObject("Hull").transform;
            hull.SetParent(transform, false);
            Mat.Prim(PrimitiveType.Cube, hull, new Vector3(0, 0.15f, 0), new Vector3(1.8f, 0.5f, 4.2f), wood);
            Mat.Prim(PrimitiveType.Cube, hull, new Vector3(0, 0.15f, 2.3f), new Vector3(1.2f, 0.5f, 0.8f), wood, Quaternion.Euler(0, 45, 0));
            Mat.Prim(PrimitiveType.Cube, hull, new Vector3(0, 0.42f, 0), new Vector3(1.6f, 0.05f, 4f), darkWood);
            Mat.Prim(PrimitiveType.Cube, hull, new Vector3(0.85f, 0.55f, 0), new Vector3(0.1f, 0.25f, 4.2f), darkWood);
            Mat.Prim(PrimitiveType.Cube, hull, new Vector3(-0.85f, 0.55f, 0), new Vector3(0.1f, 0.25f, 4.2f), darkWood);
            Mat.Prim(PrimitiveType.Cylinder, hull, new Vector3(0, 2.6f, 0.6f), new Vector3(0.12f, 2.3f, 0.12f), darkWood);
            Mat.Prim(PrimitiveType.Cylinder, hull, new Vector3(0, 1.4f, -0.1f), new Vector3(0.08f, 0.75f, 0.08f), darkWood, Quaternion.Euler(90, 0, 0));
            sail = Mat.Prim(PrimitiveType.Cube, hull, new Vector3(0, 3f, -0.1f), new Vector3(0.03f, 3f, 1.5f), Mat.Lit(new Color(0.95f, 0.93f, 0.85f))).transform;
            Mat.Prim(PrimitiveType.Cube, hull, new Vector3(0, 0.6f, -1.6f), new Vector3(1.4f, 0.12f, 0.5f), darkWood); // bench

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
