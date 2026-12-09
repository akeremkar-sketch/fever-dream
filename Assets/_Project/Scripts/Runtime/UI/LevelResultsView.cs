using FeverDream.Core;
using FeverDream.Progression;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FeverDream.UI
{
    /// <summary>
    /// End-of-level screen: counts up the level's Aura, reveals the stars it earned, shows the run's statistics and what
    /// went into the bank, and offers the next level, a retry or the main menu. Opens a moment after the goal is reached so
    /// the alter ego's line can play. The game stays paused while it is open.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class LevelResultsView : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private CanvasGroup panelGroup;
        [SerializeField] private Text titleText;
        [SerializeField] private Text levelText;
        [SerializeField] private Text auraText;
        [SerializeField] private UiStarRow stars;
        [SerializeField] private GameObject newBestBadge;
        [SerializeField] private Text thresholdsText;
        [SerializeField] private Text statsText;
        [SerializeField] private Text bankText;
        [SerializeField] private Button nextButton;
        [SerializeField] private Button retryButton;
        [SerializeField] private Button mainMenuButton;

        [SerializeField] private string mainMenuScene = "MENU_Main";
        [SerializeField] private string completeTitle = "BÖLÜM TAMAMLANDI";
        [SerializeField] private string finalTitle = "RÜYA BİTTİ!";
        [Tooltip("{0} chapter, {1} level name.")]
        [SerializeField] private string levelFormat = "BÖLÜM {0} · {1}";
        [Tooltip("{0} time, {1} kills, {2} best combo, {3} downs.")]
        [SerializeField] private string statsFormat = "SÜRE {0}   ·   DÜŞMAN {1}   ·   EN İYİ KOMBO {2}   ·   DÜŞÜŞ {3}";
        [Tooltip("{0} Aura banked, {1} bank total.")]
        [SerializeField] private string bankFormat = "+{0} AURA PUANI CÜZDANA   ·   CÜZDAN: {1}";
        [Tooltip("{0} {1} {2}: the three star thresholds.")]
        [SerializeField] private string thresholdsFormat = "★ {0}     ★★ {1}     ★★★ {2}";

        [Tooltip("Real-time seconds between reaching the goal and the screen.")]
        [SerializeField, Min(0f)] private float openDelay = 2.5f;
        [SerializeField, Min(0.05f)] private float countDuration = 1.1f;
        [Tooltip("Real-time seconds the buttons ignore input after the screen opens: the player may still be attacking.")]
        [SerializeField, Min(0f)] private float inputDelay = 0.6f;

        private LevelResult result;
        private LevelDefinition next;
        private float openTime = -1f;
        private float shownTime = -1f;
        private bool starsStarted;
        private Vector2 retryPosition;
        private Vector2 mainMenuPosition;

        public bool IsOpen => panel.activeSelf;

        private void Awake()
        {
            nextButton.onClick.AddListener(() => SceneFlow.Load(next.sceneName));
            retryButton.onClick.AddListener(SceneFlow.ReloadActive);
            mainMenuButton.onClick.AddListener(() => SceneFlow.Load(mainMenuScene));
            retryPosition = ((RectTransform)retryButton.transform).anchoredPosition;
            mainMenuPosition = ((RectTransform)mainMenuButton.transform).anchoredPosition;
            panel.SetActive(false);
        }

        private void OnEnable()
        {
            LevelSession.Finished += HandleFinished;
        }

        private void OnDisable()
        {
            LevelSession.Finished -= HandleFinished;
            if (IsOpen)
            {
                panel.SetActive(false);
                GamePause.SetPaused(false);
            }
        }

        private void HandleFinished(LevelResult levelResult)
        {
            result = levelResult;
            var session = LevelSession.Current;
            next = session != null && session.Catalog != null ? session.Catalog.Next(result.Level) : null;
            openTime = Time.unscaledTime + openDelay;
        }

        private void Update()
        {
            if (openTime >= 0f && Time.unscaledTime >= openTime)
            {
                openTime = -1f;
                Open();
            }
            if (!IsOpen)
            {
                return;
            }

            float elapsed = Time.unscaledTime - shownTime;
            float t = Mathf.Clamp01(elapsed / countDuration);
            auraText.text = Mathf.RoundToInt(result.Aura * (1f - (1f - t) * (1f - t) * (1f - t))).ToString();
            if (t >= 1f && !starsStarted)
            {
                starsStarted = true;
                stars.Reveal(result.Stars, 0.1f);
                newBestBadge.SetActive(result.NewBest && result.Aura > 0);
            }
            if (!panelGroup.interactable && elapsed >= inputDelay)
            {
                panelGroup.interactable = true;
                panelGroup.blocksRaycasts = true;
                Select(next != null ? nextButton : retryButton);
            }
        }

        private void Open()
        {
            var level = result.Level;
            titleText.text = next == null ? finalTitle : completeTitle;
            levelText.text = string.Format(levelFormat, level.chapter, level.displayName);
            thresholdsText.text = string.Format(thresholdsFormat, level.ThresholdFor(1), level.ThresholdFor(2), level.ThresholdFor(3));
            statsText.text = string.Format(statsFormat, FormatTime(result.Time), result.Kills, result.BestCombo, result.Downs);
            bankText.text = string.Format(bankFormat, result.Aura, result.BankAfter);
            nextButton.gameObject.SetActive(next != null);
            // Without Next (the last level) the two remaining buttons move to the middle of the row.
            float shift = next == null ? (((RectTransform)nextButton.transform).anchoredPosition.x - retryPosition.x) * 0.5f : 0f;
            ((RectTransform)retryButton.transform).anchoredPosition = retryPosition + new Vector2(shift, 0f);
            ((RectTransform)mainMenuButton.transform).anchoredPosition = mainMenuPosition + new Vector2(shift, 0f);
            auraText.text = "0";
            stars.Set(0);
            newBestBadge.SetActive(false);
            starsStarted = false;

            panel.SetActive(true);
            panelGroup.interactable = false;
            panelGroup.blocksRaycasts = false;
            Select(null);
            shownTime = Time.unscaledTime;
            GamePause.SetPaused(true);
        }

        private static string FormatTime(float seconds)
        {
            int total = Mathf.FloorToInt(seconds);
            return $"{total / 60}:{total % 60:00}";
        }

        private static void Select(Button button)
        {
            if (EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(button != null ? button.gameObject : null);
            }
        }
    }
}
