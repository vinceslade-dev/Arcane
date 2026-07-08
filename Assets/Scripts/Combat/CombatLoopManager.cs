using Arcane.Core.Events;
using Arcane.Combat.Prediction;
using Arcane.Combat.Energy;
using Arcane.Combat.ReadMeter;
using Arcane.Combat.Momentum;
using Arcane.Combat.Pressure;
using UnityEngine;

namespace Arcane.Combat
{
    /// <summary>
    /// Orchestrates one match: round flow, player action submission,
    /// and delegation to the Prediction Engine.
    ///
    /// This class coordinates — it does NOT implement combat logic itself.
    /// Each system is self-contained and communicates via GameEvents.
    /// </summary>
    public class CombatLoopManager : MonoBehaviour
    {
        // ── Configuration ──────────────────────────────────────────────────────
        [Header("Match Settings")]
        [SerializeField] private int _roundsToWin = 2;        // best-of-3

        // ── Runtime state ──────────────────────────────────────────────────────
        private string _playerAId;
        private string _playerBId;

        private string _pendingActionA;
        private string _pendingActionB;

        private int _roundsWonA;
        private int _roundsWonB;
        private int _currentRound;

        // ── Systems ────────────────────────────────────────────────────────────
        private PredictionEngine _predictionEngine;
        private EnergySystem     _energySystem;
        private ReadMeterSystem  _readMeterSystem;
        private MomentumSystem   _momentumSystem;
        private PressureSystem   _pressureSystem;

        // ── Public API ─────────────────────────────────────────────────────────

        public void InitialiseMatch(string playerAId, string playerBId)
        {
            _playerAId = playerAId;
            _playerBId = playerBId;

            var registry = new ActionRegistry();

            _predictionEngine = new PredictionEngine(registry);
            _energySystem     = new EnergySystem(playerAId, playerBId);
            _readMeterSystem  = new ReadMeterSystem(playerAId, playerBId);
            _momentumSystem   = new MomentumSystem(playerAId, playerBId);
            _pressureSystem   = new PressureSystem(playerAId, playerBId);

            _roundsWonA    = 0;
            _roundsWonB    = 0;
            _currentRound  = 1;

            StartRound();
        }

        /// <summary>
        /// Called by UI / network layer when a player locks in an action.
        /// Exchange resolves once both players have submitted.
        /// </summary>
        public void SubmitAction(string playerId, string actionId)
        {
            if (playerId == _playerAId)
                _pendingActionA = actionId;
            else if (playerId == _playerBId)
                _pendingActionB = actionId;

            if (_pendingActionA != null && _pendingActionB != null)
                ResolveExchange();
        }

        // ── Private flow ───────────────────────────────────────────────────────

        private void StartRound()
        {
            _energySystem.Reset();
            _readMeterSystem.Reset();
            _momentumSystem.Reset();
            _pressureSystem.Reset();

            GameEvents.Publish(new RoundStartedEvent { RoundNumber = _currentRound });
        }

        private void ResolveExchange()
        {
            _predictionEngine.Resolve(
                _playerAId, _pendingActionA,
                _playerBId, _pendingActionB);

            _pendingActionA = null;
            _pendingActionB = null;
        }

        private void EndRound(string winnerId)
        {
            if (winnerId == _playerAId) _roundsWonA++;
            else if (winnerId == _playerBId) _roundsWonB++;

            GameEvents.Publish(new RoundEndedEvent
            {
                RoundNumber = _currentRound,
                WinnerId    = winnerId
            });

            if (_roundsWonA >= _roundsToWin || _roundsWonB >= _roundsToWin)
            {
                EndMatch(_roundsWonA >= _roundsToWin ? _playerAId : _playerBId);
                return;
            }

            _currentRound++;
            StartRound();
        }

        private void EndMatch(string winnerId)
        {
            GameEvents.Publish(new MatchEndedEvent { WinnerId = winnerId });
        }

        private void OnDestroy()
        {
            _energySystem?.Dispose();
            _readMeterSystem?.Dispose();
            _momentumSystem?.Dispose();
            _pressureSystem?.Dispose();
        }
    }
}
