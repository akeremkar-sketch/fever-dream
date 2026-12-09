using System;
using UnityEngine;

namespace FeverDream.Core
{
    /// <summary>
    /// Tutorial hints: a key and what it does ("SPACE" · "ZIPLA"). Any system posts, the HUD's hint card shows them, one at
    /// a time; a new hint replaces the one on screen.
    /// </summary>
    public static class GameHints
    {
        /// <summary>Key label, hint text and how many seconds it stays.</summary>
        public static event Action<string, string, float> Shown;

        public static void Show(string key, string text, float seconds = 5f) => Shown?.Invoke(key, text, seconds);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Shown = null;
        }
    }
}
