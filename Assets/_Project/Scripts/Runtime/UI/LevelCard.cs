using FeverDream.Progression;
using UnityEngine;
using UnityEngine.UI;

namespace FeverDream.UI
{
    /// <summary>One level on the level select page: chapter, name, best Aura and stars, or a lock.</summary>
    [DisallowMultipleComponent]
    public sealed class LevelCard : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private Image accent;
        [SerializeField] private Text chapterText;
        [SerializeField] private Text nameText;
        [SerializeField] private Text taglineText;
        [SerializeField] private Text bestText;
        [SerializeField] private UiStarRow stars;
        [SerializeField] private GameObject lockOverlay;
        [Tooltip("{0} is the best Aura.")]
        [SerializeField] private string bestFormat = "EN İYİ: {0}";
        [SerializeField] private string newText = "YENİ!";
        [SerializeField] private string lockedText = "ÖNCEKİ BÖLÜMÜ BİTİR";

        public Button Button => button;
        public LevelDefinition Level { get; private set; }

        public void Bind(LevelDefinition level, bool unlocked)
        {
            Level = level;
            var record = GameProgress.Record(level.id);
            chapterText.text = level.chapter.ToString();
            nameText.text = level.displayName;
            taglineText.text = TurkishText.Upper(unlocked ? level.tagline : lockedText);
            bestText.text = !unlocked ? "" : record.completed ? string.Format(bestFormat, record.bestAura) : newText;
            stars.Set(record.stars);
            stars.gameObject.SetActive(unlocked);
            lockOverlay.SetActive(!unlocked);
            accent.color = unlocked ? level.accent : new Color(0.3f, 0.25f, 0.4f, 1f);
            button.interactable = unlocked;
        }
    }
}
