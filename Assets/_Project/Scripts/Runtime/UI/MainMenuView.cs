using FeverDream.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FeverDream.UI
{
    /// <summary>
    /// Opening screen: Play (level select), Weapons and Abilities (the Aura shops), Controls, Credits and Quit. One page shows at a time; Cancel
    /// (Esc, gamepad B) and each page's Back button return to the buttons. The control list is the same PF_ControlsPanel
    /// the pause menu shows.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MainMenuView : MonoBehaviour, ICancelHandler
    {
        private enum Page
        {
            Main,
            Levels,
            Weapons,
            Abilities,
            Controls,
            Credits,
        }

        [SerializeField] private GameObject mainPanel;
        [SerializeField] private LevelSelectView levels;
        [SerializeField] private WeaponShopView weapons;
        [SerializeField] private AbilityShopView abilities;
        [SerializeField] private ControlsPanel controls;
        [SerializeField] private CreditsPanel credits;
        [SerializeField] private Button playButton;
        [SerializeField] private Button weaponsButton;
        [SerializeField] private Button abilitiesButton;
        [SerializeField] private Button controlsButton;
        [SerializeField] private Button creditsButton;
        [SerializeField] private Button quitButton;

        private Page page;

        private void Awake()
        {
            playButton.onClick.AddListener(() => Show(Page.Levels));
            weaponsButton.onClick.AddListener(() => Show(Page.Weapons));
            abilitiesButton.onClick.AddListener(() => Show(Page.Abilities));
            controlsButton.onClick.AddListener(() => Show(Page.Controls));
            creditsButton.onClick.AddListener(() => Show(Page.Credits));
            quitButton.onClick.AddListener(SceneFlow.Quit);
            levels.BackButton.onClick.AddListener(() => Show(Page.Main));
            weapons.BackButton.onClick.AddListener(() => Show(Page.Main));
            abilities.BackButton.onClick.AddListener(() => Show(Page.Main));
            controls.BackButton.onClick.AddListener(() => Show(Page.Main));
            credits.BackButton.onClick.AddListener(() => Show(Page.Main));
        }

        private void Start()
        {
            // Arriving from a level: time may have been frozen and the cursor locked there.
            GamePause.SetPaused(false);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            page = Page.Main;
            Show(Page.Main);
        }

        /// <summary>UI Cancel (Esc, gamepad B) goes back to the main buttons.</summary>
        public void OnCancel(BaseEventData eventData)
        {
            if (page != Page.Main)
            {
                Show(Page.Main);
            }
        }

        /// <summary>The main button that opened <paramref name="page"/>, so coming back keeps the player's place.</summary>
        private Button ButtonFor(Page page)
        {
            switch (page)
            {
                case Page.Weapons: return weaponsButton;
                case Page.Abilities: return abilitiesButton;
                case Page.Controls: return controlsButton;
                case Page.Credits: return creditsButton;
                default: return playButton;
            }
        }

        private void Show(Page next)
        {
            Page previous = page;
            page = next;
            mainPanel.SetActive(next == Page.Main);
            levels.Show(next == Page.Levels);
            weapons.Show(next == Page.Weapons);
            abilities.Show(next == Page.Abilities);
            controls.Show(next == Page.Controls);
            credits.Show(next == Page.Credits);

            Button first;
            switch (next)
            {
                case Page.Levels: first = levels.DefaultButton; break;
                case Page.Weapons: first = weapons.DefaultButton; break;
                case Page.Abilities: first = abilities.DefaultButton; break;
                case Page.Controls: first = controls.BackButton; break;
                case Page.Credits: first = credits.BackButton; break;
                default: first = ButtonFor(previous); break;
            }
            if (EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(first.gameObject);
            }
        }
    }
}
