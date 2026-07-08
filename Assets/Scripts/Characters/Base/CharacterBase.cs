using UnityEngine;

namespace Arcane.Characters.Base
{
    /// <summary>
    /// Base for every playable character.
    ///
    /// Only abilities and passives differ between characters.
    /// All shared stats, health, and energy hookups live here.
    /// </summary>
    public abstract class CharacterBase : MonoBehaviour
    {
        [Header("Character Data")]
        [SerializeField] protected CharacterData _data;

        // Runtime stats (initialised from data)
        public float CurrentHealth  { get; private set; }
        public string CharacterId   => _data != null ? _data.CharacterId : string.Empty;
        public string DisplayName   => _data != null ? _data.DisplayName : string.Empty;

        protected virtual void Awake()
        {
            if (_data == null)
            {
                Debug.LogError($"[CharacterBase] {name} has no CharacterData assigned.");
                return;
            }
            CurrentHealth = _data.BaseHealth;
        }

        /// <summary>Apply damage, clamped to 0.  Returns true if character is defeated.</summary>
        public virtual bool TakeDamage(float amount)
        {
            CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
            OnDamageReceived(amount);
            return CurrentHealth <= 0f;
        }

        public virtual void Heal(float amount)
        {
            CurrentHealth = Mathf.Min(_data.BaseHealth, CurrentHealth + amount);
        }

        /// <summary>Override to add passive damage reactions per character.</summary>
        protected virtual void OnDamageReceived(float amount) { }

        /// <summary>Called when this character wins a round.</summary>
        public virtual void OnRoundWon() { }

        /// <summary>Called when this character loses a round.</summary>
        public virtual void OnRoundLost() { }

        /// <summary>
        /// Returns actions available to this character right now.
        /// Characters can override to restrict or expand their action pool
        /// (e.g., based on cooldowns, energy, or passive conditions).
        /// </summary>
        public virtual string[] GetAvailableActionIds() =>
            _data != null ? _data.ActionIds : System.Array.Empty<string>();
    }
}
