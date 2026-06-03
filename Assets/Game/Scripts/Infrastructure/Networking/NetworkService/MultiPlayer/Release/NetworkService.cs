using Cysharp.Threading.Tasks;
using Infrastructure.Events;
using Steamworks.Data;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using VContainer.Unity;

namespace Infrastructure.Networking
{
    public class NetworkService : IInitializable, INetworkService
    {
        private readonly SteamNetworkManager _steamNetworkManager;
        private readonly GameNetworkManager _gameNetworkManager;
        private readonly NetworkEventBus _networkEventBus;
        private readonly NetworkBridge _networkBridge;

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
                _steamNetworkManager.LeaveLobby();
                _networkEventBus.Publish(new NetworkErrorEvent(result));
                return;
            }

            _networkBridge.ClearIds();
            _networkBridge.RegisterIds(_steamNetworkManager.SteamId, _gameNetworkManager.NetcodeId);
            _networkEventBus.Publish(new HostStartedEvent());
        }

        public UniTaskVoid StartClientAsync()
        {
#if DEVELOPMENT_BUILD || UNITY_EDITOR
            Debug.LogWarning("Manual client start is not supported in network service release version");
#endif
            return new UniTaskVoid();
        }

        public void KickMember(ulong netcodeId)
        {
            _gameNetworkManager.KickMember(netcodeId);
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
            _gameNetworkManager.UnregisterNamedMessageHandler(NetworkBridgeSyncUtils.SYNC_BRIDGE_MSG);
            _gameNetworkManager.ShutdownClient();
            _steamNetworkManager.LeaveLobby();
            _networkBridge.ClearIds();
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
            _gameNetworkManager.OnClientDisconnected += OnClientDisconnectedHandler;

            _gameNetworkManager.OnJoinApproved += OnJoinApprovedHandler;

            _gameNetworkManager.OnMemberConnected += OnMemberConnected;
            _gameNetworkManager.OnMemberDisconnected += OnMemberDisonnected;

            _gameNetworkManager.OnHostShutdown += OnHostShutdownHandler;
        }

        private void OnLobbyEnteredHandler(Lobby lobby)
        {
            if (_steamNetworkManager.IsLobbyOwner)
                return;

            Utils.Result result = _gameNetworkManager.StartClient(_steamNetworkManager.SteamId, lobby.Owner.Id);

            if (result.Failed)
            {
                _networkEventBus.Publish(new NetworkErrorEvent(result));
                _steamNetworkManager.LeaveLobby();
                return;
            }

            _gameNetworkManager.RegisterNamedMessageHandler(NetworkBridgeSyncUtils.SYNC_BRIDGE_MSG, HandleBridgeSyncMessage);
#if DEVELOPMENT_BUILD || UNITY_EDITOR
            Debug.Log("Client started");
#endif
            _networkEventBus.Publish(new ClientStartedEvent());
        }

        private void OnClientDisconnectedHandler(string reason)
        {
            _networkEventBus.Publish(new NetworkErrorEvent(Utils.Result.Fail(reason)));
            _steamNetworkManager.LeaveLobby();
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
                _networkEventBus.Publish(new MemberConnectedEvent(_networkBridge.GetSteamId(id), id));
            }
#if DEVELOPMENT_BUILD || UNITY_EDITOR
            Debug.Log($"Member with netcodeId {id} connected");
#endif
        }

        private void OnMemberDisonnected(ulong id)
        {
            if (_gameNetworkManager.IsHost)
            {
                _networkEventBus.Publish(new MemberDisconnectedEvent(_networkBridge.GetSteamId(id), id));

                _networkBridge.UnregisterIdsUsingNetcodeId(id);

                NetworkBridgeSyncUtils.SyncNetworkBridgeToAll(_gameNetworkManager, _networkBridge);
            }
#if DEVELOPMENT_BUILD || UNITY_EDITOR
            Debug.Log($"Member with netcodeId {id} disconnected");
#endif
        }

        private void HandleBridgeSyncMessage(ulong senderId, FastBufferReader reader)
        {
            if (!_gameNetworkManager.IsSessionOwner(senderId))
            {
#if DEVELOPMENT_BUILD || UNITY_EDITOR
                Debug.LogError($"Received network bridge sync message from unauthorized client with id {senderId}, ignoring");
#endif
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
#if DEVELOPMENT_BUILD || UNITY_EDITOR
            Debug.Log("Network bridge sync. New bridge data: " + _networkBridge.ToString());
#endif
            _networkEventBus.Publish(new BridgeSyncEvent(_networkBridge));
        }

        private void OnHostShutdownHandler()
        {
            ShutdownClient();
        }

        #endregion

        public ulong GetSteamId(ulong netcodeId) => _networkBridge.GetSteamId(netcodeId);
        public ulong GetNetcodeId(ulong steamId) => _networkBridge.GetNetcodeId(steamId);

        public void Dispose()
        {
            Shutdown();
        }
    }
}