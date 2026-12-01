using System.Collections.Generic;
using FishingVoyage.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace FishingVoyage.Player
{
    /// <summary>
    /// Seated camera on the boat. Desktop: mouse/gamepad look. Phone: gyroscope look plus touch drag.
    /// Cardboard: side-by-side stereo cameras driven by the gyroscope.
    /// </summary>
    public sealed class PlayerRig : MonoBehaviour
    {
        const float EyeSeparation = 0.064f;

        public static PlayerRig Instance { get; private set; }
        public Camera Head { get; private set; }
        public Transform RightHand { get; private set; }

        Camera leftEye, rightEye;
        float yaw, pitch, dragYaw;
        Quaternion gyroReference = Quaternion.identity;
        bool gyroCalibrated, dragging;

        public void Build()
        {
            Instance = this;

            var offset = new GameObject("CameraOffset").transform;
            offset.SetParent(transform, false);
            offset.localPosition = new Vector3(0, 1.15f, 0);

            var headGo = new GameObject("Main Camera") { tag = "MainCamera" };
            headGo.transform.SetParent(offset, false);
            Head = headGo.AddComponent<Camera>();
            Setup(Head);
            headGo.AddComponent<AudioListener>();

            leftEye = CreateEye("LeftEye", -1, new Rect(0, 0, 0.5f, 1));
            rightEye = CreateEye("RightEye", 1, new Rect(0.5f, 0, 0.5f, 1));

            RightHand = new GameObject("RightHand").transform;
            RightHand.SetParent(Head.transform, false);
            RightHand.localPosition = new Vector3(0.28f, -0.3f, 0.45f);
            RightHand.localRotation = Quaternion.Euler(-10, -5, 0);

            if (GameInput.IsPhone)
            {
                InputSystem.settings.compensateForScreenOrientation = true;
                if (AttitudeSensor.current != null) InputSystem.EnableDevice(AttitudeSensor.current);
                Screen.sleepTimeout = SleepTimeout.NeverSleep;
            }
            GameInput.ModeChanged += ApplyMode;
            ApplyMode(GameInput.Mode);
        }

        void OnDestroy() => GameInput.ModeChanged -= ApplyMode;

        static void Setup(Camera cam)
        {
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 900f;
            cam.clearFlags = CameraClearFlags.Skybox;
            var data = UnityEngine.Rendering.Universal.CameraExtensions.GetUniversalAdditionalCameraData(cam);
            data.renderPostProcessing = true;
            data.stopNaN = true;
            data.antialiasing = UnityEngine.Rendering.Universal.AntialiasingMode.SubpixelMorphologicalAntiAliasing;
        }

        Camera CreateEye(string name, int side, Rect viewport)
        {
            var go = new GameObject(name);
            go.transform.SetParent(Head.transform, false);
            go.transform.localPosition = new Vector3(side * EyeSeparation / 2f, 0, 0);
            var cam = go.AddComponent<Camera>();
            Setup(cam);
            cam.rect = viewport;
            cam.enabled = false;
            return cam;
        }

        void ApplyMode(ControlMode mode)
        {
            bool stereo = mode == ControlMode.Cardboard;
            Head.enabled = !stereo;
            leftEye.enabled = rightEye.enabled = stereo;
            Recenter();
        }

        public void Recenter()
        {
            gyroCalibrated = false;
            yaw = pitch = dragYaw = 0;
        }

        void Update()
        {
            if (Head == null) return;
            Head.transform.localRotation = GameInput.Mode == ControlMode.Desktop ? DesktopLook() : PhoneLook();

            var kb = Keyboard.current;  // Android Back maps to Escape
            if (GameInput.Mode == ControlMode.Cardboard && kb != null && kb.escapeKey.wasPressedThisFrame)
                GameInput.SetMode(ControlMode.Handheld);
        }

        Quaternion DesktopLook()
        {
            Vector2 d = Vector2.zero;
            var mouse = Mouse.current;
            if (mouse != null && mouse.rightButton.isPressed) d += GameInput.Look.ReadValue<Vector2>() * 0.15f;
            var pad = Gamepad.current;
            if (pad != null) d += pad.rightStick.ReadValue() * (120f * Time.deltaTime);
            yaw += d.x;
            pitch = Mathf.Clamp(pitch - d.y, -60f, 70f);
            return Quaternion.Euler(pitch, yaw, 0);
        }

        Quaternion PhoneLook()
        {
            bool hasGyro = AttitudeSensor.current != null && AttitudeSensor.current.enabled;
            if (GameInput.Mode == ControlMode.Handheld) TouchDrag(!hasGyro);

            if (!hasGyro) return Quaternion.Euler(pitch, dragYaw, 0);

            var q = AttitudeSensor.current.attitude.ReadValue();
            var device = Quaternion.Euler(90, 0, 0) * new Quaternion(q.x, q.y, -q.z, -q.w);
            if (!gyroCalibrated)
            {
                gyroReference = Quaternion.Euler(0, device.eulerAngles.y, 0);
                gyroCalibrated = true;
            }
            return Quaternion.Euler(0, dragYaw, 0) * Quaternion.Inverse(gyroReference) * device;
        }

        void TouchDrag(bool allowPitch)
        {
            var touch = Touchscreen.current;
            if (touch == null) return;
            var primary = touch.primaryTouch;
            if (primary.press.wasPressedThisFrame) dragging = !OverUI(primary.position.ReadValue());
            if (!primary.press.isPressed) { dragging = false; return; }
            if (!dragging) return;
            Vector2 d = primary.delta.ReadValue() * 0.15f;
            dragYaw += d.x;
            if (allowPitch) pitch = Mathf.Clamp(pitch - d.y, -60f, 70f);
        }

        static readonly List<RaycastResult> hits = new List<RaycastResult>();

        static bool OverUI(Vector2 screenPos)
        {
            if (EventSystem.current == null) return false;
            hits.Clear();
            EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = screenPos }, hits);
            return hits.Count > 0;
        }
    }
}
