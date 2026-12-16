using System;
using UnityEngine;

namespace FeverDream.AlterEgo
{
    /// <summary>Lines for one event, split by how worn down the alter ego is (see <see cref="Aura.AuraTier"/>).</summary>
    [Serializable]
    public sealed class AlterEgoLineSet
    {
        public AlterEgoEvent trigger;
        [Range(0f, 1f)] public float chance = 1f;
        [Tooltip("Important line: jumps the queue and may cut off a line that is not important.")]
        public bool interrupt;
        [Tooltip("Speak at most once per level (the \"first ...\" events).")]
        public bool onlyOnce;
        [Tooltip("Seconds before this event may speak again, on top of the shared cooldown. 0 = only the shared cooldown.")]
        [Min(0f)] public float minInterval;
        [TextArea(1, 3)] public string[] calm = new string[0];
        [TextArea(1, 3)] public string[] uneasy = new string[0];
        [TextArea(1, 3)] public string[] panic = new string[0];
    }
}
