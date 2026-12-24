using UnityEngine;

namespace FeverDream.Progression
{
    /// <summary>All movement abilities in shop order.</summary>
    [CreateAssetMenu(menuName = "Fever Dream/Progression/Ability Catalog", fileName = "SO_AbilityCatalog")]
    public sealed class AbilityCatalog : ScriptableObject
    {
        public AbilityDefinition[] abilities = new AbilityDefinition[0];
    }
}
