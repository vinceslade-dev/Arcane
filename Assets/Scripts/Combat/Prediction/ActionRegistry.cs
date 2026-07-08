using System.Collections.Generic;
using Arcane.Combat.Actions;
using UnityEngine;

namespace Arcane.Combat.Prediction
{
    /// <summary>
    /// Loads and caches every ActionData ScriptableObject from Resources/Actions/.
    /// Keeps the PredictionEngine free of Unity-specific loading code.
    /// </summary>
    public class ActionRegistry
    {
        private readonly Dictionary<string, ActionData> _actions = new();

        public ActionRegistry()
        {
            var all = Resources.LoadAll<ActionData>("Actions");
            foreach (var action in all)
            {
                if (!string.IsNullOrEmpty(action.ActionId))
                    _actions[action.ActionId] = action;
            }

            Debug.Log($"[ActionRegistry] Loaded {_actions.Count} actions.");
        }

        public ActionData Get(string actionId)
        {
            if (_actions.TryGetValue(actionId, out var data))
                return data;
            throw new KeyNotFoundException($"ActionData not found for id '{actionId}'.");
        }

        public bool TryGet(string actionId, out ActionData data) =>
            _actions.TryGetValue(actionId, out data);

        public IEnumerable<ActionData> All => _actions.Values;
    }
}
