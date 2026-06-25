using System;
using Unity.Netcode;
using UnityEngine;

namespace Infrastructure.Networking
{
    internal class SinglePlayerGameNetworkManager
    {
        private readonly NetworkManager _networkManager;

        public event Action OnHostShutdown;
        public event Action OnHostReady;

        public event Action<ulong> OnMemberConnected;
        public event Action<ulong> OnMemberDisconnected;

        public event Action OnClientConnected;
        public event Action<string> OnClientDisconnected;

        public SinglePlayerGameNetworkManager(NetworkManager networkManager)
        {
            _networkManager = networkManager;
        }

        public Utils.Result StartHost()
        {
            if (!_networkManager.StartHost())
            {
                Console.LogError("Could not start host");
                return Utils.Result.Fail("Could not start host");
            }

            RegisterGlobalHandlers();
            return Utils.Result.Ok();
        }

        public Utils.Result StartClient()
        {
            return Utils.Result.Fail("Cant not start client in singleplayer mode");
        }

        public void KickMember(ulong netcodeId)
        {
            Console.LogWarning("Kicking members is not supported in singleplaer mode");
        }

        public void ShutdownHost()
        {
            UnregisterGlobalHandlers();
            _networkManager.Shutdown();
        }

        public void ShutdownClient()
        {

        }

        public void UnregisterNamedMessageHandler(string name)
        {
            _networkManager.CustomMessagingManager.UnregisterNamedMessageHandler(name);
        }

        #region Handlers and registration

        private void RegisterGlobalHandlers()
        {
            _networkManager.OnClientConnectedCallback += OnClientConnectedHandler;
            _networkManager.OnClientDisconnectCallback += OnClientDisconnectedHandler;
        }

        private void UnregisterGlobalHandlers()
        {
            _networkManager.OnClientConnectedCallback -= OnClientConnectedHandler;
            _networkManager.OnClientDisconnectCallback -= OnClientDisconnectedHandler;
        }

        private void OnClientConnectedHandler(ulong clientId)
        {
            Console.LogInfo("Client connected to the game lobby");
            OnClientConnected?.Invoke();
        }

        private void OnClientDisconnectedHandler(ulong clientId)
        {
            string reason = _networkManager.DisconnectReason;
            string reasonMessage = reason != string.Empty ? reason : "Unexpected error";
            Console.LogInfo($"Client disconnected from game the lobby: {reasonMessage}");

            UnregisterGlobalHandlers();

            OnClientDisconnected?.Invoke($"Disconnected: {reasonMessage}");
            return;
        }

        #endregion

        public bool IsSessionOwner(ulong id)
        {
            return id == 0;
        }
        public bool IsHost => _networkManager.IsHost;
        public bool IsClient => _networkManager.IsClient;
    }
}