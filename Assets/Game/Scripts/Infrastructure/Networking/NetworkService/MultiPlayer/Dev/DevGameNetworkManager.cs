using System;
using Unity.Netcode;

namespace Infrastructure.Networking
{
    internal class DevGameNetworkManager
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
                Console.LogError("Could not start host");
                _gameLobbyManager = null;
                return Utils.Result.Fail("Could not start host");
            }

            RegisterGlobalHandlers();
            return Utils.Result.Ok();
        }

        public Utils.Result StartClient()
        {
            if (!_networkManager.StartClient())
            {
                Console.LogError("Could not start client");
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
            Console.LogInfo($"Connection approved: netcodeId: {clientId}");
            OnJoinApproved?.Invoke(clientId);
        }

        private void RejectConnection(NetworkManager.ConnectionApprovalResponse response, string message)
        {
            response.Approved = false;
            response.Reason = message;
            response.Pending = false;
            Console.LogInfo($"Connection rejected: {message}");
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
                Console.LogInfo("Client connected to the game lobby");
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
                Console.LogInfo($"Client disconnected from game the lobby: {reasonMessage}");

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
                Console.LogWarning($"Unauthorized client with id {senderId} tried to broadcast shutdown message");
                return;
            }
            Console.LogInfo("Recieved remote host shutdown message");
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