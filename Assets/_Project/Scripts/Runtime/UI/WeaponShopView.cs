using FeverDream.Progression;
using UnityEngine;
using UnityEngine.UI;

namespace FeverDream.UI
{
    /// <summary>Main menu page where Aura Points buy Tsunagi forms and the one taken into levels is chosen.</summary>
    [DisallowMultipleComponent]
    public sealed class WeaponShopView : MonoBehaviour
    {
        [SerializeField] private WeaponCatalog catalog;
        [Tooltip("One card per weapon, in catalog order.")]
        [SerializeField] private WeaponCard[] cards = new WeaponCard[0];
        [SerializeField] private Button backButton;
        [Tooltip("Pops by itself when its text changes (UiPunchOnChange on it).")]
        [SerializeField] private Text feedbackText;
        [Tooltip("{0} is the weapon's name.")]
        [SerializeField] private string boughtFormat = "{0} SENİN! KUŞANILDI.";
        [SerializeField] private string equippedFormat = "{0} KUŞANILDI.";
        [SerializeField] private string idleText = "AURA PUANI BÖLÜM SONUNDA CÜZDANA EKLENİR.";

        public Button BackButton => backButton;
        public bool IsShown => gameObject.activeSelf;
        public Button DefaultButton => cards.Length > 0 ? cards[0].Button : backButton;

        private void Awake()
        {
            for (int i = 0; i < cards.Length; i++)
            {
                cards[i].Acted += HandleActed;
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
                bool exists = i < catalog.weapons.Length;
                cards[i].gameObject.SetActive(exists);
                if (exists)
                {
                    cards[i].Bind(catalog.weapons[i], catalog);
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

        private void HandleActed(WeaponDefinition weapon, bool bought)
        {
            feedbackText.text = string.Format(bought ? boughtFormat : equippedFormat, weapon.displayName);
        }
    }
}
