using UnityEngine;
using UnityEngine.UI;

namespace FeverDream.UI
{
    /// <summary>The team card (PF_CreditsPanel) on the main menu: who made the game, grouped by role.</summary>
    [DisallowMultipleComponent]
    public sealed class CreditsPanel : MonoBehaviour
    {
        [SerializeField] private Button backButton;

        public Button BackButton => backButton;

        public void Show(bool visible) => gameObject.SetActive(visible);
    }
}
