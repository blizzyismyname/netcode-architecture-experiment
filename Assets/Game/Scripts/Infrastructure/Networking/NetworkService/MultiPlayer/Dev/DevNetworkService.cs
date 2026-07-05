using System;
using Cysharp.Threading.Tasks;
using Infrastructure.EventBus;
using Unity.Netcode;

namespace Infrastructure.Networking
{
    internal class DevNetworkService : INetworkService
    {
        private readonly GameNetworkManager _gameNetworkManager;
        private readonly NetworkEventBus _networkEventBus;

        public DevNetworkService(GameNetworkManager gameNetworkManager, NetworkEventBus networkEventBus)
        {
            _gameNetworkManager = gameNetworkManager;
            _networkEventBus = networkEventBus;
        }

        public void Initialize()
        {
            RegisterHandlersGlobal();
        }

        public UniTaskVoid StartHostAsync()
        {
            var placeholderConnectionData = BitConverter.GetBytes(0ul);
            
            Utils.Result result = _gameNetworkManager.StartHost(placeholderConnectionData);

            if (result.Failed)
            {
                _networkEventBus.Publish(new NetworkErrorEvent(result));
                return new UniTaskVoid();
            }

            _networkEventBus.Publish(new HostStartedEvent());
            return new UniTaskVoid();
        }

        public UniTaskVoid StartClientAsync()
        {
            var placeholderConnectionData = BitConverter.GetBytes(0ul);
            
            Utils.Result result = _gameNetworkManager.StartClient(placeholderConnectionData);

            if (result.Failed)
            {
                _networkEventBus.Publish(new NetworkErrorEvent(result));
                return new UniTaskVoid();
            }
            
            RegisterHandlersClient();

            _networkEventBus.Publish(new ClientStartedEvent());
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
        }

        private void ShutdownHost()
        {
            _gameNetworkManager.ShutdownHost();
        }

        #region Handlers and registration

        private void RegisterHandlersGlobal()
        {
            _gameNetworkManager.OnClientDisconnected += OnClientDisconnectedHandler;
            _gameNetworkManager.OnMemberConnected += OnMemberConnected;
            _gameNetworkManager.OnMemberDisconnected += OnMemberDisconnected;
        }

        private void RegisterHandlersClient()
        {
            CustomMessager.RegisterNamedMessageHandler(Messages.MEMBER_CONNECTED, HandleMemberConnectedMessage);
            CustomMessager.RegisterNamedMessageHandler(Messages.MEMBER_DISCONNECTED, HandleMemberDisconnectedMessage);
        }

        private void OnClientDisconnectedHandler(string reason)
        {
            _networkEventBus.Publish(new NetworkErrorEvent(Utils.Result.Fail(reason)));
        }
        
        private void OnMemberConnected(ulong id)
        {
            NetworkBridgeSyncUtils.SyncChange(Messages.MEMBER_CONNECTED, id, 0);
            
            _networkEventBus.Publish(new MemberConnectedEvent(0, id));
        }
        
        private void OnMemberDisconnected(ulong id)
        {
            NetworkBridgeSyncUtils.SyncChange(Messages.MEMBER_DISCONNECTED, id, 0);
            
            _networkEventBus.Publish(new MemberDisconnectedEvent(0, id));
        }
        
        private void HandleMemberConnectedMessage(ulong senderId, FastBufferReader reader)
        {
            if (reader.ReadKVP(out ulong netcodeId, out ulong steamId))
            {
                Console.Log("Member connected with id: " + netcodeId);
                _networkEventBus.Publish(new MemberConnectedEvent(steamId, netcodeId));
            }
        }
        
        private void HandleMemberDisconnectedMessage(ulong senderId, FastBufferReader reader)
        {
            if (reader.ReadKVP(out ulong netcodeId, out ulong steamId))
            {
                Console.Log("Member disconnected with id: " + netcodeId);
                _networkEventBus.Publish(new MemberDisconnectedEvent(steamId, netcodeId));
            }
        }

        private void UnregisterHandlersGlobal()
        {
            _gameNetworkManager.OnClientDisconnected -= OnClientDisconnectedHandler;
            _gameNetworkManager.OnMemberConnected -= OnMemberConnected;
            _gameNetworkManager.OnMemberDisconnected -= OnMemberDisconnected;
        }

        private void UnregisterHandlersClient()
        {
            CustomMessager.UnregisterNamedMessageHandler(Messages.MEMBER_CONNECTED);
            CustomMessager.UnregisterNamedMessageHandler(Messages.MEMBER_DISCONNECTED);
        }

        #endregion

        public ulong GetNetcodeId(ulong steamId)
        {
            Console.LogWarning(
                $"Attempted to resolve Netcode ID for Steam ID {steamId}, but Steam integration is disabled in the current environment. Falling back to default ID (0).");
            return 0;
        }

        public ulong GetSteamId(ulong netcodeId)
        {
            Console.LogWarning(
                $"Attempted to resolve Steam ID for Netcode ID {netcodeId}, but Steam integration is disabled in the current environment. Falling back to default ID (0).");
            return 0;
        }

        public void Dispose()
        {
            Shutdown();
        }
    }
}