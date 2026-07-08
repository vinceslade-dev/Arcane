using Arcane.Core.Events;
using UnityEngine;

namespace Arcane.Combat.ReadMeter
{
    /// <summary>
    /// Tracks how well a player "reads" the opponent.
    ///
    /// Read Meter fills when a player correctly predicts/counters an opponent action.
    /// At maximum it can trigger an Insight event revealing the opponent's tendencies.
    /// </summary>
    public class ReadMeterSystem
    {
        private const float Max = 100f;
        private const float Min =   0f;

        private float _valueA;
        private float _valueB;

        private readonly string _playerAId;
        private readonly string _playerBId;

        public ReadMeterSystem(string playerAId, string playerBId)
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
            // Winning player gains read; losing player loses a smaller amount.
            if (evt.WinnerId == _playerAId)
                AddRead(_playerAId, ref _valueA, gain: 15f);
            else if (evt.WinnerId == _playerBId)
                AddRead(_playerBId, ref _valueB, gain: 15f);

            if (evt.Outcome == ResolutionOutcome.Clash)
            {
                // Both players gain a small amount for being in sync.
                AddRead(_playerAId, ref _valueA, gain: 5f);
                AddRead(_playerBId, ref _valueB, gain: 5f);
            }
        }

        private void AddRead(string playerId, ref float value, float gain)
        {
            value = Mathf.Clamp(value + gain, Min, Max);
            GameEvents.Publish(new ReadMeterChangedEvent { PlayerId = playerId, NewValue = value });

            if (Mathf.Approximately(value, Max))
            {
                GameEvents.Publish(new InsightGainedEvent
                {
                    PlayerId          = playerId,
                    OpponentPatternId = "pattern_unknown"   // filled by PatternLearning system
                });
                value = 0f;  // reset after triggering insight
            }
        }

        public float GetValue(string playerId)
        {
            if (playerId == _playerAId) return _valueA;
            if (playerId == _playerBId) return _valueB;
            return 0f;
        }

        public void Reset()
        {
            _valueA = 0f;
            _valueB = 0f;
        }
    }
}
