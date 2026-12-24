using FeverDream.Core;
using FeverDream.Progression;
using UnityEngine;
using UnityEngine.UI;

namespace FeverDream.UI
{
    /// <summary>Main menu page with one card per level. Finishing a level unlocks the next.</summary>
    [DisallowMultipleComponent]
    public sealed class LevelSelectView : MonoBehaviour
    {
        [SerializeField] private LevelCatalog catalog;
        [Tooltip("One card per level, in catalog order.")]
        [SerializeField] private LevelCard[] cards = new LevelCard[0];
        [SerializeField] private Text totalStarsText;
        [SerializeField] private Button backButton;
        [Header("Enemy test arena")]
        [Tooltip("Always open and outside the chapter order: it has no goal, stars or record.")]
        [SerializeField] private Button testArenaButton;
        [SerializeField] private string testArenaScene = "L_TestArena";
        [Tooltip("{0} stars earned, {1} stars possible.")]
        [SerializeField] private string totalStarsFormat = "★ {0} / {1}";

        public Button BackButton => backButton;
        public bool IsShown => gameObject.activeSelf;

        private void Awake()
        {
            foreach (var card in cards)
            {
                var bound = card;
                card.Button.onClick.AddListener(() => SceneFlow.Load(bound.Level.sceneName));
            }
            if (testArenaButton != null)
            {
                testArenaButton.onClick.AddListener(() => SceneFlow.Load(testArenaScene));
            }
        }

        public void Show(bool show)
        {
            gameObject.SetActive(show);
            if (show)
            {
                Refresh();
            }
        }

        /// <summary>The newest unlocked level, where Play should put the selection.</summary>
        public Button DefaultButton
        {
            get
            {
                Button last = cards.Length > 0 ? cards[0].Button : backButton;
                foreach (var card in cards)
                {
                    if (card.gameObject.activeSelf && card.Level != null && card.Button.interactable)
                    {
                        last = card.Button;
                        if (!GameProgress.Record(card.Level.id).completed)
                        {
                            break;
                        }
                    }
                }
                return last;
            }
        }

        private void Refresh()
        {
            int possible = 0;
            for (int i = 0; i < cards.Length; i++)
            {
                bool exists = i < catalog.levels.Length;
                cards[i].gameObject.SetActive(exists);
                if (exists)
                {
                    var level = catalog.levels[i];
                    cards[i].Bind(level, catalog.IsUnlocked(level));
                    possible += level.MaxStars;
                }
            }
            totalStarsText.text = string.Format(totalStarsFormat, catalog.TotalStars(), possible);
        }
    }
}
