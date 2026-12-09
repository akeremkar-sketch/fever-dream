using System;
using FeverDream.Progression;
using UnityEngine;
using UnityEngine.UI;

namespace FeverDream.UI
{
    /// <summary>One weapon in the shop: picture, stats, and a button that buys, equips or shows it is equipped.</summary>
    [DisallowMultipleComponent]
    public sealed class WeaponCard : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private Text buttonLabel;
        [SerializeField] private Image accent;
        [SerializeField] private Image icon;
        [SerializeField] private Text nameText;
        [SerializeField] private Text descriptionText;
        [Tooltip("Speed, power, reach and air, as fill images (fill amount = stat / 5).")]
        [SerializeField] private Image[] statFills = new Image[4];
        [Tooltip("Optional tag shown while this weapon is equipped.")]
        [SerializeField] private GameObject equippedBadge;
        [Tooltip("{0} is the price.")]
        [SerializeField] private string buyFormat = "SATIN AL · {0}";
        [SerializeField] private string equipText = "KUŞAN";
        [SerializeField] private string equippedText = "KUŞANILDI";
        [Tooltip("{0} is how much Aura is missing.")]
        [SerializeField] private string missingFormat = "{0} AURA EKSİK";

        private WeaponDefinition weapon;
        private WeaponCatalog catalog;

        public Button Button => button;
        /// <summary>The card's button was pressed: bought (true) or equipped (false).</summary>
        public event Action<WeaponDefinition, bool> Acted;

        private void Awake()
        {
            button.onClick.AddListener(Act);
        }

        public void Bind(WeaponDefinition definition, WeaponCatalog weapons)
        {
            weapon = definition;
            catalog = weapons;
            nameText.text = weapon.displayName;
            descriptionText.text = weapon.description;
            if (weapon.icon != null)
            {
                icon.sprite = weapon.icon;
            }
            accent.color = weapon.accent;
            int[] stats = { weapon.speed, weapon.power, weapon.reach, weapon.air };
            for (int i = 0; i < statFills.Length && i < stats.Length; i++)
            {
                statFills[i].fillAmount = stats[i] / 5f;
            }
            Refresh();
        }

        public void Refresh()
        {
            bool owned = catalog.IsOwned(weapon);
            bool equipped = catalog.Equipped == weapon;
            if (equippedBadge != null)
            {
                equippedBadge.SetActive(equipped);
            }
            if (equipped)
            {
                buttonLabel.text = equippedText;
            }
            else if (owned)
            {
                buttonLabel.text = equipText;
            }
            else if (GameProgress.AuraBank >= weapon.price)
            {
                buttonLabel.text = string.Format(buyFormat, weapon.price);
            }
            else
            {
                buttonLabel.text = string.Format(missingFormat, weapon.price - GameProgress.AuraBank);
            }
            icon.color = owned ? Color.white : new Color(0.55f, 0.5f, 0.7f, 1f);
        }

        private void Act()
        {
            if (catalog.Equipped == weapon)
            {
                return;
            }
            if (catalog.IsOwned(weapon))
            {
                GameProgress.Equip(weapon);
                Acted?.Invoke(weapon, false);
            }
            else if (GameProgress.Buy(weapon))
            {
                Acted?.Invoke(weapon, true);
            }
        }
    }
}
