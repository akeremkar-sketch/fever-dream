using UnityEngine;

namespace FeverDream.Progression
{
    /// <summary>All weapons in shop order. The first one is owned from the start and is the fallback.</summary>
    [CreateAssetMenu(menuName = "Fever Dream/Progression/Weapon Catalog", fileName = "SO_WeaponCatalog")]
    public sealed class WeaponCatalog : ScriptableObject
    {
        public WeaponDefinition[] weapons = new WeaponDefinition[0];

        public WeaponDefinition Default => weapons.Length > 0 ? weapons[0] : null;

        public WeaponDefinition Find(string id)
        {
            foreach (var weapon in weapons)
            {
                if (weapon != null && weapon.id == id)
                {
                    return weapon;
                }
            }
            return null;
        }

        public bool IsOwned(WeaponDefinition weapon) => weapon == Default || GameProgress.OwnsWeapon(weapon.id);

        /// <summary>The equipped weapon if it is still owned and in this catalog, otherwise the default.</summary>
        public WeaponDefinition Equipped
        {
            get
            {
                var weapon = Find(GameProgress.EquippedWeaponId);
                return weapon != null && IsOwned(weapon) ? weapon : Default;
            }
        }
    }
}
