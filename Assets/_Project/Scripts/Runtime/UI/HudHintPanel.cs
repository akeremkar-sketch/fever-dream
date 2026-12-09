using FeverDream.Core;
using UnityEngine;
using UnityEngine.UI;

namespace FeverDream.UI
{
    /// <summary>
    /// The HUD's hint card (top centre): a key chip and one line of text from <see cref="GameHints"/>. Slides down and
    /// fades in, stays for the hint's time, then slides back up. Runs on unscaled time, so slow motion does not stretch it.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class HudHintPanel : MonoBehaviour
    {
        private const float FadeSeconds = 0.2f;
        private const float SlideDistance = 36f;
        private const float MaxStep = 1f / 20f;

        [SerializeField] private Text keyLabel;
        [SerializeField] private Text hintText;
        [SerializeField] private RectTransform keyChip;
        [Tooltip("Extra width around the key text, so long keys (SOL TIK) still fit their chip.")]
        [SerializeField, Min(0f)] private float keyPadding = 36f;
        [SerializeField, Min(0f)] private float textGap = 22f;
        [SerializeField, Min(0f)] private float minWidth = 420f;
        [Tooltip("Longer hints wrap onto a second line inside this width.")]
        [SerializeField, Min(0f)] private float maxWidth = 960f;

        private CanvasGroup group;
        private RectTransform rect;
        private Vector2 restPosition;
        private float age;
        private float duration = -1f;

        private void Awake()
        {
            group = GetComponent<CanvasGroup>();
            rect = (RectTransform)transform;
            restPosition = rect.anchoredPosition;
            group.alpha = 0f;
        }

        private void OnEnable()
        {
            GameHints.Shown += Show;
        }

        private void OnDisable()
        {
            GameHints.Shown -= Show;
        }

        private void Show(string key, string text, float seconds)
        {
            keyLabel.text = key;
            hintText.text = text;
            if (keyChip != null)
            {
                keyChip.sizeDelta = new Vector2(Mathf.Max(keyChip.sizeDelta.y * 1.4f, keyLabel.preferredWidth + keyPadding), keyChip.sizeDelta.y);
            }
            // The text starts just after the chip, and the card hugs the text.
            var textRect = hintText.rectTransform;
            if (keyChip != null)
            {
                textRect.offsetMin = new Vector2(keyChip.anchoredPosition.x + keyChip.sizeDelta.x + textGap, textRect.offsetMin.y);
            }
            float width = textRect.offsetMin.x - textRect.offsetMax.x + hintText.preferredWidth;
            rect.sizeDelta = new Vector2(Mathf.Clamp(width, minWidth, maxWidth), rect.sizeDelta.y);
            // A hint that replaces a visible one does not slide in again.
            age = group.alpha > 0.5f ? FadeSeconds : 0f;
            duration = seconds;
        }

        private void Update()
        {
            if (duration < 0f)
            {
                return;
            }
            // Capped step: the long first frames of a freshly loaded scene must not use up a hint before it is seen.
            age += Mathf.Min(Time.unscaledDeltaTime, MaxStep);
            float visible = age < duration
                ? Mathf.Clamp01(age / FadeSeconds)
                : 1f - Mathf.Clamp01((age - duration) / FadeSeconds);
            if (age >= duration + FadeSeconds)
            {
                duration = -1f;
            }
            visible = Mathf.SmoothStep(0f, 1f, visible);
            group.alpha = visible;
            rect.anchoredPosition = restPosition + Vector2.up * ((1f - visible) * SlideDistance);
        }
    }
}
