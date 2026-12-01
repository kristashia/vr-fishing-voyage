using System.Collections.Generic;
using FishingVoyage.Core;
using FishingVoyage.Data;
using UnityEngine;
using UnityEngine.UI;

namespace FishingVoyage.UI
{
    /// <summary>UI building blocks: rounded panels, icons and text with procedurally generated sprites.</summary>
    public static class WorldUI
    {
        static Font font;
        static Sprite rounded, circle, fish;
        public static Font Font => font ??= Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        public static Sprite Rounded => rounded ??= MakeSprite(64, 64, (x, y) => RoundRectAlpha(x, y, 64, 64, 24), new Vector4(28, 28, 28, 28));
        public static Sprite Circle => circle ??= MakeSprite(64, 64, (x, y) => Mathf.Clamp01(31.5f - Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(32, 32))), Vector4.zero);
        public static Sprite FishIcon => fish ??= MakeSprite(128, 64, (x, y) =>
        {
            var p = new Vector2(x + 0.5f, y + 0.5f);
            float body = 1f - (Mathf.Pow((p.x - 72) / 46f, 2) + Mathf.Pow((p.y - 32) / 22f, 2));
            float tail = p.x < 34 && p.x > 4 && Mathf.Abs(p.y - 32) < (34 - p.x) * 0.9f ? 1f : 0f;
            float eye = Vector2.Distance(p, new Vector2(100, 37)) < 5f ? 0f : 1f;
            return Mathf.Clamp01(Mathf.Max(body * 30f, tail)) * eye;
        }, Vector4.zero);

        static float RoundRectAlpha(int x, int y, int w, int h, float r)
        {
            float px = x + 0.5f, py = y + 0.5f;
            float dx = Mathf.Max(r - px, px - (w - r), 0), dy = Mathf.Max(r - py, py - (h - r), 0);
            return Mathf.Clamp01(r - Mathf.Sqrt(dx * dx + dy * dy) + 0.5f);
        }

