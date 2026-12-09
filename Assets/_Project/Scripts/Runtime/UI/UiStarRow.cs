using UnityEngine;
using UnityEngine.UI;

namespace FeverDream.UI
{
    /// <summary>A row of star images: lit ones in the earned colour, the rest dim. Can reveal them one by one with a pop.</summary>
    [DisallowMultipleComponent]
    public sealed class UiStarRow : MonoBehaviour
    {
        [SerializeField] private Image[] stars = new Image[0];
        [SerializeField] private Color litColor = new Color(1f, 0.84f, 0.25f, 1f);
        [SerializeField] private Color dimColor = new Color(0.22f, 0.13f, 0.38f, 1f);
        [Tooltip("Real-time seconds between two stars of a reveal.")]
        [SerializeField, Min(0f)] private float revealInterval = 0.35f;
        [SerializeField, Min(1f)] private float popScale = 1.6f;
        [SerializeField, Min(0.01f)] private float popDuration = 0.25f;

        private int target;
        private int shown;
        private float nextRevealTime = -1f;
        private int popping = -1;
        private float popStart;

        /// <summary>Raised when a star lights up during a reveal, with its 1-based number.</summary>
        public event System.Action<int> StarRevealed;

        public void Set(int count)
        {
            target = shown = Mathf.Clamp(count, 0, stars.Length);
            nextRevealTime = -1f;
            popping = -1;
            Apply();
        }

        /// <summary>
        /// Lights stars in turn, after the delay, until <paramref name="count"/> are lit. The first
        /// <paramref name="alreadyLit"/> stay lit without popping again.
        /// </summary>
        public void Reveal(int count, float delay, int alreadyLit = 0)
        {
            target = Mathf.Clamp(count, 0, stars.Length);
            shown = Mathf.Clamp(alreadyLit, 0, target);
            popping = -1;
            nextRevealTime = shown < target ? Time.unscaledTime + delay : -1f;
            Apply();
        }

        private void Update()
        {
            if (nextRevealTime >= 0f && Time.unscaledTime >= nextRevealTime)
            {
                popping = shown;
                popStart = Time.unscaledTime;
                shown++;
                Apply();
                StarRevealed?.Invoke(shown);
                nextRevealTime = shown < target ? Time.unscaledTime + revealInterval : -1f;
            }
            if (popping >= 0)
            {
                float t = Mathf.Clamp01((Time.unscaledTime - popStart) / popDuration);
                float scale = Mathf.Lerp(popScale, 1f, 1f - (1f - t) * (1f - t));
                stars[popping].rectTransform.localScale = Vector3.one * scale;
                if (t >= 1f)
                {
                    popping = -1;
                }
            }
        }

        private void Apply()
        {
            for (int i = 0; i < stars.Length; i++)
            {
                stars[i].color = i < shown ? litColor : dimColor;
                if (i != popping)
                {
                    stars[i].rectTransform.localScale = Vector3.one;
                }
            }
        }
    }
}
