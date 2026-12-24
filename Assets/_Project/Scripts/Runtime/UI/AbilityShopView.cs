using FeverDream.Progression;
using UnityEngine;
using UnityEngine.UI;

namespace FeverDream.UI
{
    /// <summary>Main menu page where Aura Points buy movement abilities and owned ones are switched on and off.</summary>
    [DisallowMultipleComponent]
    public sealed class AbilityShopView : MonoBehaviour
    {
        [SerializeField] private AbilityCatalog catalog;
        [Tooltip("One card per ability, in catalog order.")]
        [SerializeField] private AbilityCard[] cards = new AbilityCard[0];
        [SerializeField] private Button backButton;
        [Tooltip("Pops by itself when its text changes (UiPunchOnChange on it).")]
        [SerializeField] private Text feedbackText;
        [Tooltip("{0} is the ability's name.")]
        [SerializeField] private string boughtFormat = "{0} SENİN! HER BÖLÜMDE ÇALIŞIR.";
        [SerializeField] private string activatedFormat = "{0} AÇILDI.";
        [SerializeField] private string deactivatedFormat = "{0} KAPATILDI.";
        [SerializeField] private string idleText = "ALDIĞIN YETENEKLER HER BÖLÜMDE ÇALIŞIR.";

        public Button BackButton => backButton;
        public Button DefaultButton => cards.Length > 0 ? cards[0].Button : backButton;

        private void Awake()
        {
            foreach (var card in cards)
            {
                card.Acted += HandleActed;
            }
        }

        private void OnEnable()
        {
            GameProgress.Changed += RefreshCards;
        }

        private void OnDisable()
        {
            GameProgress.Changed -= RefreshCards;
        }

        public void Show(bool show)
        {
            gameObject.SetActive(show);
            if (!show)
            {
                return;
            }
            for (int i = 0; i < cards.Length; i++)
            {
                bool exists = i < catalog.abilities.Length;
                cards[i].gameObject.SetActive(exists);
                if (exists)
                {
                    cards[i].Bind(catalog.abilities[i]);
                }
            }
            feedbackText.text = idleText;
        }

        private void RefreshCards()
        {
            foreach (var card in cards)
            {
                if (card.gameObject.activeSelf)
                {
                    card.Refresh();
                }
            }
        }

        private void HandleActed(AbilityDefinition definition, bool bought)
        {
            string format = bought ? boughtFormat : GameProgress.IsAbilityActive(definition.ability) ? activatedFormat : deactivatedFormat;
            feedbackText.text = string.Format(format, definition.displayName);
        }
    }
}
