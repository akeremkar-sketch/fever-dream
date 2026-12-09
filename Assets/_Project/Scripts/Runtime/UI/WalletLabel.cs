using FeverDream.Progression;
using UnityEngine;
using UnityEngine.UI;

namespace FeverDream.UI
{
    /// <summary>Shows the Aura Points in the bank and keeps them current.</summary>
    [DisallowMultipleComponent]
    public sealed class WalletLabel : MonoBehaviour
    {
        [SerializeField] private Text label;
        [Tooltip("{0} is the Aura Points in the bank.")]
        [SerializeField] private string format = "{0}";
        [SerializeField, Min(0.05f)] private float rollDuration = 0.5f;

        private int shown;
        private int from;
        private float rollStart = -1f;

        private void OnEnable()
        {
            GameProgress.Changed += Refresh;
            shown = GameProgress.AuraBank;
            rollStart = -1f;
            label.text = string.Format(format, shown);
        }

        private void OnDisable()
        {
            GameProgress.Changed -= Refresh;
        }

        private void Refresh()
        {
            from = shown;
            rollStart = Time.unscaledTime;
        }

        private void Update()
        {
            if (rollStart < 0f)
            {
                return;
            }
            float t = Mathf.Clamp01((Time.unscaledTime - rollStart) / rollDuration);
            shown = Mathf.RoundToInt(Mathf.Lerp(from, GameProgress.AuraBank, 1f - (1f - t) * (1f - t)));
            label.text = string.Format(format, shown);
            if (t >= 1f)
            {
                rollStart = -1f;
            }
        }
    }
}
