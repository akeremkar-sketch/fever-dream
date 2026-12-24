using FeverDream.Player;
using UnityEngine;

namespace FeverDream.Progression
{
    /// <summary>A movement ability the player can buy with Aura Points; it then works in every level.</summary>
    [CreateAssetMenu(menuName = "Fever Dream/Progression/Ability", fileName = "SO_Ability")]
    public sealed class AbilityDefinition : ScriptableObject
    {
        [Tooltip("What it unlocks. Also the save key.")]
        public PlayerAbility ability = PlayerAbility.DoubleJump;
        public string displayName = "ÇİFT ZIPLAMA";
        [TextArea] public string description = "";
        [Tooltip("Key chip on the card, named as in the control list.")]
        public string key = "SPACE";
        [Tooltip("What to do with the key, in capitals.")]
        [TextArea] public string howTo = "";
        [Min(0)] public int price = 1500;
        public Sprite icon;
        public Color accent = Color.white;
    }
}
