using System.Collections.Generic;
using FishingVoyage.Core;
using FishingVoyage.Data;
using UnityEngine;
using UnityEngine.UI;

namespace FishingVoyage.UI
{
    /// <summary>Helpers for world-space uGUI panels (1 px = 1 mm) that work in VR and on desktop.</summary>
    public static class WorldUI
    {
        static Font font;
        public static Font Font => font ??= Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        public static RectTransform Canvas(string name, Vector2 sizePx, Color background)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(Image));
            go.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = sizePx;
            rt.localScale = Vector3.one * 0.001f;
            go.GetComponent<Image>().color = background;
            return rt;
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
            t.color = Color.white; t.supportRichText = true;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            return t;
        }

        public static Image Bar(RectTransform parent, Vector2 min, Vector2 max, Color fill)
        {
            var bg = new GameObject("BarBg", typeof(RectTransform), typeof(Image));
            var bgRt = bg.GetComponent<RectTransform>();
            bgRt.SetParent(parent, false);
            bgRt.anchorMin = min; bgRt.anchorMax = max; bgRt.offsetMin = new Vector2(20, 4); bgRt.offsetMax = new Vector2(-20, -4);
            bg.GetComponent<Image>().color = new Color(0, 0, 0, 0.6f);
            var fg = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            var fgRt = fg.GetComponent<RectTransform>();
            fgRt.SetParent(bgRt, false);
            fgRt.anchorMin = Vector2.zero; fgRt.anchorMax = Vector2.one; fgRt.offsetMin = fgRt.offsetMax = Vector2.zero;
            var img = fg.GetComponent<Image>();
            img.color = fill;
            img.sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), Vector2.one * 0.5f);
            img.type = Image.Type.Filled;
            img.fillMethod = Image.FillMethod.Horizontal;
            return img;
        }

        /// <summary>Smoothly keeps a panel in front of the head (lazy follow keeps VR comfortable).</summary>
        public static void Follow(Transform panel, Transform head, Vector3 offset, float lerp)
        {
            var flatFwd = Vector3.ProjectOnPlane(head.forward, Vector3.up).normalized;
            if (flatFwd.sqrMagnitude < 0.01f) flatFwd = head.forward;
            var rot = Quaternion.LookRotation(flatFwd);
            var target = head.position + rot * offset;
            panel.position = Vector3.Lerp(panel.position, target, lerp);
            panel.rotation = Quaternion.Slerp(panel.rotation, Quaternion.LookRotation(panel.position - head.position), lerp);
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

    /// <summary>Head-locked HUD: zone, status, nearest spot, and the reel tension / progress meters.</summary>
    public sealed class Hud : MonoBehaviour
    {
        public static Hud Instance { get; private set; }
        public Transform Head;
        Text zoneText, statusText, toastText;
        Image tension, progress;
        GameObject meters;
        float toastUntil;

        void Awake()
        {
            Instance = this;
            var rt = WorldUI.Canvas("HUD", new Vector2(700, 300), new Color(0, 0, 0, 0.35f));
            rt.SetParent(transform, false);
            zoneText = WorldUI.Text(rt, 28, TextAnchor.UpperLeft, new Vector2(0, 0.78f), Vector2.one, FontStyle.Bold);
            statusText = WorldUI.Text(rt, 30, TextAnchor.UpperLeft, new Vector2(0, 0.4f), new Vector2(1, 0.8f));
            toastText = WorldUI.Text(rt, 30, TextAnchor.MiddleCenter, new Vector2(0, 0.26f), new Vector2(1, 0.45f), FontStyle.Bold);
            toastText.color = new Color(1f, 0.9f, 0.4f);
            meters = new GameObject("Meters", typeof(RectTransform));
            var mrt = meters.GetComponent<RectTransform>();
            mrt.SetParent(rt, false);
            mrt.anchorMin = Vector2.zero; mrt.anchorMax = new Vector2(1, 0.27f); mrt.offsetMin = mrt.offsetMax = Vector2.zero;
            tension = WorldUI.Bar(mrt, new Vector2(0, 0.5f), Vector2.one, Color.green);
            progress = WorldUI.Bar(mrt, Vector2.zero, new Vector2(1, 0.5f), new Color(0.3f, 0.7f, 1f));
            meters.SetActive(false);
        }

        void LateUpdate()
        {
            if (Head) WorldUI.Follow(transform, Head, new Vector3(0, -0.38f, 1.1f), Time.deltaTime * 4f);
            if (Time.time > toastUntil) toastText.text = "";
        }

        public void SetZone(string text) => zoneText.text = text;
        public void SetStatus(string text) => statusText.text = text;
        public void Toast(string text, float seconds = 3f) { toastText.text = text; toastUntil = Time.time + seconds; }
        public void ShowMeters(bool show) => meters.SetActive(show);

        public void SetMeters(float tension01, float progress01)
        {
            tension.fillAmount = tension01;
            tension.color = Color.Lerp(Color.green, Color.red, tension01);
            progress.fillAmount = progress01;
        }
    }

    /// <summary>The info card shown next to a caught fish.</summary>
    public sealed class FishCard : MonoBehaviour
    {
        Text title, body;

        public static FishCard Create()
        {
            var rt = WorldUI.Canvas("FishCard", new Vector2(560, 620), new Color(0.04f, 0.1f, 0.18f, 0.9f));
            var card = rt.gameObject.AddComponent<FishCard>();
            card.title = WorldUI.Text(rt, 40, TextAnchor.UpperLeft, new Vector2(0, 0.8f), Vector2.one, FontStyle.Bold);
            card.body = WorldUI.Text(rt, 25, TextAnchor.UpperLeft, Vector2.zero, new Vector2(1, 0.82f));
            rt.gameObject.SetActive(false);
            return card;
        }

        public void Show(FishSpecies s, float lengthCm, bool isNew)
        {
            title.text = (isNew ? "<color=#ffd84d>NEW!</color> " : "") + s.CommonName;
            string rarity = s.Rarity switch
            {
                Rarity.Common => "Common", Rarity.Uncommon => "<color=#7fd4ff>Uncommon</color>",
                Rarity.Rare => "<color=#d58cff>Rare</color>", _ => "<color=#ffb347>LEGENDARY</color>",
            };
            body.text =
                $"<i>{s.ScientificName}</i>\n\n" +
                $"<b>Length:</b> {lengthCm:0} cm  (species range {s.MinLengthCm:0}–{s.MaxLengthCm:0} cm)\n" +
                $"<b>Habitat:</b> {s.Habitat}   <b>Rarity:</b> {rarity}\n" +
                $"<b>Diet:</b> {s.Diet}\n" +
                $"<b>Status:</b> {s.Conservation}\n\n" +
                $"<b>Did you know?</b> {s.Fact}\n\n" +
                $"<color=#9fb3c8>Fishpedia {Fishpedia.Count}/{FishDatabase.All.Count}  •  {GameInput.ActionHint} to release</color>";
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);
    }

    /// <summary>Collection screen listing every species, toggled with Y / Tab.</summary>
    public sealed class FishpediaPanel : MonoBehaviour
    {
        Text list;
        public Transform Head;

        public static FishpediaPanel Create(Transform head)
        {
            var rt = WorldUI.Canvas("Fishpedia", new Vector2(700, 760), new Color(0.05f, 0.08f, 0.12f, 0.92f));
            var panel = rt.gameObject.AddComponent<FishpediaPanel>();
            panel.Head = head;
            panel.list = WorldUI.Text(rt, 28, TextAnchor.UpperLeft, Vector2.zero, Vector2.one);
            rt.gameObject.SetActive(false);
            return panel;
        }

        public void Toggle()
        {
            bool show = !gameObject.activeSelf;
            gameObject.SetActive(show);
            if (!show) return;
            var lines = new List<string> { $"<b><size=40>Fishpedia  {Fishpedia.Count}/{FishDatabase.All.Count}</size></b>\n" };
            foreach (var f in FishDatabase.All)
                lines.Add(Fishpedia.Has(f.Id)
                    ? $"✔ <b>{f.CommonName}</b> — best {Fishpedia.Best(f.Id):0} cm  <color=#9fb3c8>({f.Habitat})</color>"
                    : $"<color=#667788>?  ??? — found in {f.Habitat.ToString().ToLower()} water</color>");
            list.text = string.Join("\n", lines);
            transform.position = Head.position + Vector3.ProjectOnPlane(Head.forward, Vector3.up).normalized * 1.2f;
            transform.rotation = Quaternion.LookRotation(transform.position - Head.position);
        }
    }
}
