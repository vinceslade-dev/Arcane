using Arcane.Characters.Base;
using Arcane.Core.Events;
using UnityEngine;

namespace Arcane.Characters.Classes.Technomancer
{
    /// <summary>
    /// Technomancer — MVP launch character.
    ///
    /// Passive — Overclock:
    ///   When Technomancer's Energy drops below 30, all actions cost 50 % less
    ///   for the next exchange.
    /// </summary>
    public class Technomancer : CharacterBase
    {
        private const float OverclockThreshold = 30f;
        private bool _overclockActive;

        protected override void Awake()
        {
            base.Awake();
            GameEvents.Subscribe<EnergyChangedEvent>(OnEnergyChanged);
        }

        private void OnDestroy()
        {
            GameEvents.Unsubscribe<EnergyChangedEvent>(OnEnergyChanged);
        }

        private void OnEnergyChanged(EnergyChangedEvent evt)
        {
            if (evt.PlayerId != CharacterId) return;

            bool shouldOverclock = evt.NewValue < OverclockThreshold;

            if (shouldOverclock && !_overclockActive)
            {
                _overclockActive = true;
                Debug.Log("[Technomancer] Overclock activated!");
                // Design note: EnergySystem will need to check IsOverclockActive via a
                // registered IPassiveCostModifier interface (or a PassiveModifierEvent)
                // before deducting the cost of an action.  This keeps the coupling
                // event-driven rather than EnergySystem knowing about Technomancer directly.
            }
            else if (!shouldOverclock && _overclockActive)
            {
                _overclockActive = false;
            }
        }

        public bool IsOverclockActive => _overclockActive;
    }
}
