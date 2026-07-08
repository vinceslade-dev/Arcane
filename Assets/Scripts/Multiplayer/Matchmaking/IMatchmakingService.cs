using System;

namespace Arcane.Multiplayer.Matchmaking
{
    /// <summary>
    /// Matchmaking service interface.
    /// Concrete implementation uses Photon Fusion 2 lobbies.
    /// </summary>
    public interface IMatchmakingService
    {
        void FindMatch(MatchmakingRequest request, Action<MatchmakingResult> onComplete);
        void CancelSearch();
    }

    [Serializable]
    public class MatchmakingRequest
    {
        public string PlayerId;
        public int    RankedPoints;
        public string PreferredRegion;
    }

    [Serializable]
    public class MatchmakingResult
    {
        public bool   Success;
        public string RoomId;
        public string OpponentId;
        public string ErrorMessage;
    }
}
