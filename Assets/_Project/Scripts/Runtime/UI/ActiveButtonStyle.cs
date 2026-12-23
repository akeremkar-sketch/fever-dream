using System;
using UnityEngine;
using UnityEngine.UI;

namespace FeverDream.UI
{
    /// <summary>
    /// Look of a shop button whose item is in use: cyan with dark lettering (like the HUD's cyan tags), so it reads apart
    /// from the plum buy and choose buttons.
    /// </summary>
    [Serializable]
    public sealed class ActiveButtonStyle
    {
        [SerializeField] private Color color = new Color(0.30f, 0.92f, 1f, 1f);
        [SerializeField] private Color selectedColor = new Color(0.66f, 0.98f, 1f, 1f);
        [SerializeField] private Color labelColor = new Color(0.07f, 0.03f, 0.13f, 1f);

        private Button button;
        private Text label;
        private UiStickerOutline labelOutline;
        private ColorBlock defaultColors;
        private Color defaultLabelColor;

        /// <summary>Remembers the button's own look; call once before <see cref="Apply"/>.</summary>
        public void Capture(Button target, Text targetLabel)
        {
            button = target;
            label = targetLabel;
            labelOutline = targetLabel.GetComponent<UiStickerOutline>();
            defaultColors = target.colors;
            defaultLabelColor = targetLabel.color;
        }

        public void Apply(bool active)
        {
            var colors = defaultColors;
            if (active)
            {
                colors.normalColor = color;
                colors.highlightedColor = color;
                colors.pressedColor = color;
                colors.selectedColor = selectedColor;
            }
            button.colors = colors;
            label.color = active ? labelColor : defaultLabelColor;
            // Dark letters on cyan need no outline; the plum states keep their comic lettering.
            if (labelOutline != null)
            {
                labelOutline.enabled = !active;
            }
        }
    }
}
