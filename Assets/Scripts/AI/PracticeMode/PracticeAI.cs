using Arcane.AI.PatternLearning;
using Arcane.Combat.Prediction;
using Arcane.Core.Events;
using UnityEngine;

namespace Arcane.AI.PracticeMode
{
    /// <summary>
    /// Practice AI opponent.
    ///
    /// Difficulty levels control how much the AI exploits observed patterns:
    ///   Novice  — random action selection.
    ///   Adept   — favours the counter to the player's most-used action.
    ///   Master  — weights all pattern data and occasionally mixes in
    ///             unpredictable actions to avoid being read itself.
    /// </summary>
    public class PracticeAI
    {
        public enum Difficulty { Novice, Adept, Master }

        private readonly string         _aiId;
        private readonly string         _humanId;
        private readonly ActionRegistry _registry;
        private readonly PatternTracker _patternTracker;
        private readonly Difficulty     _difficulty;

        private const float MasterExploitChance = 0.7f;  // 70 % exploit, 30 % random

        public PracticeAI(
            string aiId,
            string humanId,
            ActionRegistry registry,
            PatternTracker patternTracker,
            Difficulty difficulty = Difficulty.Adept)
        {
            _aiId           = aiId;
            _humanId        = humanId;
            _registry       = registry;
            _patternTracker = patternTracker;
            _difficulty     = difficulty;

            // Pre-load all actions (AI has access to all for practice purposes)
            var allActions = _registry.All;
            var ids = new System.Collections.Generic.List<string>();
            foreach (var a in allActions) ids.Add(a.ActionId);
            _availableActions = ids.ToArray();
        }

        /// <summary>Returns the action ID the AI chooses for this exchange.</summary>
        public string ChooseAction()
        {
            if (_availableActions.Length == 0)
            {
                Debug.LogWarning("[PracticeAI] No actions available.");
                return null;
            }

            return _difficulty switch
            {
                Difficulty.Novice  => ChooseRandom(),
                Difficulty.Adept   => ChooseAdept(),
                Difficulty.Master  => ChooseMaster(),
                _                  => ChooseRandom()
            };
        }

        private string ChooseRandom() =>
            _availableActions[Random.Range(0, _availableActions.Length)];

        private string ChooseAdept()
        {
            string topHuman = _patternTracker.GetTopPattern(_humanId);
            if (topHuman == null) return ChooseRandom();

            // Try to find the action that counters the human's top pattern
            foreach (var id in _availableActions)
            {
                if (!_registry.TryGet(id, out var action)) continue;
                if (action.CounterIds == null) continue;
                foreach (var cid in action.CounterIds)
                    if (cid == topHuman) return id;
            }

            return ChooseRandom();
        }

        private string ChooseMaster()
        {
            // Exploit the human's pattern MasterExploitChance of the time;
            // the remainder is random to avoid being read back.
            return Random.value < MasterExploitChance ? ChooseAdept() : ChooseRandom();
        }
    }
}
