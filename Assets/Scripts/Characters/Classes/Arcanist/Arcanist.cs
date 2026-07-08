using Arcane.Characters.Base;
using Arcane.Core.Events;
using UnityEngine;

namespace Arcane.Characters.Classes.Arcanist
{
    /// <summary>
    /// Arcanist — MVP launch character.
    ///
    /// Passive — Arcane Insight:
    ///   Every time the Arcanist correctly counters an opponent action,
    ///   the Read Meter gains an extra +10 (on top of the base system gain).
    /// </summary>
    public class Arcanist : CharacterBase
    {
        private const float InsightBonus = 10f;

        protected override void Awake()
        {
            base.Awake();
            GameEvents.Subscribe<ActionsResolvedEvent>(OnActionsResolved);
        }

        private void OnDestroy()
        {
            GameEvents.Unsubscribe<ActionsResolvedEvent>(OnActionsResolved);
        }

        private void OnActionsResolved(ActionsResolvedEvent evt)
        {
            if (evt.WinnerId != CharacterId) return;

            // Passive: bonus Read on a successful counter
            GameEvents.Publish(new ReadMeterChangedEvent
            {
                PlayerId = CharacterId,
                NewValue = InsightBonus   // ReadMeterSystem will add this on top
            });
        }

        protected override void OnDamageReceived(float amount)
        {
            // Arcanist visual / audio feedback hook — animation plays here
            Debug.Log($"[Arcanist] Took {amount} damage. HP: {CurrentHealth}");
        }
    }
}
