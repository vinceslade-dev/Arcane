using System.Collections.Generic;
using Arcane.Core.Events;
using UnityEngine;

namespace Arcane.AI.PatternLearning
{
    /// <summary>
    /// Tracks how often each player selects each action and detects tendencies.
    ///
    /// Used by:
    ///   • Practice AI — to simulate a learning opponent.
    ///   • Read Meter — to fill the InsightGainedEvent pattern field.
    ///   • Spectator UI — to display player tendency breakdowns.
    /// </summary>
    public class PatternTracker
    {
        private readonly Dictionary<string, Dictionary<string, int>> _counts = new();

        public PatternTracker()
        {
            GameEvents.Subscribe<ActionSelectedEvent>(OnActionSelected);
        }

        public void Dispose()
        {
            GameEvents.Unsubscribe<ActionSelectedEvent>(OnActionSelected);
        }

        private void OnActionSelected(ActionSelectedEvent evt)
        {
            if (!_counts.TryGetValue(evt.PlayerId, out var playerCounts))
            {
                playerCounts = new Dictionary<string, int>();
                _counts[evt.PlayerId] = playerCounts;
            }

            playerCounts.TryGetValue(evt.ActionId, out int count);
            playerCounts[evt.ActionId] = count + 1;
        }

        /// <summary>Returns the action this player has used most.</summary>
        public string GetTopPattern(string playerId)
        {
            if (!_counts.TryGetValue(playerId, out var playerCounts) || playerCounts.Count == 0)
                return null;

            string top  = null;
            int    best = 0;
            foreach (var kvp in playerCounts)
            {
                if (kvp.Value > best) { best = kvp.Value; top = kvp.Key; }
            }
            return top;
        }

        /// <summary>Returns the normalised frequency (0–1) of a specific action.</summary>
        public float GetActionFrequency(string playerId, string actionId)
        {
            if (!_counts.TryGetValue(playerId, out var playerCounts)) return 0f;

            int total = 0;
            foreach (var v in playerCounts.Values) total += v;
            if (total == 0) return 0f;

            playerCounts.TryGetValue(actionId, out int count);
            return (float)count / total;
        }

        public void Reset(string playerId)
        {
            _counts.Remove(playerId);
        }
    }
}
