using FeverDream.Core;
using FeverDream.Player;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FeverDream.UI
{
    /// <summary>
    /// In-game pause menu (Esc / Start). The control list is a page of this menu: the Controls button shows it and F1
    /// opens the menu straight on it. The game stays paused while the menu is open. Once the level goal is reached the
    /// menu no longer opens: <see cref="LevelResultsView"/> takes over.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PauseMenuView : MonoBehaviour, ICancelHandler
    {
        [SerializeField] private GameObject panel;
        [Tooltip("On the panel. Switches the whole menu's input off for a moment when it opens by itself.")]
        [SerializeField] private CanvasGroup panelGroup;
        [Tooltip("The card with the title and the buttons. Hidden while the control list is shown.")]
        [SerializeField] private GameObject mainPage;
        [SerializeField] private ControlsPanel controls;
        [SerializeField] private Text titleText;
        [SerializeField] private Text subtitleText;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button controlsButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button mainMenuButton;
        [SerializeField] private Button quitButton;

        [Tooltip("Scene loaded by the Main Menu button. It must be in the build profile's scene list.")]
        [SerializeField] private string mainMenuScene = "MENU_Main";
        [SerializeField] private string pausedTitle = "DURAKLATILDI";
        [SerializeField] private string pausedSubtitle = "RÜYA BEKLİYOR. MESANEN BEKLEMİYOR.";

        private bool levelComplete;
        /// <summary>The menu was opened with F1, so leaving the control list goes straight back to the game.</summary>
        private bool openedOnControls;
        /// <summary>Esc is both the game's Pause and the UI's Cancel; only the first of the two acts in a frame.</summary>
        private int lastBackFrame = -1;

        public bool IsOpen => panel.activeSelf;

        private void Awake()
        {
            resumeButton.onClick.AddListener(Resume);
            controlsButton.onClick.AddListener(() => ShowControls(true));
            controls.BackButton.onClick.AddListener(CloseControls);
            restartButton.onClick.AddListener(SceneFlow.ReloadActive);
            mainMenuButton.onClick.AddListener(() => SceneFlow.Load(mainMenuScene));
            quitButton.onClick.AddListener(SceneFlow.Quit);
            panel.SetActive(false);
        }

        private void OnEnable()
        {
            LevelGoal.Reached += HandleLevelGoal;
        }

        private void OnDisable()
        {
            LevelGoal.Reached -= HandleLevelGoal;
            // Never leave the next scene (or a disabled menu) with the game frozen.
            if (IsOpen)
            {
                Close();
            }
        }

        private void Update()
        {
            var player = PlayerContext.Current;
            if (player == null)
            {
                return;
            }
            if (player.Input.PausePressed)
            {
                HandleBack(true);
            }
            else if (player.Input.ToggleHelpPressed)
            {
                ToggleControls();
            }
        }

        /// <summary>UI Cancel (Esc, gamepad B), passed up by the selected <see cref="UiMenuButton"/>.</summary>
        public void OnCancel(BaseEventData eventData)
        {
            if (IsOpen)
            {
                HandleBack(false);
            }
        }

        public void Resume() => Close();

        private void HandleBack(bool mayOpen)
        {
            if (lastBackFrame == Time.frameCount)
            {
                return;
            }
            lastBackFrame = Time.frameCount;

            if (!IsOpen)
            {
                if (mayOpen && !levelComplete)
                {
                    Open();
                }
            }
            else if (controls.IsShown)
            {
                CloseControls();
            }
            else
            {
                Resume();
            }
        }

        private void ToggleControls()
        {
            if (!IsOpen)
            {
                if (levelComplete)
                {
                    return;
                }
                Open();
                openedOnControls = true;
                ShowControls(true);
            }
            else if (controls.IsShown)
            {
                CloseControls();
            }
            else
            {
                ShowControls(true);
            }
        }

        private void Open()
        {
            titleText.text = pausedTitle;
            subtitleText.text = pausedSubtitle;
            panel.SetActive(true);
            SetInputEnabled(true);
            openedOnControls = false;
            GamePause.SetPaused(true);
            ShowControls(false);
        }

        private void ShowControls(bool show)
        {
            bool wasShown = controls.IsShown;
            mainPage.SetActive(!show);
            controls.Show(show);
            Select(show ? controls.BackButton : wasShown ? controlsButton : DefaultButton);
        }

        private void CloseControls()
        {
            if (openedOnControls)
            {
                Close();
            }
            else
            {
                openedOnControls = false;
                ShowControls(false);
            }
        }

        private void Close()
        {
            panel.SetActive(false);
            // Back to the first page, so the next Open starts from a known state.
            controls.Show(false);
            mainPage.SetActive(true);
            SetInputEnabled(true);
            openedOnControls = false;
            Select(null);
            GamePause.SetPaused(false);
        }

        private Button DefaultButton => resumeButton;

        /// <summary>A selected button lets a gamepad or the arrow keys drive the menu.</summary>
        private static void Select(Button button)
        {
            if (EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(button != null ? button.gameObject : null);
            }
        }

        private void SetInputEnabled(bool on)
        {
            panelGroup.interactable = on;
            panelGroup.blocksRaycasts = on;
        }

        /// <summary>The level is over: the results screen owns the pause from here, and an open pause menu closes.</summary>
        private void HandleLevelGoal(LevelGoal goal)
        {
            // Without a level session (a test scene) nothing else opens at the goal: the pause menu stays available.
            var session = FeverDream.Progression.LevelSession.Current;
            if (session == null || session.Level == null)
            {
                return;
            }
            levelComplete = true;
            if (IsOpen)
            {
                Close();
            }
        }
    }
}
