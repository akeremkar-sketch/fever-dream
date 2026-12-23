using System;
using System.Collections.Generic;
using FeverDream.Player;

namespace FeverDream.Progression
{
    /// <summary>Everything that persists between sessions. Stored as JSON by <see cref="SaveStore"/>.</summary>
    [Serializable]
    public sealed class SaveData
    {
        public const int CurrentVersion = 1;

        public int version = CurrentVersion;
        /// <summary>Aura Points the player can spend in the shop.</summary>
        public int auraBank;
        /// <summary>All Aura ever earned, for the menu's lifetime counter.</summary>
        public int auraLifetime;
        public List<LevelRecord> levels = new List<LevelRecord>();
        public List<string> ownedWeapons = new List<string>();
        public string equippedWeapon = "";
        public List<PlayerAbility> ownedAbilities = new List<PlayerAbility>();
        /// <summary>Owned, but switched off in the menu.</summary>
        public List<PlayerAbility> disabledAbilities = new List<PlayerAbility>();
    }
}
