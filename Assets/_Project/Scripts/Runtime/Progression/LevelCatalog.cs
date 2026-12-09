using UnityEngine;

namespace FeverDream.Progression
{
    /// <summary>All levels in play order. A level unlocks when the one before it has been finished once.</summary>
    [CreateAssetMenu(menuName = "Fever Dream/Progression/Level Catalog", fileName = "SO_LevelCatalog")]
    public sealed class LevelCatalog : ScriptableObject
    {
        public LevelDefinition[] levels = new LevelDefinition[0];

        public int IndexOf(LevelDefinition level) => System.Array.IndexOf(levels, level);

        /// <summary>The level after the given one, or null for the last.</summary>
        public LevelDefinition Next(LevelDefinition level)
        {
            int index = IndexOf(level);
            return index >= 0 && index + 1 < levels.Length ? levels[index + 1] : null;
        }

        public bool IsUnlocked(LevelDefinition level)
        {
            int index = IndexOf(level);
            return index == 0 || (index > 0 && GameProgress.Record(levels[index - 1].id).completed);
        }

        public int TotalStars()
        {
            int stars = 0;
            foreach (var level in levels)
            {
                stars += GameProgress.Record(level.id).stars;
            }
            return stars;
        }
    }
}
