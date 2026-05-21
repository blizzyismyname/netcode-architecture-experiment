using System;
using Unity.Netcode;
using UnityEngine;

namespace Infrastructure.Networking
{
    public class DevGameNetworkManager
    {
        private readonly NetworkManager _networkManager;

        public event Action OnRemoteHostShutdown;
        public event Action OnHostReady;

        public event Action OnApprovalRequested;
        public event Action<ulong> OnJoinApproved;
        public event Action OnApprovalRejected;

        public event Action<ulong> OnMemberConnected;
        public event Action<ulong> OnMemberDisconnected;

        public event Action OnClientConnected;
        public event Action<string> OnClientDisconnected;

        private GameLobbyManager _gameLobbyManager;

        public DevGameNetworkManager(NetworkManager networkManager)
        {
            _networkManager = networkManager;
        }

        public void Initialize()
        {
            _networkManager.ConnectionApprovalCallback = ApprovalCheck;
        }

        public Utils.Result StartHost()
        {
            SetupGameLobby();

            if (!_networkManager.StartHost())
            {
#if DEVELOPMENT_BUILD || UNITY_EDITOR
                Debug.LogError("Could not start host");
#endif
                _gameLobbyManager = null;
#if DEVELOPMENT_BUILD || UNITY_EDITOR
                return Utils.Result.Fail("Could not start host");
#endif
            }

            RegisterGlobalHandlers();
            return Utils.Result.Ok();
        }

        public Utils.Result StartClient()
        {
            if (!_networkManager.StartClient())
            {
#if DEVELOPMENT_BUILD || UNITY_EDITOR
                Debug.LogError("Could not start client");
#endif
                return Utils.Result.Fail("Could not start client");
            }

            RegisterClientHandlers();
            RegisterGlobalHandlers();
            return Utils.Result.Ok();
        }

        public void KickMember(ulong netcodeId)
        {
            if (_gameLobbyManager == null) return;
            if (!IsHost) return;

            _networkManager.DisconnectClient(netcodeId, "You has been kicked from game");
        }

        public void ShutdownHost()
        {
            if (!IsHost) return;
            BroadcastMessage("HostShutdown", new FastBufferWriter(0, Unity.Collections.Allocator.Temp), NetworkDelivery.Reliable);
            _gameLobbyManager = null;
            UnregisterGlobalHandlers();
            _networkManager.Shutdown();
        }

        public void ShutdownClient()
        {
            if (!IsClient) return;
            UnregisterClientHandlers();
            UnregisterGlobalHandlers();
            _networkManager.Shutdown();
        }

        public void BroadcastMessage(string message, FastBufferWriter data, NetworkDelivery networkDelivery)
        {
            _networkManager.CustomMessagingManager.SendNamedMessageToAll(message, data, networkDelivery);
        }

        public void RegisterNamedMessageHandler(string name, CustomMessagingManager.HandleNamedMessageDelegate callback)
        {
            _networkManager.CustomMessagingManager.RegisterNamedMessageHandler(name, callback);
        }

        public void UnregisterNamedMessageHandler(string name)
        {
            _networkManager.CustomMessagingManager.UnregisterNamedMessageHandler(name);
        }

        private void SetupGameLobby()
        {
            var gameLobbyManager = new GameLobbyManager();
            gameLobbyManager.Initialize();
            _gameLobbyManager = gameLobbyManager;
        }

        #region Connection approval

        private void ApprovalCheck(NetworkManager.ConnectionApprovalRequest request, NetworkManager.ConnectionApprovalResponse response)
        {
            var clientId = request.ClientNetworkId;

            if (!_gameLobbyManager.CanJoin)
            {
                RejectConnection(response, "Lobby is full");
                return;
            }

            response.Approved = true;
            response.CreatePlayerObject = false;
            response.Pending = false;
#if DEVELOPMENT_BUILD || UNITY_EDITOR
            Debug.Log($"Connection approved: netcodeId: {clientId}");
#endif
            OnJoinApproved?.Invoke(clientId);
        }

        private void RejectConnection(NetworkManager.ConnectionApprovalResponse response, string message)
        {
            response.Approved = false;
            response.Reason = message;
            response.Pending = false;
#if DEVELOPMENT_BUILD || UNITY_EDITOR
            Debug.Log($"Connection rejected: {message}");
#endif
            OnApprovalRejected?.Invoke();
        }

        #endregion

        #region Handlers and registration

        private void RegisterClientHandlers()
        {
            RegisterNamedMessageHandler("HostShutdown", HostShutdownHandler);
        }

        private void UnregisterClientHandlers()
        {
            UnregisterNamedMessageHandler("HostShutdown");
        }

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
            if (NetcodeId == clientId)
            {
#if DEVELOPMENT_BUILD || UNITY_EDITOR
                Debug.Log("Client connected to the game lobby");
#endif
                OnClientConnected?.Invoke();
                return;
            }

            if (IsHost)
            {
                _gameLobbyManager.OnMemberConnected();
            }

            OnMemberConnected?.Invoke(clientId);
        }

        private void OnClientDisconnectedHandler(ulong clientId)
        {
            if (NetcodeId == clientId)
            {
                string reason = _networkManager.DisconnectReason;
                string reasonMessage = reason != string.Empty ? reason : "Unexpected error";
#if DEVELOPMENT_BUILD || UNITY_EDITOR
                Debug.Log($"Client disconnected from game the lobby: {reasonMessage}");
#endif

                UnregisterGlobalHandlers();
                UnregisterClientHandlers();

                OnClientDisconnected?.Invoke($"Disconnected: {reasonMessage}");
                return;
            }

            if (IsHost)
            {
                _gameLobbyManager.OnMemberDisconnected();
            }

            OnMemberDisconnected?.Invoke(clientId);
        }

        private void HostShutdownHandler(ulong senderId, FastBufferReader _)
        {
            if (!IsSessionOwner(senderId))
            {
#if DEVELOPMENT_BUILD || UNITY_EDITOR
                Debug.LogWarning($"Unauthorized client with id {senderId} tried to broadcast shutdown message");
#endif
                return;
            }
#if DEVELOPMENT_BUILD || UNITY_EDITOR
            Debug.Log("Recieved remote host shutdown message");
#endif
            OnRemoteHostShutdown?.Invoke();
        }

#endregion

        public ulong NetcodeId => _networkManager.LocalClientId;
        public bool IsSessionOwner(ulong id)
        {
            return id == 0;
        }
        public bool IsHost => _networkManager.IsHost;
        public bool IsClient => _networkManager.IsClient;
    }
}