        static Sprite MakeSprite(int w, int h, System.Func<int, int, float> alpha, Vector4 border)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) px[y * w + x] = new Color32(255, 255, 255, (byte)(alpha(x, y) * 255));
            tex.SetPixels32(px); tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), Vector2.one * 0.5f, 100, 0, SpriteMeshType.FullRect, border);
        }

        public static RectTransform Rect(string name, Transform parent, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = rt.anchorMax = anchor; rt.pivot = pivot;
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            return rt;
        }

        public static Image Panel(string name, Transform parent, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size, Color color, float cornerScale = 1f)
        {
            var img = Rect(name, parent, anchor, pivot, pos, size).gameObject.AddComponent<Image>();
            img.sprite = Rounded; img.type = Image.Type.Sliced; img.color = color;
            img.pixelsPerUnitMultiplier = 1f / cornerScale;
            img.raycastTarget = false;
            return img;
        }

        public static Image Icon(Transform parent, Sprite sprite, Vector2 anchor, Vector2 pos, Vector2 size, Color color)
        {
            var img = Rect("Icon", parent, anchor, new Vector2(0.5f, 0.5f), pos, size).gameObject.AddComponent<Image>();
            img.sprite = sprite; img.color = color; img.raycastTarget = false; img.preserveAspect = true;
            return img;
        }

        public static void Stretch(RectTransform rt, float left = 0, float right = 0, float top = 0, float bottom = 0)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(left, bottom); rt.offsetMax = new Vector2(-right, -top);
        }

        public static Text Text(RectTransform parent, int size, TextAnchor anchor, Vector2 min, Vector2 max, FontStyle style = FontStyle.Normal)
        {
            var go = new GameObject("Text", typeof(RectTransform), typeof(Text));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = min; rt.anchorMax = max;
            rt.offsetMin = new Vector2(20, 12); rt.offsetMax = new Vector2(-20, -12);
            var t = go.GetComponent<Text>();
            t.font = Font; t.fontSize = size; t.alignment = anchor; t.fontStyle = style;
            t.color = Color.white; t.supportRichText = true; t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            var shadow = go.AddComponent<Shadow>();
            shadow.effectColor = new Color(0, 0, 0, 0.45f); shadow.effectDistance = new Vector2(1.5f, -1.5f);
            return t;
        }

        /// <summary>A rounded progress bar; returns the fill rect (set anchorMax.x to the value).</summary>
        public static RectTransform Bar(Transform parent, Vector2 pos, Vector2 size, Color fill, out Image fillImage)
        {
            var bg = Panel("Bar", parent, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), pos, size, new Color(0, 0, 0, 0.45f), 0.6f);
            fillImage = Panel("Fill", bg.transform, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero, fill, 0.6f);
            var rt = fillImage.rectTransform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = new Vector2(0.5f, 1); rt.offsetMin = new Vector2(3, 3); rt.offsetMax = new Vector2(-3, -3);
            return rt;
        }

        public static Color Hex(string hex) => ColorUtility.TryParseHtmlString(hex, out var c) ? c : Color.magenta;

        public static Color RarityColor(Rarity r) => r switch
        {
            Rarity.Common => Hex("#7f98b2"), Rarity.Uncommon => Hex("#2fb3e8"), Rarity.Rare => Hex("#a77bff"), _ => Hex("#ffab2e"),
        };

        public static Color HabitatColor(Habitat h) => h switch
        {
            Habitat.Freshwater => Hex("#2ec4a6"), Habitat.Saltwater => Hex("#2f7fe8"), _ => Hex("#8fb84a"),
        };
    }

    /// <summary>
    /// A full-screen UI layer. On desktop and handheld it is a screen overlay; in Cardboard mode the same layout
    /// becomes a world-space "virtual screen" that follows the head so both eyes see it.
    /// </summary>
    public class UiScreen : MonoBehaviour
    {
        public Transform Head;
        protected RectTransform Root;
        Canvas canvas;
        CanvasScaler scaler;
        protected CanvasGroup Group;

        protected void BuildScreen(int sortOrder)
        {
            canvas = gameObject.AddComponent<Canvas>();
            canvas.sortingOrder = sortOrder;
            scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            Group = gameObject.AddComponent<CanvasGroup>();
            Group.blocksRaycasts = false; Group.interactable = false;
            Root = GetComponent<RectTransform>();
            GameInput.ModeChanged += ApplyMode;
            ApplyMode(GameInput.Mode);
        }

        protected virtual void OnDestroy() => GameInput.ModeChanged -= ApplyMode;

        protected bool WorldMode => GameInput.Mode == ControlMode.Cardboard;

        void ApplyMode(ControlMode mode)
        {
            if (mode == ControlMode.Cardboard)
            {
                canvas.renderMode = RenderMode.WorldSpace;
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
                Root.sizeDelta = new Vector2(1920, 1080);
                Root.localScale = Vector3.one * 0.0006f;
            }
            else
            {
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                Root.localScale = Vector3.one;
            }
        }

        protected virtual void LateUpdate()
        {
            if (!WorldMode || !Head) return;
            var fwd = Head.forward;
            transform.position = Vector3.Lerp(transform.position, Head.position + fwd * 1.2f, Time.deltaTime * 8f);
            transform.rotation = Quaternion.LookRotation(transform.position - Head.position, Head.up);
        }
    }

    public static class Fishpedia
    {
        static string Key(string id) => "fishpedia_" + id;
        public static bool Has(string id) => PlayerPrefs.HasKey(Key(id));
        public static float Best(string id) => PlayerPrefs.GetFloat(Key(id), 0);

        public static int Count
        {
            get { int c = 0; foreach (var f in FishDatabase.All) if (Has(f.Id)) c++; return c; }
        }

        /// <summary>Records a catch. Returns true if it is a new species.</summary>
        public static bool Record(FishSpecies s, float lengthCm)
        {
            bool isNew = !Has(s.Id);
            if (lengthCm > Best(s.Id)) PlayerPrefs.SetFloat(Key(s.Id), lengthCm);
            PlayerPrefs.Save();
            return isNew;
        }
    }

    /// <summary>HUD: zone badge, collection counter, status pill, toasts, reel meters and a marker on the nearest spot.</summary>
    public sealed class Hud : UiScreen
    {
        public static Hud Instance { get; private set; }
        Text zoneText, countText, statusText, toastText, markerText;
        Image zoneDot, tensionFill;
        RectTransform tensionBar, progressBar, meters, marker, markerArrow, statusPill;
        CanvasGroup toastGroup;
        float toastUntil;
        Vector3? target;

        void Awake()
        {
            Instance = this;
            gameObject.AddComponent<RectTransform>();
            BuildScreen(10);
            var top = new Vector2(0, 1);
            var zone = WorldUI.Panel("Zone", Root, top, top, new Vector2(32, -32), new Vector2(560, 76), new Color(0.03f, 0.08f, 0.14f, 0.72f));
            zoneDot = WorldUI.Icon(zone.transform, WorldUI.Circle, new Vector2(0, 0.5f), new Vector2(40, 0), new Vector2(30, 30), Color.white);
            zoneText = WorldUI.Text(zone.rectTransform, 30, TextAnchor.MiddleLeft, Vector2.zero, Vector2.one, FontStyle.Bold);
            zoneText.rectTransform.offsetMin = new Vector2(70, 0);

            var count = WorldUI.Panel("Count", Root, top, top, new Vector2(32, -120), new Vector2(400, 64), new Color(0.03f, 0.08f, 0.14f, 0.72f));
            WorldUI.Icon(count.transform, WorldUI.FishIcon, new Vector2(0, 0.5f), new Vector2(48, 0), new Vector2(56, 28), WorldUI.Hex("#ffd166"));
            countText = WorldUI.Text(count.rectTransform, 26, TextAnchor.MiddleLeft, Vector2.zero, Vector2.one, FontStyle.Bold);
            countText.rectTransform.offsetMin = new Vector2(86, 0);

            var pill = WorldUI.Panel("Status", Root, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 36), new Vector2(1040, 84), new Color(0.03f, 0.08f, 0.14f, 0.72f));
            statusPill = pill.rectTransform;
            statusText = WorldUI.Text(statusPill, 30, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one);

            var toast = WorldUI.Panel("Toast", Root, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -210), new Vector2(1040, 130), new Color(0.06f, 0.1f, 0.18f, 0.85f));
            WorldUI.Panel("Accent", toast.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 8), new Vector2(160, 6), WorldUI.Hex("#ffd166"));
            toastGroup = toast.gameObject.AddComponent<CanvasGroup>();
            toastText = WorldUI.Text(toast.rectTransform, 32, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, FontStyle.Bold);
            toastText.color = WorldUI.Hex("#ffe08a");
            toastGroup.alpha = 0;

            var m = WorldUI.Panel("Meters", Root, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 140), new Vector2(760, 170), new Color(0.03f, 0.08f, 0.14f, 0.78f));
            meters = m.rectTransform;
            var l1 = WorldUI.Text(meters, 22, TextAnchor.UpperLeft, new Vector2(0, 1), new Vector2(1, 1), FontStyle.Bold);
            l1.rectTransform.offsetMin = new Vector2(34, -50); l1.rectTransform.offsetMax = new Vector2(-34, -14); l1.text = "LINE TENSION";
            tensionBar = WorldUI.Bar(meters, new Vector2(0, -48), new Vector2(690, 32), Color.green, out tensionFill);
            var danger = WorldUI.Panel("Danger", tensionBar.parent, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-3, 0), new Vector2(110, 26), new Color(1f, 0.2f, 0.2f, 0.25f), 0.6f);
            danger.transform.SetSiblingIndex(0);
            var l2 = WorldUI.Text(meters, 22, TextAnchor.UpperLeft, new Vector2(0, 1), new Vector2(1, 1), FontStyle.Bold);
            l2.rectTransform.offsetMin = new Vector2(34, -126); l2.rectTransform.offsetMax = new Vector2(-34, -90); l2.text = "REEL IT IN";
            progressBar = WorldUI.Bar(meters, new Vector2(0, -124), new Vector2(690, 32), WorldUI.Hex("#4fc3f7"), out _);
            meters.gameObject.SetActive(false);

            marker = WorldUI.Rect("Marker", Root, Vector2.zero, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(80, 80));
            var ring = WorldUI.Icon(marker, WorldUI.Circle, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(26, 26), WorldUI.Hex("#7ff5e0"));
            ring.gameObject.AddComponent<Outline>().effectColor = new Color(0, 0, 0, 0.5f);
            markerArrow = WorldUI.Rect("Arrow", marker, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0), Vector2.zero, new Vector2(16, 40));
            WorldUI.Icon(markerArrow, WorldUI.Rounded, new Vector2(0.5f, 1f), new Vector2(0, -10), new Vector2(10, 22), WorldUI.Hex("#7ff5e0"));
            markerText = WorldUI.Text(marker, 24, TextAnchor.UpperCenter, new Vector2(0, -0.6f), new Vector2(1, 0), FontStyle.Bold);
            markerText.horizontalOverflow = HorizontalWrapMode.Overflow;
            marker.gameObject.SetActive(false);
        }

        protected override void LateUpdate()
        {
            base.LateUpdate();
            float toastAlpha = Mathf.Clamp01((toastUntil - Time.time) * 3f);
            toastGroup.alpha = Mathf.MoveTowards(toastGroup.alpha, toastAlpha, Time.deltaTime * 4f);
            statusPill.gameObject.SetActive(!string.IsNullOrEmpty(statusText.text));
            countText.text = $"Fishpedia  {Fishpedia.Count}/{FishDatabase.All.Count}";
            UpdateMarker();
        }

        void UpdateMarker()
        {
            var cam = Camera.main;
            bool show = target.HasValue && cam && cam.isActiveAndEnabled && !WorldMode;
            marker.gameObject.SetActive(show);
            if (!show) return;
            var sp = cam.WorldToScreenPoint(target.Value + Vector3.up * 1.5f);
            float scale = GetComponent<Canvas>().scaleFactor;
            var size = new Vector2(Screen.width, Screen.height) / scale;
            var p = new Vector2(sp.x, sp.y) / scale;
            bool behind = sp.z < 0;
            if (behind) p = size - p;
            var margin = new Vector2(70, 110);
            bool off = behind || p.x < margin.x || p.x > size.x - margin.x || p.y < margin.y || p.y > size.y - margin.y;
            var clamped = new Vector2(Mathf.Clamp(p.x, margin.x, size.x - margin.x), Mathf.Clamp(p.y, margin.y, size.y - margin.y));
            marker.anchoredPosition = Vector2.Lerp(marker.anchoredPosition, clamped, Time.deltaTime * 12f);
            markerArrow.gameObject.SetActive(off);
            if (off) markerArrow.localRotation = Quaternion.Euler(0, 0, Vector2.SignedAngle(Vector2.up, p - size / 2));
            float dist = Vector3.Distance(cam.transform.position, target.Value);
            markerText.text = $"{dist:0} m";
            float pulse = 1f + 0.08f * Mathf.Sin(Time.time * 5f);
            marker.localScale = Vector3.one * pulse;
        }

        public void SetZone(string name, Habitat habitat)
        {
            zoneText.text = name;
            zoneDot.color = WorldUI.HabitatColor(habitat);
        }

        public void SetTarget(Vector3? worldPos) => target = worldPos;
        public void SetStatus(string text) => statusText.text = text;
        public void Toast(string text, float seconds = 3f) { toastText.text = text; toastUntil = Time.time + seconds; }
        public void ShowMeters(bool show) => meters.gameObject.SetActive(show);

        public void SetMeters(float tension01, float progress01)
        {
            tensionBar.anchorMax = new Vector2(Mathf.Max(0.04f, tension01), 1);
            tensionFill.color = tension01 < 0.5f ? Color.Lerp(WorldUI.Hex("#4ade80"), WorldUI.Hex("#facc15"), tension01 * 2)
                                                 : Color.Lerp(WorldUI.Hex("#facc15"), WorldUI.Hex("#ef4444"), (tension01 - 0.5f) * 2);
            progressBar.anchorMax = new Vector2(Mathf.Max(0.04f, progress01), 1);
        }
    }

    /// <summary>The info card shown next to a caught fish.</summary>
    public sealed class FishCard : UiScreen
    {
        RectTransform card, content;
        float shownAt;

        public static FishCard Create(Transform head)
        {
            var go = new GameObject("FishCard", typeof(RectTransform));
            var c = go.AddComponent<FishCard>();
            c.Head = head;
            c.BuildScreen(20);
            c.card = WorldUI.Panel("Card", c.Root, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-48, 10), new Vector2(660, 900), new Color(0.04f, 0.08f, 0.14f, 0.93f)).rectTransform;
            go.SetActive(false);
            return c;
        }

        Text Label(string text, int size, Vector2 pos, Vector2 sizeRect, FontStyle style = FontStyle.Normal, TextAnchor anchor = TextAnchor.UpperLeft)
        {
            var rt = WorldUI.Rect("Label", content, new Vector2(0, 1), new Vector2(0, 1), pos, sizeRect);
            var t = WorldUI.Text(rt, size, anchor, Vector2.zero, Vector2.one, style);
            t.rectTransform.offsetMin = t.rectTransform.offsetMax = Vector2.zero;
            t.text = text;
            return t;
        }

        void Chip(string text, Color color, Vector2 pos, float width)
        {
            var chip = WorldUI.Panel("Chip", content, new Vector2(0, 1), new Vector2(0, 1), pos, new Vector2(width, 44), color, 0.7f);
            var t = WorldUI.Text(chip.rectTransform, 22, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, FontStyle.Bold);
            t.rectTransform.offsetMin = t.rectTransform.offsetMax = Vector2.zero;
            t.text = text;
        }

        static Color StatusColor(string status) => status switch
        {
            "Least Concern" => WorldUI.Hex("#4ade80"), "Near Threatened" => WorldUI.Hex("#facc15"),
            "Vulnerable" => WorldUI.Hex("#fb923c"), "Endangered" => WorldUI.Hex("#ef4444"), "Critically Endangered" => WorldUI.Hex("#dc2626"),
            _ => WorldUI.Hex("#94a3b8"),
        };

        public void Show(FishSpecies s, float lengthCm, bool isNew)
        {
            if (content) Destroy(content.gameObject);
            content = WorldUI.Rect("Content", card, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero);
            WorldUI.Stretch(content);
            var rarity = WorldUI.RarityColor(s.Rarity);

            var header = WorldUI.Panel("Header", content, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -10), new Vector2(640, 200), Color.Lerp(rarity, Color.black, 0.35f));
            WorldUI.Icon(header.transform, WorldUI.FishIcon, new Vector2(1, 0.5f), new Vector2(-110, 6), new Vector2(170, 85), new Color(s.BodyR, s.BodyG, s.BodyB) * 1.4f + new Color(0.1f, 0.1f, 0.1f));
            if (isNew) Chip("NEW SPECIES!", WorldUI.Hex("#ffb703"), new Vector2(34, -30), 220);
            Label(s.CommonName, 50, new Vector2(34, isNew ? -82 : -52), new Vector2(560, 70), FontStyle.Bold);
            Label($"<i>{s.ScientificName}</i>", 26, new Vector2(34, isNew ? -146 : -122), new Vector2(560, 40)).color = new Color(1, 1, 1, 0.8f);

            float y = -240;
            Label("LENGTH", 20, new Vector2(34, y), new Vector2(200, 30), FontStyle.Bold).color = WorldUI.Hex("#8ba3bd");
            Label($"<b>{lengthCm:0}</b> cm", 44, new Vector2(34, y - 28), new Vector2(240, 60));
            var range = WorldUI.Panel("Range", content, new Vector2(0, 1), new Vector2(0, 1), new Vector2(280, y - 50), new Vector2(340, 14), new Color(1, 1, 1, 0.15f), 0.4f);
            float k = Mathf.InverseLerp(s.MinLengthCm, s.MaxLengthCm, lengthCm);
            WorldUI.Icon(range.transform, WorldUI.Circle, new Vector2(k, 0.5f), Vector2.zero, new Vector2(28, 28), rarity);
            Label($"{s.MinLengthCm:0}", 18, new Vector2(280, y - 70), new Vector2(100, 26)).color = WorldUI.Hex("#8ba3bd");
            Label($"{s.MaxLengthCm:0} cm", 18, new Vector2(520, y - 70), new Vector2(100, 26), FontStyle.Normal, TextAnchor.UpperRight).color = WorldUI.Hex("#8ba3bd");

            y -= 120;
            Chip(s.Habitat.ToString().ToUpper(), WorldUI.HabitatColor(s.Habitat), new Vector2(34, y), 200);
            Chip(s.Rarity.ToString().ToUpper(), rarity, new Vector2(250, y), 200);

            y -= 76;
            Label("DIET", 20, new Vector2(34, y), new Vector2(200, 30), FontStyle.Bold).color = WorldUI.Hex("#8ba3bd");
            Label(s.Diet, 26, new Vector2(34, y - 30), new Vector2(590, 70));
            y -= 104;
            Label("CONSERVATION STATUS", 20, new Vector2(34, y), new Vector2(400, 30), FontStyle.Bold).color = WorldUI.Hex("#8ba3bd");
            WorldUI.Icon(content, WorldUI.Circle, new Vector2(0, 1), new Vector2(46, y - 48), new Vector2(20, 20), StatusColor(s.Conservation));
            Label(s.Conservation, 26, new Vector2(66, y - 32), new Vector2(560, 40));

            y -= 92;
            var fact = WorldUI.Panel("Fact", content, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(600, 190), new Color(1, 1, 1, 0.07f));
            WorldUI.Panel("Bar", fact.transform, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0, 0), new Vector2(8, 170), WorldUI.Hex("#ffd166"), 0.3f);
            var ft = WorldUI.Text(fact.rectTransform, 25, TextAnchor.UpperLeft, Vector2.zero, Vector2.one);
            ft.rectTransform.offsetMin = new Vector2(30, 14); ft.rectTransform.offsetMax = new Vector2(-20, -16);
            ft.text = $"<b><color=#ffd166>Did you know?</color></b>\n{s.Fact}";

            var footer = Label($"{GameInput.ActionHint} to release", 24, new Vector2(0, -846), new Vector2(660, 40), FontStyle.Bold, TextAnchor.MiddleCenter);
            footer.color = WorldUI.Hex("#9fb3c8");
            shownAt = Time.time;
            gameObject.SetActive(true);
        }

        protected override void LateUpdate()
        {
            base.LateUpdate();
            float t = Mathf.Clamp01((Time.time - shownAt) / 0.35f);
            float e = 1 - Mathf.Pow(1 - t, 3);
            card.anchoredPosition = new Vector2(Mathf.Lerp(300, -48, e), 10);
            Group.alpha = e;
        }

        public void Hide() => gameObject.SetActive(false);
    }

    /// <summary>Collection screen listing every species, toggled with Tab / Y / BOOK.</summary>
    public sealed class FishpediaPanel : UiScreen
    {
        RectTransform panel, content;

        public static FishpediaPanel Create(Transform head)
        {
            var go = new GameObject("Fishpedia", typeof(RectTransform));
            var p = go.AddComponent<FishpediaPanel>();
            p.Head = head;
            p.BuildScreen(30);
            p.panel = WorldUI.Panel("Panel", p.Root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1320, 900), new Color(0.03f, 0.07f, 0.12f, 0.95f)).rectTransform;
            go.SetActive(false);
            return p;
        }

        public void Toggle()
        {
            bool show = !gameObject.activeSelf;
            gameObject.SetActive(show);
            if (!show) return;
            if (content) Destroy(content.gameObject);
            content = WorldUI.Rect("Content", panel, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero);
            WorldUI.Stretch(content);

            var title = WorldUI.Text(content, 52, TextAnchor.UpperLeft, new Vector2(0, 1), Vector2.one, FontStyle.Bold);
            title.rectTransform.offsetMin = new Vector2(50, -100); title.rectTransform.offsetMax = new Vector2(-50, -30);
            title.text = "Fishpedia";
            var count = WorldUI.Text(content, 30, TextAnchor.UpperRight, new Vector2(0, 1), Vector2.one, FontStyle.Bold);
            count.rectTransform.offsetMin = new Vector2(50, -90); count.rectTransform.offsetMax = new Vector2(-50, -44);
            count.text = $"<color=#ffd166>{Fishpedia.Count}</color> / {FishDatabase.All.Count} species";
            var bar = WorldUI.Bar(content, new Vector2(0, -110), new Vector2(1220, 14), WorldUI.Hex("#ffd166"), out _);
            bar.anchorMax = new Vector2(Mathf.Max(0.02f, Fishpedia.Count / (float)FishDatabase.All.Count), 1);

            for (int i = 0; i < FishDatabase.All.Count; i++)
            {
                var f = FishDatabase.All[i];
                bool has = Fishpedia.Has(f.Id);
                var pos = new Vector2(50 + (i % 2) * 620, -150 - (i / 2) * 140);
                var entry = WorldUI.Panel("Entry", content, new Vector2(0, 1), new Vector2(0, 1), pos, new Vector2(600, 124), new Color(1, 1, 1, has ? 0.08f : 0.03f));
                var body = new Color(f.BodyR, f.BodyG, f.BodyB) * 1.4f + new Color(0.1f, 0.1f, 0.1f);
                WorldUI.Icon(entry.transform, WorldUI.FishIcon, new Vector2(0, 0.5f), new Vector2(90, 0), new Vector2(130, 65), has ? body : new Color(0.2f, 0.26f, 0.32f));
                var name = WorldUI.Text(entry.rectTransform, 30, TextAnchor.UpperLeft, Vector2.zero, Vector2.one, FontStyle.Bold);
                name.rectTransform.offsetMin = new Vector2(180, 10); name.rectTransform.offsetMax = new Vector2(-20, -18);
                name.text = has ? f.CommonName : "???";
                if (!has) name.color = new Color(1, 1, 1, 0.4f);
                var sub = WorldUI.Text(entry.rectTransform, 22, TextAnchor.LowerLeft, Vector2.zero, Vector2.one);
                sub.rectTransform.offsetMin = new Vector2(180, 18); sub.rectTransform.offsetMax = new Vector2(-20, -10);
                sub.text = has ? $"Best {Fishpedia.Best(f.Id):0} cm  •  {f.Habitat}" : $"Found in {f.Habitat.ToString().ToLower()}";
                sub.color = WorldUI.Hex("#8ba3bd");
                WorldUI.Panel("Rarity", entry.transform, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-16, 0), new Vector2(8, 84), has ? WorldUI.RarityColor(f.Rarity) : new Color(1, 1, 1, 0.1f), 0.3f);
            }
            var hint = WorldUI.Text(content, 24, TextAnchor.LowerCenter, Vector2.zero, new Vector2(1, 0));
            hint.rectTransform.offsetMin = new Vector2(0, 20); hint.rectTransform.offsetMax = new Vector2(0, 60);
            hint.text = GameInput.Mode == ControlMode.Handheld ? "Tap BOOK to close" : "Press Tab / Y to close";
            hint.color = WorldUI.Hex("#9fb3c8");
        }
    }
}
