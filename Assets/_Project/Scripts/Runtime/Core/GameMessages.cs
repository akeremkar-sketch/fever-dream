using System;
using UnityEngine;

namespace FeverDream.Core
{
    /// <summary>Short call-outs for the middle of the screen ("YOL AÇIK!"). Any system posts, the HUD shows them.</summary>
    public static class GameMessages
    {
        /// <summary>Text and how many seconds it stays.</summary>
        public static event Action<string, float> Posted;

        public static void Post(string text, float seconds = 1.8f) => Posted?.Invoke(text, seconds);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Posted = null;
        }
    }
}
