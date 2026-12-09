using FeverDream.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FeverDream.UI
{
    /// <summary>
    /// Opening screen: Play (level select), Weapons (the Aura shop), Controls and Quit. One page shows at a time; Cancel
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
            Controls,
        }

        [SerializeField] private GameObject mainPanel;
        [SerializeField] private LevelSelectView levels;
        [SerializeField] private WeaponShopView weapons;
        [SerializeField] private ControlsPanel controls;
        [SerializeField] private Button playButton;
        [SerializeField] private Button weaponsButton;
        [SerializeField] private Button controlsButton;
        [SerializeField] private Button quitButton;

        private Page page;

        private void Awake()
        {
            playButton.onClick.AddListener(() => Show(Page.Levels));
            weaponsButton.onClick.AddListener(() => Show(Page.Weapons));
            controlsButton.onClick.AddListener(() => Show(Page.Controls));
            quitButton.onClick.AddListener(SceneFlow.Quit);
            levels.BackButton.onClick.AddListener(() => Show(Page.Main));
            weapons.BackButton.onClick.AddListener(() => Show(Page.Main));
            controls.BackButton.onClick.AddListener(() => Show(Page.Main));
        }

        private void Start()
        {
            // Arriving from a level: time may have been frozen and the cursor locked there.
            GamePause.SetPaused(false);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            page = Page.Controls;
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

        private void Show(Page next)
        {
            Page previous = page;
            page = next;
            mainPanel.SetActive(next == Page.Main);
            levels.Show(next == Page.Levels);
            weapons.Show(next == Page.Weapons);
            controls.Show(next == Page.Controls);

            Button first;
            switch (next)
            {
                case Page.Levels: first = levels.DefaultButton; break;
                case Page.Weapons: first = weapons.DefaultButton; break;
                case Page.Controls: first = controls.BackButton; break;
                default: first = previous == Page.Weapons ? weaponsButton : previous == Page.Controls ? controlsButton : playButton; break;
            }
            if (EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(first.gameObject);
            }
        }
    }
}
