using System;
using Cysharp.Threading.Tasks;
using Infrastructure.EventBus;
using Steamworks.Data;
using System.Collections.Generic;
using Unity.Netcode;

namespace Infrastructure.Networking
{
    internal class ReleaseNetworkService : INetworkService
    {
        private readonly SteamNetworkManager _steamNetworkManager;
        private readonly GameNetworkManager _gameNetworkManager;
        private readonly NetworkEventBus _networkEventBus;
        private readonly NetworkBridge _networkBridge;

        internal ReleaseNetworkService(SteamNetworkManager steamNetworkManager, GameNetworkManager gameNetworkManager,
            NetworkBridge networkBridge, NetworkEventBus networkEventBus)
        {
            _steamNetworkManager = steamNetworkManager;
            _gameNetworkManager = gameNetworkManager;
            _networkEventBus = networkEventBus;
            _networkBridge = networkBridge;
        }

        public void Initialize()
        {
            RegisterHandlersGlobal();
        }

        public async UniTaskVoid StartHostAsync()
        {
            Utils.Result result = await _steamNetworkManager.CreateLobbyAsync();

            if (result.Failed)
            {
                _networkEventBus.Publish(new NetworkErrorEvent(result));
                return;
            }

            byte[] connectionData = BitConverter.GetBytes(_steamNetworkManager.SteamId);
            result = _gameNetworkManager.StartHost(connectionData);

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
            Console.LogWarning("Manual client start is not supported in release");
            return new UniTaskVoid();
        }

        public void KickMember(ulong netcodeId)
        {
            _gameNetworkManager.DisconnectClient(netcodeId, "You have been kicked from the lobby");
        }

        public void Shutdown()
        {
            if (_gameNetworkManager.IsHost)
            {
                UnregisterHandlersGlobal();
                ShutdownHost();
                _networkEventBus.Publish(new ShutdownEvent());
                return;
            }

            if (_gameNetworkManager.IsClient)
            {
                UnregisterHandlersClient();
                UnregisterHandlersGlobal();
                ShutdownClient();
                _networkEventBus.Publish(new ShutdownEvent());
                return;
            }
        }

        private void ShutdownClient()
        {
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

        private void RegisterHandlersGlobal()
        {
            _steamNetworkManager.OnLobbyEntered += OnLobbyEnteredHandler;
            _gameNetworkManager.OnClientDisconnected += OnClientDisconnectedHandler;
            _gameNetworkManager.OnMemberConnected += OnMemberConnected;
            _gameNetworkManager.OnMemberDisconnected += OnMemberDisonnected; // Сохранена ваша опечатка в названии
        }

        private void RegisterHandlersClient()
        {
            CustomMessager.RegisterNamedMessageHandler(Messages.BRIDGE_SYNC, HandleBridgeSyncMessage);
            CustomMessager.RegisterNamedMessageHandler(Messages.MEMBER_CONNECTED, HandleMemberConnectedMessage);
            CustomMessager.RegisterNamedMessageHandler(Messages.MEMBER_DISCONNECTED, HandleMemberDisconnectedMessage);
        }

        private void OnLobbyEnteredHandler(Lobby lobby)
        {
            if (_steamNetworkManager.IsLobbyOwner)
                return;

            _steamNetworkManager.SetTargetSteamId(lobby.Owner.Id);

            byte[] connectionData = BitConverter.GetBytes(_steamNetworkManager.SteamId);
            Utils.Result result = _gameNetworkManager.StartClient(connectionData);

            if (result.Failed)
            {
                _networkEventBus.Publish(new NetworkErrorEvent(result));
                _steamNetworkManager.LeaveLobby();
                return;
            }
            
            RegisterHandlersClient();
            
            Console.Log("Client started");
            _networkEventBus.Publish(new ClientStartedEvent());
        }

        private void OnClientDisconnectedHandler(string reason)
        {
            _steamNetworkManager.LeaveLobby();
            _networkEventBus.Publish(new NetworkErrorEvent(Utils.Result.Fail(reason)));
        }

        private void OnMemberConnected(ulong id)
        {
            if (_gameNetworkManager.TryGetConnectionData(id, out var connectionData))
            {
                ulong steamId = BitConverter.ToUInt64(connectionData, 0);

                if (steamId == 0)
                {
                    _gameNetworkManager.DisconnectClient(id, "Invalid steam ID");
                    return;
                }
                
                _networkBridge.RegisterIds(steamId, id);
                
                NetworkBridgeSyncUtils.SyncNetworkBridge(id, _networkBridge);
                NetworkBridgeSyncUtils.SyncChange(Messages.MEMBER_CONNECTED, id, steamId);
                
                _networkEventBus.Publish(new MemberConnectedEvent(_networkBridge.GetSteamId(id), id));
            }
            else
            {
                _gameNetworkManager.DisconnectClient(id, "Invalid connection data");
            }
        }

        private void OnMemberDisonnected(ulong id)
        {
            ulong steamId = _networkBridge.GetSteamId(id);
            
            NetworkBridgeSyncUtils.SyncChange(Messages.MEMBER_DISCONNECTED, id, steamId);
            _networkEventBus.Publish(new MemberDisconnectedEvent(steamId, id));
            
            _networkBridge.UnregisterIdsUsingNetcodeId(id);
        }

        private void HandleBridgeSyncMessage(ulong senderId, FastBufferReader reader)
        {
            if (!_gameNetworkManager.IsSessionOwner(senderId))
            {
                Console.LogWarning($"Ignoring network bridge sync message from unauthorized client with id {senderId}");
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

            Console.Log("Network bridge sync. New bridge data: " + _networkBridge);
            _networkEventBus.Publish(new BridgeSyncEvent());
        }

        private void HandleMemberConnectedMessage(ulong senderId, FastBufferReader reader)
        {
            if (!_gameNetworkManager.IsSessionOwner(senderId))
            {
                Console.LogWarning($"Ignoring member connected message from unauthorized client with id {senderId}");
                return;
            }
            
            if (reader.ReadKVP(out ulong netcodeId, out ulong steamId))
            {
                _networkBridge.RegisterIds(steamId, netcodeId);
                _networkEventBus.Publish(new MemberConnectedEvent(steamId, netcodeId));
            }
        }
        
        private void HandleMemberDisconnectedMessage(ulong senderId, FastBufferReader reader)
        {
            if (!_gameNetworkManager.IsSessionOwner(senderId))
            {
                Console.LogWarning($"Ignoring member disconnected message from unauthorized client with id {senderId}");
                return;
            }
            
            if (reader.ReadKVP(out ulong netcodeId, out ulong steamId))
            {
                _networkBridge.UnregisterIdsUsingNetcodeId(netcodeId);
                _networkEventBus.Publish(new MemberDisconnectedEvent(steamId, netcodeId));
            }
        }

        private void UnregisterHandlersGlobal()
        {
            _steamNetworkManager.OnLobbyEntered -= OnLobbyEnteredHandler;
            _gameNetworkManager.OnClientDisconnected -= OnClientDisconnectedHandler;
            _gameNetworkManager.OnMemberConnected -= OnMemberConnected;
            _gameNetworkManager.OnMemberDisconnected -= OnMemberDisonnected;
        }

        private void UnregisterHandlersClient()
        {
            CustomMessager.UnregisterNamedMessageHandler(Messages.BRIDGE_SYNC);
            CustomMessager.UnregisterNamedMessageHandler(Messages.MEMBER_CONNECTED);
            CustomMessager.UnregisterNamedMessageHandler(Messages.MEMBER_DISCONNECTED);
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