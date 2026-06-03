using Cysharp.Threading.Tasks;
using Infrastructure.Events;
using UnityEngine;
using VContainer.Unity;

namespace Infrastructure.Networking
{
    public class SinglePlayerNetworkService : IInitializable, INetworkService
    {
        private readonly NetworkEventBus _networkEventBus;
        private readonly SinglePlayerGameNetworkManager _gameNetworkManager;

        public SinglePlayerNetworkService(NetworkEventBus networkEventBus, SinglePlayerGameNetworkManager gameNetworkManager)
        {
            _networkEventBus = networkEventBus;
            _gameNetworkManager = gameNetworkManager;
        }

        public void Initialize()
        {
            RegisterHandlers();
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

        public UniTaskVoid StartClientAsync()
        {
#if DEVELOPMENT_BUILD || UNITY_EDITOR
            Debug.LogWarning("Client is not supported in singleplayer");
#endif
            return new UniTaskVoid();
        }

        public void KickMember(ulong netcodeId)
        {
            _gameNetworkManager.KickMember(netcodeId);
        }

        public void Shutdown()
        {
            ShutdownHost();
            _networkEventBus.Publish(new ShutdownEvent());
            return;
        }

        private void ShutdownHost()
        {
            _gameNetworkManager.ShutdownHost();
        }

        #region Handlers and registration

        private void RegisterHandlers()
        {
            _gameNetworkManager.OnClientDisconnected += OnClientDisconnectedHandler;
        }

        private void OnClientDisconnectedHandler(string reason)
        {
            _networkEventBus.Publish(new NetworkErrorEvent(Utils.Result.Fail(reason)));
        }

        #endregion

        public ulong GetNetcodeId(ulong steamId)
        {
#if DEVELOPMENT_BUILD || UNITY_EDITOR
            Debug.LogWarning("SteamIds are not supported in singleplayer mode");
#endif
            return default(ulong);
        }

        public ulong GetSteamId(ulong netcodeId)
        {
#if DEVELOPMENT_BUILD || UNITY_EDITOR
            Debug.LogWarning("SteamIds are not supported in singleplayer mode");
#endif
            return default(ulong);
        }

        public void Dispose()
        {
            Shutdown();
        }
    }
}