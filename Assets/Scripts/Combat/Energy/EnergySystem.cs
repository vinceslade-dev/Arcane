using Arcane.Core.Events;
using UnityEngine;

namespace Arcane.Combat.Energy
{
    /// <summary>
    /// Energy is the resource spent to perform actions.
    ///
    /// Regenerates passively each exchange.  Some actions cost more energy for
    /// higher effect; running low forces more predictable play — a deliberate
    /// design constraint.
    /// </summary>
    public class EnergySystem
    {
        public const float MaxEnergy     = 100f;
        public const float StartEnergy   =  60f;
        public const float RegenPerExchange = 15f;

        private float _energyA;
        private float _energyB;

        private readonly string _playerAId;
        private readonly string _playerBId;

        public EnergySystem(string playerAId, string playerBId)
        {
            _playerAId = playerAId;
            _playerBId = playerBId;
            _energyA   = StartEnergy;
            _energyB   = StartEnergy;

            GameEvents.Subscribe<ActionsResolvedEvent>(OnActionsResolved);
        }

        public void Dispose()
        {
            GameEvents.Unsubscribe<ActionsResolvedEvent>(OnActionsResolved);
        }

        /// <summary>Returns true if the player can afford the action.</summary>
        public bool TrySpend(string playerId, float cost)
        {
            ref float energy = ref GetRef(playerId);
            if (energy < cost) return false;
            energy = Mathf.Max(0f, energy - cost);
            GameEvents.Publish(new EnergyChangedEvent { PlayerId = playerId, NewValue = energy });
            return true;
        }

        private void OnActionsResolved(ActionsResolvedEvent _)
        {
            Regenerate(_playerAId, ref _energyA);
            Regenerate(_playerBId, ref _energyB);
        }

        private void Regenerate(string playerId, ref float energy)
        {
            energy = Mathf.Min(MaxEnergy, energy + RegenPerExchange);
            GameEvents.Publish(new EnergyChangedEvent { PlayerId = playerId, NewValue = energy });
        }

        public float GetValue(string playerId) =>
            playerId == _playerAId ? _energyA : _energyB;

        public void Reset()
        {
            _energyA = StartEnergy;
            _energyB = StartEnergy;
        }

        private ref float GetRef(string playerId)
        {
            if (playerId == _playerAId) return ref _energyA;
            return ref _energyB;
        }
    }
}
