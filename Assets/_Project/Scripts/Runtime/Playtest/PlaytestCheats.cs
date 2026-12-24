using FeverDream.Core;
using FeverDream.Progression;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FeverDream.Playtest
{
    /// <summary>
    /// Shortcut for playtests, in the menu and in every level: F1 puts Aura into the bank, so testers can buy weapons and
    /// abilities without saving up. Creates itself at start; delete this file for a release build.
    /// </summary>
    public sealed class PlaytestCheats : MonoBehaviour
    {
        private const int AuraPerPress = 1000;

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null || !keyboard.f1Key.wasPressedThisFrame)
            {
                return;
            }
            GameProgress.AddAura(AuraPerPress);
            GameMessages.Post($"+{AuraPerPress} AURA\nCÜZDAN: {GameProgress.AuraBank}", 1.5f);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Create()
        {
            DontDestroyOnLoad(new GameObject(nameof(PlaytestCheats), typeof(PlaytestCheats)));
        }
    }
}
