using System;

namespace Arcane.Multiplayer.Synchronization
{
    /// <summary>
    /// Abstracts Photon Fusion 2 behind a simple interface.
    /// The rest of the game only sees INetworkSession, not Photon types directly.
    /// This allows swapping the networking backend without touching game code.
    /// </summary>
    public interface INetworkSession
    {
        bool IsConnected { get; }

        /// <summary>Send this player's action choice for the current exchange.</summary>
        void SendAction(string actionId, Action<bool> onAck);

        /// <summary>Invoked when the opponent's action arrives from the network.</summary>
        event Action<string> OnOpponentActionReceived;

        void Disconnect();
    }
}
