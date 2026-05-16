using System;
using Unity.Netcode;
using UnityEngine;

namespace Infrastructure.Networking
{
    public class SinglePlayerGameNetworkManager
    {
        public event Action OnHostShutdown;
        public event Action OnHostReady;

        public event Action<ulong> OnMemberConnected;
        public event Action<ulong> OnMemberDisconnected;

        public event Action OnClientConnected;
        public event Action<string> OnClientDisconnected;

        public Utils.Result StartHost()
        {
            if (!NetworkManager.Singleton.StartHost())
            {
#if DEVELOPMENT_BUILD || UNITY_EDITOR
                Debug.LogError("Could not start host");
                return Utils.Result.Fail("Could not start host");
#endif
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
#if DEVELOPMENT_BUILD || UNITY_EDITOR
            Debug.LogError("Kicking members is not supported in singleplaer mode");
#endif
        }

        public void ShutdownHost()
        {
            UnregisterGlobalHandlers();
            NetworkManager.Singleton.Shutdown();
        }

        public void ShutdownClient()
        {

        }

        public void UnregisterNamedMessageHandler(string name)
        {
            NetworkManager.Singleton.CustomMessagingManager.UnregisterNamedMessageHandler(name);
        }

        #region Handlers and registration

        private void RegisterGlobalHandlers()
        {
            NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnectedHandler;
            NetworkManager.Singleton.OnClientDisconnectCallback += OnClientDisconnectedHandler;
        }

        private void UnregisterGlobalHandlers()
        {
            NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnectedHandler;
            NetworkManager.Singleton.OnClientDisconnectCallback -= OnClientDisconnectedHandler;
        }

        private void OnClientConnectedHandler(ulong clientId)
        {
#if DEVELOPMENT_BUILD || UNITY_EDITOR
            Debug.Log("Client connected to the game lobby");
#endif
            OnClientConnected?.Invoke();
        }

        private void OnClientDisconnectedHandler(ulong clientId)
        {
            string reason = NetworkManager.Singleton.DisconnectReason;
            string reasonMessage = reason != string.Empty ? reason : "Unexpected error";
#if DEVELOPMENT_BUILD || UNITY_EDITOR
            Debug.Log($"Client disconnected from game the lobby: {reasonMessage}");
#endif

            UnregisterGlobalHandlers();

            OnClientDisconnected?.Invoke($"Disconnected: {reasonMessage}");
            return;
        }

        #endregion

        public bool IsSessionOwner(ulong id)
        {
            return id == 0;
        }
        public bool IsHost => NetworkManager.Singleton.IsHost;
        public bool IsClient => NetworkManager.Singleton.IsClient;
    }
}