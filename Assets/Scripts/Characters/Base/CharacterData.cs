using UnityEngine;

namespace Arcane.Characters.Base
{
    /// <summary>
    /// Immutable character definition stored as a ScriptableObject.
    /// Stat changes are made here; code is untouched.
    /// </summary>
    [CreateAssetMenu(menuName = "Arcane/Characters/CharacterData", fileName = "NewCharacter")]
    public class CharacterData : ScriptableObject
    {
        [Header("Identity")]
        public string CharacterId;
        public string DisplayName;
        [TextArea] public string Lore;
        public Sprite Portrait;

        [Header("Stats")]
        [Range(50, 200)] public float BaseHealth = 100f;

        [Header("Actions")]
        [Tooltip("ActionData IDs available to this character.")]
        public string[] ActionIds;

        [Header("Passive")]
        [Tooltip("ScriptableObject implementing IPassive for this character.")]
        public ScriptableObject PassiveAbility;
    }
}
