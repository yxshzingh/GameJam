using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MeteorDuel
{
    /// <summary>Small helpers for building the interface from code.</summary>
    public static class Ui
    {
        public static readonly Color Panel = new Color(0.06f, 0.07f, 0.1f, 0.88f);
        public static readonly Color Accent = new Color(1f, 0.55f, 0.2f);
        public static readonly Color Quiet = new Color(0.75f, 0.78f, 0.82f);

        private static TMP_FontAsset font;

        public static RectTransform Canvas(string name, int order)
        {
            var holder = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = holder.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = order;

            // Scales with the window, unlike a fixed-pixel layout.
            var scaler = holder.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            return (RectTransform)holder.transform;
        }

        /// <summary>Places a box by its anchor point, offset from there, and size.</summary>
        public static RectTransform Box(Transform parent, string name, Vector2 anchor,
                                        Vector2 offset, Vector2 size)
        {
            var box = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            box.SetParent(parent, false);
            box.anchorMin = anchor;
            box.anchorMax = anchor;
            box.pivot = anchor;
            box.anchoredPosition = offset;
            box.sizeDelta = size;
            return box;
        }

        public static Image Fill(Transform parent, string name, Color color)
        {
            RectTransform box = Box(parent, name, Vector2.zero, Vector2.zero, Vector2.zero);
            box.anchorMax = Vector2.one;
            return Paint(box, color);
        }

        public static Image Paint(RectTransform box, Color color)
        {
            var image = box.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        public static TextMeshProUGUI Text(Transform parent, string words, float size, Vector2 anchor,
                                           Vector2 offset, Vector2 area, TextAlignmentOptions align)
        {
            RectTransform box = Box(parent, "Text", anchor, offset, area);
            var text = box.gameObject.AddComponent<TextMeshProUGUI>();
            if (font == null) font = Resources.Load<TMP_FontAsset>("Fonts/Electronic Highway Sign SDF");
            if (font != null) text.font = font;
            text.text = words;
            text.fontSize = size;
            text.alignment = align;
            text.color = Color.white;
            text.raycastTarget = false;
            return text;
        }

        public static Button Button(Transform parent, string words, Vector2 anchor, Vector2 offset,
                                    Vector2 size, UnityAction action)
        {
            RectTransform box = Box(parent, words, anchor, offset, size);
            Image image = Paint(box, Color.white);
            image.raycastTarget = true;

            var button = box.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            ColorBlock colors = button.colors;
            colors.normalColor = new Color(0.2f, 0.23f, 0.3f);
            colors.highlightedColor = new Color(0.34f, 0.38f, 0.48f);
            colors.selectedColor = Accent;
            colors.pressedColor = new Color(0.75f, 0.38f, 0.12f);
            button.colors = colors;
            button.onClick.AddListener(() => GameAudio.Play(Core.SoundSynth.Click));
            button.onClick.AddListener(action);

            Vector2 centre = new Vector2(0.5f, 0.5f);
            Text(box, words, size.y * 0.5f, centre, Vector2.zero, size, TextAlignmentOptions.Center);
            return button;
        }

        /// <summary>Selects a button so that menus also work from the keyboard.</summary>
        public static void Select(Button button)
        {
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(button.gameObject);
        }

        public static string Seconds(float seconds) => seconds.ToString("0.0") + " s";
    }
}
