using System;

namespace FeverDream.Progression
{
    /// <summary>Saved best result of one level.</summary>
    [Serializable]
    public sealed class LevelRecord
    {
        public string levelId;
        public bool completed;
        public int bestAura;
        public int stars;
        public float bestTime;
    }
}
