using Arcane.Core.Events;
using UnityEngine;

namespace Arcane.Combat.Momentum
{
    /// <summary>
    /// Momentum represents which player controls the pace of the exchange.
    ///
    /// Range: -100 (full opponent momentum) to +100 (full player momentum).
    /// High momentum unlocks enhanced versions of certain actions.
    /// </summary>
    public class MomentumSystem
    {
        private const float Max =  100f;
        private const float Min = -100f;
        private const float DecayPerExchange = 5f;   // passive drift toward 0

        private float _valueA;   // positive = A has momentum
        private float _valueB;   // positive = B has momentum (tracked separately for clarity)

        private readonly string _playerAId;
        private readonly string _playerBId;

        public MomentumSystem(string playerAId, string playerBId)
        {
            _playerAId = playerAId;
            _playerBId = playerBId;

            GameEvents.Subscribe<ActionsResolvedEvent>(OnActionsResolved);
        }

        public void Dispose()
        {
            GameEvents.Unsubscribe<ActionsResolvedEvent>(OnActionsResolved);
        }

        private void OnActionsResolved(ActionsResolvedEvent evt)
        {
            // Passive decay toward neutral each exchange
            Decay(ref _valueA, _playerAId);
            Decay(ref _valueB, _playerBId);

            string winnerId = evt.Outcome == ResolutionOutcome.AttackerWins ? evt.AttackerId
                            : evt.Outcome == ResolutionOutcome.DefenderWins ? evt.DefenderId
                            : null;

            if (winnerId == _playerAId)
                Shift(_playerAId, ref _valueA, +20f);
            else if (winnerId == _playerBId)
                Shift(_playerBId, ref _valueB, +20f);
        }

        private void Decay(ref float value, string playerId)
        {
            if (value > 0f) value = Mathf.Max(0f, value - DecayPerExchange);
            else            value = Mathf.Min(0f, value + DecayPerExchange);

            GameEvents.Publish(new MomentumChangedEvent { PlayerId = playerId, NewValue = value });
        }

        private void Shift(string playerId, ref float value, float delta)
        {
            value = Mathf.Clamp(value + delta, Min, Max);
            GameEvents.Publish(new MomentumChangedEvent { PlayerId = playerId, NewValue = value });
        }

        public float GetValue(string playerId)
        {
            if (playerId == _playerAId) return _valueA;
            if (playerId == _playerBId) return _valueB;
            return 0f;
        }

        public bool HasMomentum(string playerId, float threshold = 50f) =>
            GetValue(playerId) >= threshold;

        public void Reset()
        {
            _valueA = 0f;
            _valueB = 0f;
        }
    }
}
