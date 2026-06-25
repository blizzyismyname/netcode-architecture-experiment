using Cysharp.Threading.Tasks;
using System;

namespace Infrastructure.Networking
{
    /// <summary>
    /// Defines the contract for a network service responsible for managing connection lifecycles 
    /// and translating identifiers between Steam and Unity Netcode for GameObjects.
    /// </summary>
    public interface INetworkService : IDisposable
    {
        internal UniTaskVoid StartHostAsync();
        internal UniTaskVoid StartClientAsync();

        /// <summary>
        /// Disconnects a specific client from the server.
        /// </summary>
        /// <param name="netcodeId">The Netcode client ID of the player to kick.</param>
        void KickMember(ulong netcodeId);

        /// <summary>
        /// Gracefully shuts down the current network session.
        /// </summary>
        void Shutdown();

        /// <summary>
        /// Retrieves the Steam ID associated with the specified Netcode client ID.
        /// </summary>
        /// <param name="netcodeId">The Netcode for GameObjects client ID.</param>
        /// <returns>The corresponding Steam ID, or 0 if not found.</returns>
        ulong GetSteamId(ulong netcodeId);

        /// <summary>
        /// Retrieves the Netcode client ID associated with the specified Steam ID.
        /// </summary>
        /// <param name="steamId">The Steam ID of the client.</param>
        /// <returns>The corresponding Netcode client ID, or 0 if not found.</returns>
        ulong GetNetcodeId(ulong steamId);
    }
}