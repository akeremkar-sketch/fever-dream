using System;
using FeverDream.Progression;
using UnityEngine;
using UnityEngine.UI;

namespace FeverDream.UI
{
    /// <summary>One movement ability in the shop: what it does, how it is used, and a button that buys it or switches it on and off.</summary>
    [DisallowMultipleComponent]
    public sealed class AbilityCard : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private Text buttonLabel;
        [SerializeField] private Image accent;
        [SerializeField] private Image icon;
        [SerializeField] private Text nameText;
        [SerializeField] private Text descriptionText;
        [SerializeField] private Text keyText;
        [SerializeField] private Text howToText;
        [Tooltip("{0} is the price.")]
        [SerializeField] private string buyFormat = "SATIN AL · {0}";
        [Tooltip("{0} is how much Aura is missing.")]
        [SerializeField] private string missingFormat = "{0} AURA EKSİK";
        [SerializeField] private string activeText = "AÇIK";
        [SerializeField] private string inactiveText = "KAPALI";
        [SerializeField] private Color lockedIconColor = new Color(0.55f, 0.5f, 0.7f, 1f);
        [SerializeField] private ActiveButtonStyle activeStyle = new ActiveButtonStyle();

        private AbilityDefinition definition;

        public Button Button => button;
        /// <summary>The card's button bought the ability (true) or switched it on or off (false).</summary>
        public event Action<AbilityDefinition, bool> Acted;

        private void Awake()
        {
            button.onClick.AddListener(Act);
            activeStyle.Capture(button, buttonLabel);
        }

        public void Bind(AbilityDefinition ability)
        {
            definition = ability;
            nameText.text = ability.displayName;
            descriptionText.text = TurkishText.Upper(ability.description);
            keyText.text = ability.key;
            howToText.text = ability.howTo;
            icon.sprite = ability.icon;
            accent.color = ability.accent;
            Refresh();
        }

        public void Refresh()
        {
            bool owned = GameProgress.OwnsAbility(definition.ability);
            bool active = GameProgress.IsAbilityActive(definition.ability);
            int missing = definition.price - GameProgress.AuraBank;
            buttonLabel.text = owned ? (active ? activeText : inactiveText)
                : string.Format(missing > 0 ? missingFormat : buyFormat, missing > 0 ? missing : definition.price);
            icon.color = active ? Color.white : lockedIconColor;
            activeStyle.Apply(active);
        }

        private void Act()
        {
            if (GameProgress.OwnsAbility(definition.ability))
            {
                GameProgress.SetAbilityActive(definition.ability, !GameProgress.IsAbilityActive(definition.ability));
                Acted?.Invoke(definition, false);
            }
            else if (GameProgress.Buy(definition))
            {
                Acted?.Invoke(definition, true);
            }
        }
    }
}
