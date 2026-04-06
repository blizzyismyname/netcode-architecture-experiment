using Infrastructure.Events;
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;
using VContainer.Unity;
using Cysharp.Threading.Tasks;

namespace Infrastructure.Networking
{
    public class NetworkService : IInitializable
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

        public async UniTaskVoid StartHostAsync()
        {
            Utils.Result result = await _steamNetworkManager.CreateLobbyAsync();

            if (result.Failed)
            {
                _networkEventBus.Publish(new NetworkErrorEvent(result));
                return;
            }

            result = _gameNetworkManager.StartHost(_steamNetworkManager.SteamId);

            if (result.Failed)
            {
                _networkEventBus.Publish(new NetworkErrorEvent(result));
                return;
            }

            SetLobbyPrivacy(Networking.LobbyPrivacy.Private);

            _networkBridge.ClearIds();
            _networkBridge.RegisterIds(_steamNetworkManager.SteamId, _gameNetworkManager.NetcodeId);

            Debug.Log("Host started");
            _networkEventBus.Publish(new HostStartedEvent());
        }

        public void SetLobbyPrivacy(LobbyPrivacy lobbyPrivacy)
        {
            _steamNetworkManager.SetLobbyPrivacy(lobbyPrivacy);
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
            if (_gameNetworkManager.IsHost)
            {
                ShutdownHost();
                _networkEventBus.Publish(new ShutdownEvent());
                return;
            }

            if (_gameNetworkManager.IsClient)
            {
                ShutdownClient();
                _networkEventBus.Publish(new ShutdownEvent());
                return;
            }
        }

        private void ShutdownClient()
        {
            Debug.Log("Shutting down client");
            _gameNetworkManager.UnregisterNamedMessageHandler(NetworkBridgeSyncUtils.SYNC_BRIDGE_MSG);
            _gameNetworkManager.ShutdownClient();
            _steamNetworkManager.LeaveLobby();
            _networkBridge.ClearIds();
        }

        private void ShutdownHost()
        {
            Debug.Log("Shutting down host");
            _gameNetworkManager.ShutdownHost();
            _steamNetworkManager.LeaveLobby();
            _networkBridge.ClearIds();
        }

        #region Handlers and registration

        private void RegisterHandlers()
        {
            _steamNetworkManager.OnLobbyEntered += OnLobbyEnteredHandler;

            _gameNetworkManager.OnJoinApproved += OnJoinApprovedHandler;

            _gameNetworkManager.OnMemberConnected += OnMemberConnected;
            _gameNetworkManager.OnMemberDisconnected += OnMemberDisonnected;
        }

        private void OnLobbyEnteredHandler()
        {
            if (_gameNetworkManager.IsHost)
                return;

            Utils.Result result = _gameNetworkManager.StartClient(_steamNetworkManager.SteamId);

            if (result.Failed)
            {
                _networkEventBus.Publish(new NetworkErrorEvent(result));
                _steamNetworkManager.LeaveLobby();
                return;
            }

            _gameNetworkManager.RegisterNamedMessageHandler(NetworkBridgeSyncUtils.SYNC_BRIDGE_MSG, HandleBridgeSyncMessage);

            Debug.Log("Client started");
            _networkEventBus.Publish(new ClientStartedEvent());
        }

        private void OnJoinApprovedHandler(ulong netcodeId, ulong steamId)
        {
            _networkBridge.RegisterIds(steamId, netcodeId);
        }

        private void OnMemberConnected(ulong id)
        {
            if (_gameNetworkManager.IsHost)
            {
                NetworkBridgeSyncUtils.SyncNetworkBridgeToAll(_gameNetworkManager, _networkBridge);
            }
        }

        private void OnMemberDisonnected(ulong id)
        {
            if (_gameNetworkManager.IsHost)
            {
                NetworkBridgeSyncUtils.SyncNetworkBridgeToAll(_gameNetworkManager, _networkBridge);
            }
        }

        private void HandleBridgeSyncMessage(ulong senderId, FastBufferReader reader)
        {
            if (!_gameNetworkManager.IsSessionOwner(senderId))
            {
                Debug.LogError("Received message from unauthorized client, ignoring");
                return;
            }

            var oldSteamToNet = new Dictionary<ulong, ulong>(_networkBridge.SteamToNet);

            NetworkBridgeSyncUtils.DeserializeBridge(reader, _networkBridge);

            var newSteamToNet = _networkBridge.SteamToNet;

            foreach (var kvp in newSteamToNet)
            {
                if (!oldSteamToNet.ContainsKey(kvp.Key))
                {
                    _networkEventBus.Publish(new MemberConnectedEvent(kvp.Key, kvp.Value));
                }
            }

            foreach (var kvp in oldSteamToNet)
            {
                if (!newSteamToNet.ContainsKey(kvp.Key))
                {
                    _networkEventBus.Publish(new MemberDisconnectedEvent(kvp.Key, kvp.Value));
                }
            }

            _networkEventBus.Publish(new BridgeSyncEvent(_networkBridge));
        }

        #endregion

        public ulong GetSteamId(ulong netcodeId) => _networkBridge.GetSteamId(netcodeId);
        public ulong GetNetcodeId(ulong steamId) => _networkBridge.GetNetcodeId(steamId);

        public LobbyPrivacy? LobbyPrivacy => _steamNetworkManager?.LobbyPrivacy;
    }
}