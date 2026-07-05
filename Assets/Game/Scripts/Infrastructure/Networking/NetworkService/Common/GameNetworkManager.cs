using System;
using Unity.Netcode;

namespace Infrastructure.Networking
{
    internal class GameNetworkManager
    {
        protected readonly ConnectionDataBuffer _connectionDataBuffer = new ConnectionDataBuffer();
        protected readonly NetworkManager _networkManager;

        public event Action OnClientConnected;
        public event Action<string> OnClientDisconnected;
        public event Action<ulong> OnMemberConnected;
        public event Action<ulong> OnMemberDisconnected;

        protected GameLobbyManager _gameLobbyManager;

        public GameNetworkManager(NetworkManager networkManager)
        {
            _networkManager = networkManager;
        }

        public virtual void Initialize()
        {
            _networkManager.NetworkConfig.ConnectionApproval = true;

            _networkManager.ConnectionApprovalCallback = ApprovalCheck;
        }

        public virtual Utils.Result StartHost(byte[] connectionData)
        {
            _networkManager.NetworkConfig.ConnectionData = connectionData;

            SetupGameLobby();

            if (!_networkManager.StartHost())
            {
                Console.LogError("Could not start host");
                _gameLobbyManager = null;
                return Utils.Result.Fail("Could not start host");
            }

            RegisterHandlers();
            return Utils.Result.Ok();
        }

        public virtual Utils.Result StartClient(byte[] connectionData)
        {
            _networkManager.NetworkConfig.ConnectionData = connectionData;

            if (!_networkManager.StartClient())
            {
                Console.LogError("Could not start client");
                return Utils.Result.Fail("Could not start client");
            }

            RegisterHandlers();
            return Utils.Result.Ok();
        }

        public virtual void ShutdownHost()
        {
            if (!IsHost) return;

            foreach (ulong id in _networkManager.ConnectedClientsIds)
            {
                if (id != NetcodeId)
                    _networkManager.DisconnectClient(id, "Remote host shutdown");
            }

            _gameLobbyManager = null;
            UnregisterHandlers();
            _networkManager.Shutdown();
        }

        public virtual void ShutdownClient()
        {
            if (!IsClient) return;
            UnregisterHandlers();
            _networkManager.Shutdown();
        }

        public virtual void DisconnectClient(ulong netcodeId, string reason)
        {
            if (_gameLobbyManager == null) return;
            if (!IsHost) return;

            _networkManager.DisconnectClient(netcodeId, reason);
        }

        protected void SetupGameLobby()
        {
            var gameLobbyManager = new GameLobbyManager();
            gameLobbyManager.Initialize();
            _gameLobbyManager = gameLobbyManager;
        }

        #region Connection approval

        protected virtual void ApprovalCheck(NetworkManager.ConnectionApprovalRequest request,
            NetworkManager.ConnectionApprovalResponse response)
        {
            if (!_gameLobbyManager.CanJoin)
            {
                RejectConnection(response, "Lobby is full");
                return;
            }

            var clientId = request.ClientNetworkId;
            var connectionData = request.Payload;

            if (connectionData.Length < sizeof(ulong))
            {
                RejectConnection(response, "Invalid connection data");
                return;
            }

            response.Approved = true;
            response.CreatePlayerObject = false;
            response.Pending = false;

            _connectionDataBuffer.AddConnectionData(clientId, connectionData);

            Console.Log($"Connection approved: netcodeId: {clientId}");
        }

        protected void RejectConnection(NetworkManager.ConnectionApprovalResponse response, string message)
        {
            response.Approved = false;
            response.Reason = message;
            response.Pending = false;
            Console.Log($"Connection rejected: {message}");
        }

        #endregion

        #region Handlers and registration

        protected void RegisterHandlers()
        {
            _networkManager.OnClientConnectedCallback += OnClientConnectedHandler;
            _networkManager.OnClientDisconnectCallback += OnClientDisconnectedHandler;
        }

        private void OnClientConnectedHandler(ulong clientId)
        {
            if (!IsHost)
            {
                Console.Log("Local client connected to the game lobby");
                OnClientConnected?.Invoke();
                return;
            }

            Console.Log("Member connected to the game lobby");
            _gameLobbyManager.OnMemberConnected();
            OnMemberConnected?.Invoke(clientId);
        }

        private void OnClientDisconnectedHandler(ulong clientId)
        {
            if (!IsHost)
            {
                string reason = _networkManager.DisconnectReason;
                string reasonMessage = reason != string.Empty ? reason : "Unexpected error";
                Console.Log($"Local client disconnected from the game lobby: {reasonMessage}");

                UnregisterHandlers();

                OnClientDisconnected?.Invoke(reasonMessage);
                return;
            }

            Console.Log("Member disconnected with id: " + clientId);
            _gameLobbyManager.OnMemberDisconnected();
            OnMemberDisconnected?.Invoke(clientId);
        }

        protected void UnregisterHandlers()
        {
            _networkManager.OnClientConnectedCallback -= OnClientConnectedHandler;
            _networkManager.OnClientDisconnectCallback -= OnClientDisconnectedHandler;
        }

        #endregion

        public bool TryGetConnectionData(ulong netcodeId, out byte[] connectionData)
        {
            return _connectionDataBuffer.TryGetConnectionData(netcodeId, out connectionData);
        }

        public ulong NetcodeId => _networkManager.LocalClientId;

        public bool IsSessionOwner(ulong id)
        {
            return id == 0;
        }

        public bool IsHost => _networkManager.IsHost;
        public bool IsClient => _networkManager.IsClient;
    }
}