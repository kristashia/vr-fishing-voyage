using UnityEngine;
using UnityEngine.InputSystem;

namespace FishingVoyage.Core
{
    public enum ControlMode { Desktop, Handheld, Cardboard }

    /// <summary>All game input in one place: keyboard/mouse, gamepad, phone on-screen controls and Cardboard taps.</summary>
    public static class GameInput
    {
        const string ModeKey = "play_mode";

        public static InputAction Steer { get; private set; }
        public static InputAction Action { get; private set; }   // cast / hook / reel
        public static InputAction Confirm { get; private set; }  // dismiss cards
        public static InputAction Menu { get; private set; }     // fishpedia
        public static InputAction Look { get; private set; }     // desktop mouse look
        static InputAction tap;                                  // Cardboard: tap anywhere

        public static ControlMode Mode { get; private set; }
        public static event System.Action<ControlMode> ModeChanged;
        public static bool IsPhone => Application.isMobilePlatform;

        static bool initialized;

        public static void Init()
        {
            if (initialized) return;
            initialized = true;

            Steer = new InputAction("Steer", InputActionType.Value, expectedControlType: "Vector2");
            Steer.AddBinding("<Gamepad>/leftStick");
            Steer.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
            Steer.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/upArrow").With("Down", "<Keyboard>/downArrow")
                .With("Left", "<Keyboard>/leftArrow").With("Right", "<Keyboard>/rightArrow");

            Action = new InputAction("Action", InputActionType.Button);
            Action.AddBinding("<Gamepad>/buttonSouth");
            Action.AddBinding("<Gamepad>/rightTrigger");
            Action.AddBinding("<Mouse>/leftButton");
            Action.AddBinding("<Keyboard>/space");

            Confirm = new InputAction("Confirm", InputActionType.Button);
            Confirm.AddBinding("<Gamepad>/buttonEast");
            Confirm.AddBinding("<Keyboard>/e");
            Confirm.AddBinding("<Keyboard>/enter");

            Menu = new InputAction("Menu", InputActionType.Button);
            Menu.AddBinding("<Gamepad>/start");
            Menu.AddBinding("<Keyboard>/tab");

            Look = new InputAction("Look", InputActionType.Value, expectedControlType: "Vector2");
            Look.AddBinding("<Mouse>/delta");

            tap = new InputAction("Tap", InputActionType.Button, "<Touchscreen>/primaryTouch/press");

            Steer.Enable(); Action.Enable(); Confirm.Enable(); Menu.Enable(); Look.Enable(); tap.Enable();

            Mode = IsPhone ? (ControlMode)PlayerPrefs.GetInt(ModeKey, (int)ControlMode.Handheld) : ControlMode.Desktop;
            if (IsPhone && Mode == ControlMode.Desktop) Mode = ControlMode.Handheld;
        }

        public static void SetMode(ControlMode mode)
        {
            if (mode == Mode) return;
            Mode = mode;
            if (IsPhone) PlayerPrefs.SetInt(ModeKey, (int)mode);
            ModeChanged?.Invoke(mode);
        }

        public static bool ActionPressed => Action.WasPressedThisFrame() || (Mode == ControlMode.Cardboard && tap.WasPressedThisFrame());
        public static bool ActionHeld => Action.IsPressed() || (Mode == ControlMode.Cardboard && tap.IsPressed());

        public static string ActionHint => Mode switch
        {
            ControlMode.Handheld => "press FISH",
            ControlMode.Cardboard => "tap the screen",
            _ => "click / press Space",
        };

        public static string HoldHint => Mode switch
        {
            ControlMode.Handheld => "HOLD the FISH button",
            ControlMode.Cardboard => "HOLD the screen",
            _ => "HOLD click / Space",
        };

        public static string SteerHint => Mode switch
        {
            ControlMode.Handheld => "Use the joystick to sail",
            ControlMode.Cardboard => "Look where you want to sail, look down at the deck to stop",
            _ => "WASD / arrow keys to sail",
        };

        public static string MenuHint => Mode switch
        {
            ControlMode.Handheld => "The BOOK button opens your Fishpedia",
            ControlMode.Cardboard => "Press Back to leave Cardboard mode",
            _ => "Tab opens your Fishpedia, hold right mouse to look around",
        };

        public static void Haptic(float amplitude, float duration)
        {
#if UNITY_ANDROID || UNITY_IOS
            if (amplitude >= 0.8f) Handheld.Vibrate();
#endif
        }
    }
}
