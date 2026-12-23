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
        [Tooltip("Speed, power, reach and air, in the weapon's accent colour.")]
        [SerializeField] private UiStatBar[] statBars = new UiStatBar[4];
        [Tooltip("Optional tag shown while this weapon is equipped.")]
        [SerializeField] private GameObject equippedBadge;
        [Tooltip("{0} is the price.")]
        [SerializeField] private string buyFormat = "SATIN AL · {0}";
        [SerializeField] private string equipText = "KUŞAN";
        [SerializeField] private string equippedText = "KUŞANILDI";
        [Tooltip("{0} is how much Aura is missing.")]
        [SerializeField] private string missingFormat = "{0} AURA EKSİK";
        [Header("Equipped Button")]
        [Tooltip("The equipped weapon's button turns cyan, so it reads apart from the plum buy and equip buttons.")]
        [SerializeField] private Color equippedColor = new Color(0.30f, 0.92f, 1f, 1f);
        [SerializeField] private Color equippedSelectedColor = new Color(0.66f, 0.98f, 1f, 1f);
        [SerializeField] private Color equippedLabelColor = new Color(0.07f, 0.03f, 0.13f, 1f);

        private WeaponDefinition weapon;
        private WeaponCatalog catalog;
        private ColorBlock defaultColors;
        private Color defaultLabelColor;
        private UiStickerOutline labelOutline;

        public Button Button => button;
        /// <summary>The card's button was pressed: bought (true) or equipped (false).</summary>
        public event Action<WeaponDefinition, bool> Acted;

        private void Awake()
        {
            button.onClick.AddListener(Act);
            defaultColors = button.colors;
            defaultLabelColor = buttonLabel.color;
            labelOutline = buttonLabel.GetComponent<UiStickerOutline>();
        }

        public void Bind(WeaponDefinition definition, WeaponCatalog weapons)
        {
            weapon = definition;
            catalog = weapons;
            nameText.text = weapon.displayName;
            descriptionText.text = TurkishText.Upper(weapon.description);
            if (weapon.icon != null)
            {
                icon.sprite = weapon.icon;
            }
            accent.color = weapon.accent;
            int[] stats = { weapon.speed, weapon.power, weapon.reach, weapon.air };
            for (int i = 0; i < statBars.Length && i < stats.Length; i++)
            {
                statBars[i].Show(stats[i], weapon.accent);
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
            ShowEquippedStyle(equipped);
        }

        /// <summary>Cyan button with dark lettering (like the HUD's cyan tags) while equipped, the plum style otherwise.</summary>
        private void ShowEquippedStyle(bool equipped)
        {
            var colors = defaultColors;
            if (equipped)
            {
                colors.normalColor = equippedColor;
                colors.highlightedColor = equippedColor;
                colors.pressedColor = equippedColor;
                colors.selectedColor = equippedSelectedColor;
            }
            button.colors = colors;
            buttonLabel.color = equipped ? equippedLabelColor : defaultLabelColor;
            // Dark letters on cyan need no outline; the plum states keep their comic lettering.
            if (labelOutline != null)
            {
                labelOutline.enabled = !equipped;
            }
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
