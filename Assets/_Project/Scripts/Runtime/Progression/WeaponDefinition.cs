using FeverDream.Combat;
using UnityEngine;

namespace FeverDream.Progression
{
    /// <summary>A Tsunagi form the player can buy with Aura Points and take into a level.</summary>
    [CreateAssetMenu(menuName = "Fever Dream/Progression/Weapon", fileName = "SO_Weapon")]
    public sealed class WeaponDefinition : ScriptableObject
    {
        [Tooltip("Save key. Never change it once shipped.")]
        public string id = "katana";
        public string displayName = "KATANA";
        [TextArea] public string description = "";
        [Min(0)] public int price;
        public TsunagiFormData form;
        [Tooltip("First-person view of the weapon: its model and a TrailRenderer at the tip.")]
        public GameObject viewPrefab;
        public Sprite icon;
        public Color accent = Color.white;

        [Header("Shop stats (1-5, shown as bars)")]
        [Range(1, 5)] public int speed = 3;
        [Range(1, 5)] public int power = 3;
        [Range(1, 5)] public int reach = 3;
        [Range(1, 5)] public int air = 3;
    }
}
