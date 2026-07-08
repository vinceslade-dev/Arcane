using System;
using System.Collections.Generic;

namespace Arcane.Core.Services
{
    /// <summary>
    /// Simple service locator.
    /// Keeps managers decoupled from one another; each requests what it needs
    /// rather than holding direct MonoBehaviour references.
    /// </summary>
    public static class ServiceLocator
    {
        private static readonly Dictionary<Type, object> _services = new();

        public static void Register<T>(T service) where T : class
        {
            _services[typeof(T)] = service ?? throw new ArgumentNullException(nameof(service));
        }

        public static T Get<T>() where T : class
        {
            if (_services.TryGetValue(typeof(T), out var service))
                return (T)service;
            throw new InvalidOperationException($"Service {typeof(T).Name} is not registered.");
        }

        public static bool TryGet<T>(out T service) where T : class
        {
            if (_services.TryGetValue(typeof(T), out var obj))
            {
                service = (T)obj;
                return true;
            }
            service = null;
            return false;
        }

        public static void Clear() => _services.Clear();
    }

    // ── Service interfaces ─────────────────────────────────────────────────────

    public interface IAnalyticsService
    {
        void LogEvent(string eventName, params (string key, object value)[] parameters);
    }

    public interface IBackendService
    {
        void Authenticate(string method, Action<bool> onComplete);
        void GetPlayerProfile(string playerId, Action<PlayerProfile> onComplete);
        void SavePlayerProfile(PlayerProfile profile, Action<bool> onComplete);
    }

    public interface IAudioService
    {
        void PlaySFX(string id, float volume = 1f);
        void PlayMusic(string id, bool loop = true);
        void StopMusic();
    }

    // ── Stub implementations (replace with real adapters) ─────────────────────

    public class UnityAnalyticsService : IAnalyticsService
    {
        public void LogEvent(string eventName, params (string key, object value)[] parameters)
        {
            // TODO: wire up Unity Analytics / Firebase Analytics
            UnityEngine.Debug.Log($"[Analytics] {eventName}");
        }
    }

    public class PlayFabBackendService : IBackendService
    {
        public void Authenticate(string method, Action<bool> onComplete) => onComplete?.Invoke(true);
        public void GetPlayerProfile(string playerId, Action<PlayerProfile> onComplete) => onComplete?.Invoke(new PlayerProfile());
        public void SavePlayerProfile(PlayerProfile profile, Action<bool> onComplete) => onComplete?.Invoke(true);
    }

    public class AudioService : IAudioService
    {
        public void PlaySFX(string id, float volume = 1f)  { /* TODO */ }
        public void PlayMusic(string id, bool loop = true) { /* TODO */ }
        public void StopMusic()                            { /* TODO */ }
    }

    [System.Serializable]
    public class PlayerProfile
    {
        public string PlayerId;
        public string DisplayName;
        public int    RankedPoints;
        public int    Level;
    }
}
