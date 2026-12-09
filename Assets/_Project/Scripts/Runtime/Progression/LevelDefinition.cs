using UnityEngine;

namespace FeverDream.Progression
{
    /// <summary>One chapter of the game: its scene, its names in the menus and the Aura needed for each star.</summary>
    [CreateAssetMenu(menuName = "Fever Dream/Progression/Level", fileName = "SO_Level")]
    public sealed class LevelDefinition : ScriptableObject
    {
        [Tooltip("Save key. Never change it once the level has shipped, or players lose their record.")]
        public string id = "level";
        [Tooltip("Scene loaded for this level. It must be in the build profile's scene list.")]
        public string sceneName = "L_01_DreamHome";
        [Min(1)] public int chapter = 1;
        public string displayName = "RÜYA EVİ";
        [TextArea] public string tagline = "";
        [Tooltip("Colour of the level card and its accents in the menus.")]
        public Color accent = new Color(0.55f, 0.35f, 1f);
        public Sprite preview;
        [Tooltip("Shown in the middle of the screen when the goal is reached.")]
        public string goalMessage = "TUVALET BULUNDU!";

        [Header("Stars (level Aura)")]
        [Tooltip("Aura needed for one, two and three stars, ascending.")]
        public int[] starThresholds = { 300, 900, 1800 };

        public int StarsFor(int aura)
        {
            int stars = 0;
            for (int i = 0; i < starThresholds.Length; i++)
            {
                if (aura >= starThresholds[i])
                {
                    stars = i + 1;
                }
            }
            return stars;
        }

        /// <summary>Aura of the given star, 1-based. 0 when there is no such star.</summary>
        public int ThresholdFor(int star) => star >= 1 && star <= starThresholds.Length ? starThresholds[star - 1] : 0;

        public int MaxStars => starThresholds.Length;

        private void OnValidate()
        {
            for (int i = 1; i < starThresholds.Length; i++)
            {
                if (starThresholds[i] < starThresholds[i - 1])
                {
                    Debug.LogWarning($"{name}: star thresholds must rise.", this);
                    break;
                }
            }
        }
    }
}
