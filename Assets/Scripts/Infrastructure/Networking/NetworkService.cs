using Unity.Netcode;
using Infrastructure.Events;

namespace Infrastructure.Networking
{
    public class NetworkService
    {
        private SteamNetworkManager _steamNetworkManager;
        private GameNetworkManager _gameNetworkManager;
        private NetworkEventBus _networkEventBus;
        private NetworkBridge _networkBridge;

        public NetworkService(SteamNetworkManager steamNetworkManager, GameNetworkManager gameNetworkManager, NetworkBridge networkBridge, NetworkEventBus networkEventBus)
        {
            _steamNetworkManager = steamNetworkManager;
            _gameNetworkManager = gameNetworkManager;
            _networkEventBus = networkEventBus;
            _networkBridge = networkBridge;
        }

        public void Initialize()
        {
            RegisterHandlers();
        }

        public async void StartHostAsync()
        {
            var result = await _steamNetworkManager.CreateLobbyAsync();

            if (result.Failed)
            {
                _networkEventBus.Publish(new NetworkErrorEvent(result));
                return;
            }

            result = _gameNetworkManager.StartHost();

            if (result.Failed)
            {
                _networkEventBus.Publish(new NetworkErrorEvent(result));
                return;
            }

            _networkEventBus.Publish(new HostStartedEvent());
        }

        public void SetLobbyPrivacy(LobbyPrivacy lobbyPrivacy)
        {
            _steamNetworkManager.SetLobbyPrivacy(lobbyPrivacy);
            _gameNetworkManager.SetLobbyPrivacy(lobbyPrivacy);
        }

        public void KickMemberViaSteamId(ulong steamId)
        {
            _steamNetworkManager.KickMember(steamId);
            _gameNetworkManager.KickMember(_networkBridge.GetNetcodeId(steamId));
        }

        public void KickMemberViaNetcodeId(ulong netcodeId)
        {
            _gameNetworkManager.KickMember(netcodeId);
            _steamNetworkManager.KickMember(_networkBridge.GetSteamId(netcodeId));
        }

        public void Shutdown()
        {
            if (_gameNetworkManager.IsClient)
            {
                ShutdownClient();
            }

            if (_gameNetworkManager.IsHost)
            {
                ShutdownHost();
            }

            _networkEventBus.Publish(new ShutdownEvent());
        }

        private void ShutdownClient()
        {
            _gameNetworkManager.ShutdownClient();
            _steamNetworkManager.LeaveLobby();
        }

        private void ShutdownHost()
        {
            _gameNetworkManager.ShutdownHost();
            _steamNetworkManager.LeaveLobby();
            _networkBridge.ClearIds();
        }

        #region Handlers and registration

        private void RegisterHandlers()
        {
            _steamNetworkManager.OnLobbyEntered += OnLobbyEnteredHandler;

            _gameNetworkManager.OnJoinApproved += OnJoinApprovedHandler;

            NetworkManager.Singleton.CustomMessagingManager.RegisterNamedMessageHandler(
                    "SyncBridge",
                    HandleBridgeSyncMessage
                );
        }

        private void OnLobbyEnteredHandler()
        {
            var result = _gameNetworkManager.StartClient(_steamNetworkManager.SteamId);

            if (result.Failed)
            {
                _networkEventBus.Publish(new NetworkErrorEvent(result));
                _steamNetworkManager.LeaveLobby();
                return;
            }

            _networkEventBus.Publish(new ClientStartedEvent());
        }

        private void OnJoinApprovedHandler(ulong netcodeId, ulong steamId)
        {
            _networkBridge.RegisterIds(steamId, netcodeId);

            NetworkBridgeSyncUtils.SyncNetworkBridgeToAll(_networkBridge);
        }

        private void HandleBridgeSyncMessage(ulong senderId, FastBufferReader reader)
        {
            NetworkBridgeSyncUtils.DeserializeBridge(reader, _networkBridge);

            _networkEventBus.Publish(new BridgeSyncEvent(_networkBridge));
        }

        #endregion

        public LobbyPrivacy? LobbyPrivacy => _gameNetworkManager?.LobbyPrivacy;
    }
}