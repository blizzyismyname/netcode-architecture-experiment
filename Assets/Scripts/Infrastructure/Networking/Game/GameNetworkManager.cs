using System;
using Unity.Netcode;
using UnityEngine;
using VContainer.Unity;

namespace Infrastructure.Networking
{
    public class GameNetworkManager
    {
        public event Action OnHostShutdown;
        public event Action OnHostReady;

        public event Action OnApprovalRequested;
        // NetcodeId, SteamId
        public event Action<ulong, ulong> OnJoinApproved;
        public event Action OnApprovalRejected;

        public event Action OnClientConnected;
        public event Action<string> OnClientDisconnected;

        public event Action<ulong> OnMemberConnected;
        public event Action<ulong> OnMemberDisconnected;

        private GameLobbyManager _gameLobbyManager;

        public Utils.Result StartHost(ulong steamId)
        {
            NetworkManager.Singleton.NetworkConfig.ConnectionData = BitConverter.GetBytes(steamId);

            if (!NetworkManager.Singleton.StartHost())
            {
                Debug.LogError("Could not start host");
                return Utils.Result.Fail("Could not start host");
            }

            NetworkManager.Singleton.ConnectionApprovalCallback = ApprovalCheck;
            SetupGameLobby();
            RegisterGlobalHandlers();
            return Utils.Result.Ok();
        }

        public Utils.Result StartClient(ulong steamId)
        {
            NetworkManager.Singleton.NetworkConfig.ConnectionData = BitConverter.GetBytes(steamId);

            if (!NetworkManager.Singleton.StartClient())
            {
                Debug.LogError("Could not start client");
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

            NetworkManager.Singleton.DisconnectClient(netcodeId);
        }

        public void ShutdownHost()
        {
            if (!IsHost) return;
            BroadcastMessage("HostShutdown", new FastBufferWriter(0, Unity.Collections.Allocator.Temp), NetworkDelivery.Reliable);
            _gameLobbyManager = null;
            UnregisterGlobalHandlers();
            NetworkManager.Singleton.Shutdown();
        }

        public void ShutdownClient()
        {
            if (!IsClient) return;
            UnregisterClientHandlers();
            UnregisterGlobalHandlers();
            NetworkManager.Singleton.Shutdown();
        }

        public void BroadcastMessage(string message, FastBufferWriter data, NetworkDelivery networkDelivery)
        {
            NetworkManager.Singleton.CustomMessagingManager.SendNamedMessageToAll(message, data, networkDelivery);
        }

        public void RegisterNamedMessageHandler(string name, CustomMessagingManager.HandleNamedMessageDelegate callback)
        {
            NetworkManager.Singleton.CustomMessagingManager.RegisterNamedMessageHandler(name, callback);
        }

        public void UnregisterNamedMessageHandler(string name)
        {
            NetworkManager.Singleton.CustomMessagingManager.UnregisterNamedMessageHandler(name);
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
            var connectionData = request.Payload;

            if (connectionData.Length < sizeof(ulong))
            {
                RejectConnection(response, "Invalid connection data");
                return;
            }

            ulong clientSteamId = BitConverter.ToUInt64(connectionData, 0);

            if (clientSteamId == 0)
            {
                RejectConnection(response, "Invalid steamID");
                return;
            }

            if (!_gameLobbyManager.CanJoin)
            {
                RejectConnection(response, "Lobby is full");
                return;
            }

            response.Approved = true;
            response.CreatePlayerObject = false;
            response.Pending = false;
            OnJoinApproved?.Invoke(clientId, clientSteamId);
        }

        private void RejectConnection(NetworkManager.ConnectionApprovalResponse response, string message)
        {
            response.Approved = false;
            response.Reason = message;
            response.Pending = false;
            Debug.Log($"Cllient rejected reason: {message}");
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
            if (NetcodeId == clientId)
            {
                Debug.Log("Client connected");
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
                string reason = NetworkManager.Singleton.DisconnectReason;
                string reasonMessage = reason != string.Empty ? reason : "Unexpected reason";
                Debug.Log($"Client disconnected reason: {reasonMessage}");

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
                Debug.LogWarning("Unauthorized client tried to broadcast shutdown message");
                return;
            }

            Debug.Log("Recieved host shutdown message");
            OnHostShutdown?.Invoke();
        }

#endregion

        public ulong NetcodeId => NetworkManager.Singleton.LocalClientId;
        public bool IsSessionOwner(ulong id)
        {
            return NetworkManager.Singleton.ConnectedClients[id].IsSessionOwner;
        }
        public bool IsHost => NetworkManager.Singleton.IsHost;
        public bool IsClient => NetworkManager.Singleton.IsClient;
    }
}