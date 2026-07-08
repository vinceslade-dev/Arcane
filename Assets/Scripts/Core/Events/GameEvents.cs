using System;
using System.Collections.Generic;

namespace Arcane.Core.Events
{
    /// <summary>
    /// Lightweight static event bus.
    /// Systems communicate through events rather than direct references,
    /// keeping each system independently testable.
    /// </summary>
    public static class GameEvents
    {
        private static readonly Dictionary<Type, Delegate> _listeners = new();

        public static void Subscribe<T>(Action<T> listener) where T : struct
        {
            var key = typeof(T);
            if (_listeners.TryGetValue(key, out var existing))
                _listeners[key] = Delegate.Combine(existing, listener);
            else
                _listeners[key] = listener;
        }

        public static void Unsubscribe<T>(Action<T> listener) where T : struct
        {
            var key = typeof(T);
            if (_listeners.TryGetValue(key, out var existing))
            {
                var updated = Delegate.Remove(existing, listener);
                if (updated == null)
                    _listeners.Remove(key);
                else
                    _listeners[key] = updated;
            }
        }

        public static void Publish<T>(T evt) where T : struct
        {
            if (_listeners.TryGetValue(typeof(T), out var handler))
                ((Action<T>)handler).Invoke(evt);
        }

        public static void Clear() => _listeners.Clear();
    }

    // ── Combat events ──────────────────────────────────────────────────────────

    public struct RoundStartedEvent { public int RoundNumber; }
    public struct RoundEndedEvent   { public int RoundNumber; public string WinnerId; }
    public struct MatchEndedEvent   { public string WinnerId; }

    public struct ActionSelectedEvent
    {
        public string PlayerId;
        public string ActionId;
    }

    public struct ActionsResolvedEvent
    {
        public string AttackerId;
        public string DefenderId;
        public ResolutionOutcome Outcome;
        public float DamageDealt;
    }

    public struct ReadMeterChangedEvent
    {
        public string PlayerId;
        public float NewValue;   // 0-100
    }

    public struct MomentumChangedEvent
    {
        public string PlayerId;
        public float NewValue;   // -100 to +100
    }

    public struct EnergyChangedEvent
    {
        public string PlayerId;
        public float NewValue;
    }

    public struct PressureChangedEvent
    {
        public string PlayerId;
        public float NewValue;
    }

    public struct InsightGainedEvent
    {
        public string PlayerId;
        public string OpponentPatternId;
    }

    /// <summary>
    /// Requests the ReadMeterSystem add a delta to a player's meter
    /// rather than set it to an absolute value.  Used by character passives.
    /// </summary>
    public struct ReadMeterDeltaEvent
    {
        public string PlayerId;
        public float  Delta;
    }

    public enum ResolutionOutcome
    {
        AttackerWins,
        DefenderWins,
        Clash,
        Neutral
    }
}
