using Arcane.Core.Events;
using UnityEngine;

namespace Arcane.Combat.Pressure
{
    /// <summary>
    /// Pressure represents psychological stress on a player.
    ///
    /// Accumulates when a player is losing exchanges consecutively.
    /// At maximum, it debuffs the pressured player's available options,
    /// creating genuine consequences for playing poorly.
    /// </summary>
    public class PressureSystem
    {
        public const float MaxPressure    = 100f;
        private const float DecayPerWin   =  20f;
        private const float CriticalRatio =   0.75f;  // pressure >= 75 % = critical

        private float _pressureA;
        private float _pressureB;

        private readonly string _playerAId;
        private readonly string _playerBId;

        public PressureSystem(string playerAId, string playerBId)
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
            string winnerId = evt.Outcome == ResolutionOutcome.AttackerWins ? evt.AttackerId
                            : evt.Outcome == ResolutionOutcome.DefenderWins ? evt.DefenderId
                            : null;

            if (winnerId == _playerAId)
            {
                // A wins: A relieves pressure, B gains pressure
                Apply(_playerBId, ref _pressureB,  evt.DamageDealt * 0.3f);
                Relieve(_playerAId, ref _pressureA, DecayPerWin);
            }
            else if (winnerId == _playerBId)
            {
                Apply(_playerAId, ref _pressureA,  evt.DamageDealt * 0.3f);
                Relieve(_playerBId, ref _pressureB, DecayPerWin);
            }
        }

        private void Apply(string playerId, ref float pressure, float amount)
        {
            pressure = Mathf.Clamp(pressure + amount, 0f, MaxPressure);
            GameEvents.Publish(new PressureChangedEvent { PlayerId = playerId, NewValue = pressure });
        }

        private void Relieve(string playerId, ref float pressure, float amount)
        {
            pressure = Mathf.Max(0f, pressure - amount);
            GameEvents.Publish(new PressureChangedEvent { PlayerId = playerId, NewValue = pressure });
        }

        /// <summary>
        /// Returns whether a player is under critical pressure (≥ 75 %).
        /// Used by the AI and potentially to modify available actions.
        /// </summary>
        public bool IsCritical(string playerId) =>
            GetValue(playerId) >= MaxPressure * CriticalRatio;

        public float GetValue(string playerId) =>
            playerId == _playerAId ? _pressureA : _pressureB;

        public void Reset()
        {
            _pressureA = 0f;
            _pressureB = 0f;
        }
    }
}
