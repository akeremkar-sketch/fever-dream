using System;
using FeverDream.Player;
using UnityEngine;

namespace FeverDream.Progression
{
    /// <summary>
    /// The player's progress between sessions: Aura Points in the bank, best result per level, owned and equipped
    /// weapons, movement abilities. Loaded on first use and saved after every change.
    /// </summary>
    public static class GameProgress
    {
        private static SaveData data;

        /// <summary>Raised after any change (bank, records, weapons, abilities).</summary>
        public static event Action Changed;

        private static SaveData Data => data ?? (data = SaveStore.Load());

        public static int AuraBank => Data.auraBank;
        public static int AuraLifetime => Data.auraLifetime;
        public static string EquippedWeaponId => Data.equippedWeapon;

        /// <summary>The saved record of a level; a blank one (not saved) when it was never finished.</summary>
        public static LevelRecord Record(string levelId)
        {
            foreach (var record in Data.levels)
            {
                if (record.levelId == levelId)
                {
                    return record;
                }
            }
            return new LevelRecord { levelId = levelId };
        }

        public static bool OwnsWeapon(string weaponId) => Data.ownedWeapons.Contains(weaponId);

        /// <summary>
        /// Banks the level's Aura and keeps the best result. Every finish pays its full Aura into the bank, so replaying a
        /// level for stars is also how the player saves up for weapons.
        /// </summary>
        public static LevelResult RecordLevel(LevelDefinition level, int aura, float time, int kills, int bestCombo, int downs)
        {
            aura = Mathf.Max(0, aura);
            var record = Record(level.id);
            if (!Data.levels.Contains(record))
            {
                Data.levels.Add(record);
            }

            int previousStars = record.stars;
            int previousBest = record.bestAura;
            bool firstClear = !record.completed;
            int stars = level.StarsFor(aura);

            record.completed = true;
            record.bestAura = Mathf.Max(record.bestAura, aura);
            record.stars = Mathf.Max(record.stars, stars);
            record.bestTime = record.bestTime <= 0f ? time : Mathf.Min(record.bestTime, time);
            Data.auraBank += aura;
            Data.auraLifetime += aura;
            Save();

            return new LevelResult(level, aura, stars, previousStars, previousBest, firstClear, Data.auraBank, time, kills,
                bestCombo, downs);
        }

        /// <summary>Puts Aura straight into the bank, outside a level (playtest shortcut). Records and stars do not change.</summary>
        public static void AddAura(int amount)
        {
            Data.auraBank += Mathf.Max(0, amount);
            Save();
        }

        public static bool CanBuy(WeaponDefinition weapon) => !OwnsWeapon(weapon.id) && Data.auraBank >= weapon.price;

        public static bool Buy(WeaponDefinition weapon)
        {
            if (!CanBuy(weapon))
            {
                return false;
            }
            Data.auraBank -= weapon.price;
            Data.ownedWeapons.Add(weapon.id);
            Data.equippedWeapon = weapon.id;
            Save();
            return true;
        }

        public static void Equip(WeaponDefinition weapon)
        {
            Data.equippedWeapon = weapon.id;
            Save();
        }

        public static bool OwnsAbility(PlayerAbility ability) => Data.ownedAbilities.Contains(ability);

        /// <summary>Owned and not switched off.</summary>
        public static bool IsAbilityActive(PlayerAbility ability) => OwnsAbility(ability) && !Data.disabledAbilities.Contains(ability);

        public static bool Buy(AbilityDefinition definition)
        {
            if (OwnsAbility(definition.ability) || Data.auraBank < definition.price)
            {
                return false;
            }
            Data.auraBank -= definition.price;
            Data.ownedAbilities.Add(definition.ability);
            Save();
            return true;
        }

        public static void SetAbilityActive(PlayerAbility ability, bool active)
        {
            if (!OwnsAbility(ability) || active == IsAbilityActive(ability))
            {
                return;
            }
            if (active)
            {
                Data.disabledAbilities.Remove(ability);
            }
            else
            {
                Data.disabledAbilities.Add(ability);
            }
            Save();
        }

        /// <summary>Starts over: no Aura, no records, no abilities, only the starting weapon.</summary>
        public static void ResetAll()
        {
            data = new SaveData();
            Save();
        }

        private static void Save()
        {
            SaveStore.Write(Data);
            Changed?.Invoke();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            data = null;
            Changed = null;
        }
    }
}
