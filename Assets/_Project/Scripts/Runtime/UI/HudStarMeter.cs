using FeverDream.Player;
using FeverDream.Progression;
using UnityEngine;
using UnityEngine.UI;

namespace FeverDream.UI
{
    /// <summary>
    /// Under the Aura counter: the stars the level's Aura has earned so far, a bar towards the next star and the Aura it
    /// needs. Hidden in scenes without a <see cref="LevelSession"/>.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HudStarMeter : MonoBehaviour
    {
        [SerializeField] private UiStarRow stars;
        [SerializeField] private Image progressFill;
        [SerializeField] private Text nextLabel;
        [Tooltip("{0} is the next star's number, {1} the Aura it needs.")]
        [SerializeField] private string nextFormat = "{0}. YILDIZ: {1}";
        [SerializeField] private string allFormat = "3 YILDIZ!";
        [SerializeField, Min(0.01f)] private float fillSpeed = 3f;

        private LevelDefinition level;
        private PlayerContext player;
        private int earned = -1;
        private float fill;

        private void Start()
        {
            level = LevelSession.Current != null ? LevelSession.Current.Level : null;
            gameObject.SetActive(level != null && level.MaxStars > 0);
        }

        private void Update()
        {
            if (player == null)
            {
                player = PlayerContext.Current;
                if (player == null)
                {
                    return;
                }
            }

            int aura = player.Wallet.Total;
            int count = level.StarsFor(aura);
            if (count != earned)
            {
                if (earned >= 0 && count > earned)
                {
                    stars.Reveal(count, 0f, earned);
                }
                else
                {
                    stars.Set(count);
                }
                earned = count;
                nextLabel.text = count >= level.MaxStars
                    ? allFormat
                    : string.Format(nextFormat, count + 1, level.ThresholdFor(count + 1));
            }

            float from = level.ThresholdFor(count);
            float to = level.ThresholdFor(Mathf.Min(count + 1, level.MaxStars));
            float target = count >= level.MaxStars ? 1f : Mathf.Clamp01((aura - from) / Mathf.Max(1f, to - from));
            fill = Mathf.MoveTowards(fill, target, fillSpeed * Time.unscaledDeltaTime);
            if (target < fill && count > 0)
            {
                fill = target;
            }
            progressFill.fillAmount = fill;
        }
    }
}
