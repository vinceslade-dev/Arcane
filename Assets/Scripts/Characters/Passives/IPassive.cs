namespace Arcane.Characters.Passives
{
    /// <summary>
    /// All character passives implement this interface.
    /// Passives hook into GameEvents rather than being called directly,
    /// so they cannot create hidden dependencies.
    /// </summary>
    public interface IPassive
    {
        string PassiveId  { get; }
        string DisplayName { get; }

        /// <summary>Subscribe to relevant GameEvents.</summary>
        void Activate(string characterId);

        /// <summary>Unsubscribe from all GameEvents.</summary>
        void Deactivate();
    }
}
