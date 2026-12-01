using FishingVoyage.Core;
using FishingVoyage.Player;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.OnScreen;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace FishingVoyage.UI
{
    /// <summary>On-screen joystick and buttons for handheld phone play. Hidden on desktop and in Cardboard mode.</summary>
    public sealed class PhoneControls : MonoBehaviour
    {
        static Sprite circle;

        public static PhoneControls Create()
        {
            if (FindAnyObjectByType<EventSystem>() == null)
                new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

            var go = new GameObject("PhoneControls", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 1f;

            var controls = go.AddComponent<PhoneControls>();
            controls.Build((RectTransform)go.transform);
            GameInput.ModeChanged += controls.OnModeChanged;
            controls.SetVisible(GameInput.Mode == ControlMode.Handheld);
            return controls;
        }

        void OnDestroy() => GameInput.ModeChanged -= OnModeChanged;

        void SetVisible(bool show)
        {
            for (int i = 0; i < transform.childCount; i++) transform.GetChild(i).gameObject.SetActive(show);
        }

        void OnModeChanged(ControlMode mode)
        {
            SetVisible(mode == ControlMode.Handheld);
            Hud.Instance?.Toast(mode == ControlMode.Cardboard
                ? "Cardboard mode: put your phone in the viewer. Press Back to exit."
                : "Handheld mode: move your phone or drag to look around.", 4f);
        }

        void Build(RectTransform root)
        {
            var stickBase = Circle(root, "StickBase", new Vector2(0, 0), new Vector2(260, 260), new Vector2(240, 240), new Color(1, 1, 1, 0.18f));
            var knob = Circle(stickBase, "Knob", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(120, 120), new Color(1, 1, 1, 0.55f));
            AddControl<OnScreenStick>(knob.gameObject, "<Gamepad>/leftStick").movementRange = 90;

            var fish = Button(root, "FISH", new Vector2(1, 0), new Vector2(-220, 220), 200, new Color(0.15f, 0.55f, 0.95f, 0.75f));
            AddControl<OnScreenButton>(fish.gameObject, "<Gamepad>/buttonSouth");

            var book = Button(root, "BOOK", new Vector2(1, 1), new Vector2(-110, -100), 120, new Color(0.95f, 0.7f, 0.2f, 0.75f));
            AddControl<OnScreenButton>(book.gameObject, "<Gamepad>/start");

            var vr = Button(root, "VR", new Vector2(1, 1), new Vector2(-250, -100), 120, new Color(0.3f, 0.3f, 0.35f, 0.75f));
            vr.gameObject.AddComponent<Button>().onClick.AddListener(() => GameInput.SetMode(ControlMode.Cardboard));

            var center = Button(root, "RE-\nCENTER", new Vector2(1, 1), new Vector2(-390, -100), 120, new Color(0.3f, 0.3f, 0.35f, 0.75f));
            center.gameObject.AddComponent<Button>().onClick.AddListener(() => PlayerRig.Instance?.Recenter());
        }

        static T AddControl<T>(GameObject go, string path) where T : OnScreenControl
        {
            bool wasActive = go.activeSelf;
            go.SetActive(false);
            var control = go.AddComponent<T>();
            control.controlPath = path;
            go.SetActive(wasActive);
            return control;
        }

        static RectTransform Button(RectTransform parent, string label, Vector2 anchor, Vector2 pos, float size, Color color)
        {
            var rt = Circle(parent, label, anchor, pos, new Vector2(size, size), color);
            var text = WorldUI.Text(rt, (int)(size * 0.22f), TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, FontStyle.Bold);
            text.text = label;
            text.raycastTarget = false;
            return rt;
        }

        static RectTransform Circle(RectTransform parent, string name, Vector2 anchor, Vector2 pos, Vector2 size, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = rt.anchorMax = anchor;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var img = go.GetComponent<Image>();
            img.sprite = CircleSprite();
            img.color = color;
            return rt;
        }

        static Sprite CircleSprite()
        {
            if (circle) return circle;
            const int n = 128;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[n * n];
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(n / 2f, n / 2f));
                byte a = (byte)(Mathf.Clamp01(n / 2f - d) * 255);
                px[y * n + x] = new Color32(255, 255, 255, a);
            }
            tex.SetPixels32(px);
            tex.Apply();
            return circle = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f));
        }
    }
}
