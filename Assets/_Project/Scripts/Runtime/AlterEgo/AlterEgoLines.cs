using UnityEngine;

namespace FeverDream.AlterEgo
{
    [CreateAssetMenu(menuName = "Fever Dream/Alter Ego/Lines", fileName = "SO_AlterEgo")]
    public sealed class AlterEgoLines : ScriptableObject
    {
        public string speakerName = "Güvercin";
        [Tooltip("Seconds after the level starts before the opening line.")]
        [Min(0f)] public float levelStartDelay = 1f;
        [Tooltip("Seconds a subtitle stays on screen.")]
        [Min(0.5f)] public float lineDuration = 3.5f;
        [Tooltip("Reading speed: long lines stay longer than lineDuration, so every subtitle can be read to the end.")]
        [Min(5f)] public float charactersPerSecond = 17f;
        [Tooltip("Minimum seconds between two lines. A line is never cut short by a line that is not important.")]
        [Min(0f)] public float cooldown = 2.5f;
        [Tooltip("Seconds a line waiting for its turn stays worth saying; older ones are dropped.")]
        [Min(0f)] public float queueWindow = 6f;
        [Tooltip("Aura Points a finished combo needs to count as big / huge.")]
        [Min(0)] public int bigComboPoints = 150;
        [Min(0)] public int hugeComboPoints = 400;

        [Header("Trigger tuning")]
        [Tooltip("Health share below which LowHealth speaks (once per drop).")]
        [Range(0.05f, 0.9f)] public float lowHealthFraction = 0.25f;
        [Tooltip("Seconds without moving before Idle speaks.")]
        [Min(1f)] public float idleSeconds = 20f;
        [Tooltip("Respawns from the same checkpoint that count as repeated death (3 = the third return).")]
        [Min(2)] public int repeatedDeathCount = 3;
        [Tooltip("How far an enemy can be and still count as seen (it must also be on screen and in line of sight).")]
        [Min(1f)] public float enemySeenDistance = 25f;
        [Tooltip("Metres past an unfinished arena's box before ArenaSkipped speaks.")]
        [Min(0f)] public float arenaSkipDistance = 10f;

        public AlterEgoLineSet[] lineSets = new AlterEgoLineSet[0];

        public AlterEgoLineSet Find(AlterEgoEvent trigger)
        {
            foreach (var set in lineSets)
            {
                if (set != null && set.trigger == trigger)
                {
                    return set;
                }
            }
            return null;
        }
    }
}
