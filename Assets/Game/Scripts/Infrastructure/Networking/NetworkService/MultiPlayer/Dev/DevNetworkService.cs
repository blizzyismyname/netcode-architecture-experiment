using Cysharp.Threading.Tasks;
using Infrastructure.Events;
using UnityEngine;
using VContainer.Unity;

namespace Infrastructure.Networking
{
    public class DevNetworkService : IInitializable, INetworkService
    {
        private readonly DevGameNetworkManager _gameNetworkManager;
        private readonly NetworkEventBus _networkEventBus;

        public DevNetworkService(DevGameNetworkManager gameNetworkManager, NetworkEventBus networkEventBus)
        {
            _gameNetworkManager = gameNetworkManager;
            _networkEventBus = networkEventBus;
        }

        public void Initialize()
        {
            RegisterHandlers();
        }

        public UniTaskVoid StartClientAsync()
        {
            Utils.Result result = _gameNetworkManager.StartClient();

            if (result.Failed)
            {
                _networkEventBus.Publish(new NetworkErrorEvent(result));
                return new UniTaskVoid();
            }

            _networkEventBus.Publish(new ClientStartedEvent());
            return new UniTaskVoid();
        }

        public UniTaskVoid StartHostAsync()
        {
            Utils.Result result = _gameNetworkManager.StartHost();

            if (result.Failed)
            {
                _networkEventBus.Publish(new NetworkErrorEvent(result));
                return new UniTaskVoid();
            }

            _networkEventBus.Publish(new HostStartedEvent());
            return new UniTaskVoid();
        }

        public void KickMember(ulong netcodeId)
        {
            throw new System.NotImplementedException();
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
        }

        private void ShutdownHost()
        {
            _gameNetworkManager.ShutdownHost();
        }

        #region Handlers and registration

        private void RegisterHandlers()
        {
            _gameNetworkManager.OnClientDisconnected += OnClientDisconnectedHandler;

            _gameNetworkManager.OnMemberConnected += OnMemberConnected;
            _gameNetworkManager.OnMemberDisconnected += OnMemberDisonnected;

            _gameNetworkManager.OnRemoteHostShutdown += OnRemoteHostShutdownHandler;
        }

        private void OnClientDisconnectedHandler(string reason)
        {
            _networkEventBus.Publish(new NetworkErrorEvent(Utils.Result.Fail(reason)));
        }

        private void OnMemberConnected(ulong id)
        {
            Debug.Log($"Member with netcodeId {id} connected");
            _networkEventBus.Publish(new MemberConnectedEvent(0, id));
        }

        private void OnMemberDisonnected(ulong id)
        {
            Debug.Log($"Member with netcodeId {id} disconnected");
            _networkEventBus.Publish(new MemberDisconnectedEvent(0, id));
        }

        private void OnRemoteHostShutdownHandler()
        {
            ShutdownClient();
            _networkEventBus.Publish(new RemoteHostShutdownEvent());
        }

        #endregion

        public ulong GetNetcodeId(ulong steamId)
        {
#if DEVELOPMENT_BUILD || UNITY_EDITOR
            Debug.LogWarning("SteamIds are not supported in dev network service version");
#endif
            return default(ulong);
        }

        public ulong GetSteamId(ulong netcodeId)
        {
#if DEVELOPMENT_BUILD || UNITY_EDITOR
            Debug.LogWarning("SteamIds are not supported in dev network service version");
#endif
            return default(ulong);
        }

        public void Dispose()
        {
            Shutdown();
        }
    }
}