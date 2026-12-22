using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JoyChick95
{
    /// <summary>
    /// Reusable UI Builder helpers enforcing DESIGN.md colors, VT323Regular weight (zero faux bold),
    /// and crisp pixel panel framing across all Menu, Key Mapping, HUD, and Scorecard overlays.
    /// </summary>
    public static class UIPanelStyles
    {
        private static TMP_FontAsset _cachedFont;

        public static TMP_FontAsset GetPixelFont()
        {
            if (_cachedFont != null) return _cachedFont;
            var loaded = Resources.Load<TMP_FontAsset>("Fonts/VT323-Regular SDF");
            if (loaded != null) { _cachedFont = loaded; return _cachedFont; }

            var ttf = Resources.Load<Font>("Fonts/VT323-Regular");
            if (ttf != null)
            {
                _cachedFont = TMP_FontAsset.CreateFontAsset(ttf);
                return _cachedFont;
            }
            return TMP_Settings.defaultFontAsset;
        }

        public static GameObject CreatePanel(Transform parent, string name, Vector2 size, Color bg, Color border)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Outline));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = size;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            go.GetComponent<Image>().color = bg;
            var ol = go.GetComponent<Outline>();
            ol.effectColor = border;
            ol.effectDistance = new Vector2(3, -3);
            return go;
        }

        public static TMP_Text CreateText(Transform parent, string text, int size, Color col, TextAlignmentOptions align = TextAlignmentOptions.Left)
        {
            var go = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            var tmp = go.GetComponent<TextMeshProUGUI>();
            var f = GetPixelFont();
            if (f != null) tmp.font = f;
            tmp.text = text;
            tmp.fontSize = size;
            tmp.fontStyle = FontStyles.Normal; // No faux bold per DESIGN.md!
            tmp.color = col;
            tmp.alignment = align;
            tmp.textWrappingMode = TextWrappingModes.Normal;
            return tmp;
        }

        public static Button CreateButton(
            Transform parent,
            string label,
            Vector2 anchoredPos,
            Vector2 size,
            Color fill,
            Color border,
            Color textColor,
            int fontSize,
            UnityEngine.Events.UnityAction onClick)
        {
            var go = new GameObject($"Btn_{label}", typeof(RectTransform), typeof(Image), typeof(Outline), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = size;
            rt.anchoredPosition = anchoredPos;

            go.GetComponent<Image>().color = fill;
            var ol = go.GetComponent<Outline>();
            ol.effectColor = border;
            ol.effectDistance = new Vector2(2, -2);

            var btn = go.GetComponent<Button>();
            btn.onClick.AddListener(() =>
            {
                AudioManager.Instance?.PlaySfx("sfx_blip");
                onClick?.Invoke();
            });

            var tmp = CreateText(go.transform, label, fontSize, textColor, TextAlignmentOptions.Center);
            var trt = tmp.GetComponent<RectTransform>();
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = new Vector2(6, 2);
            trt.offsetMax = new Vector2(-6, -2);
            return btn;
        }
    }
}
