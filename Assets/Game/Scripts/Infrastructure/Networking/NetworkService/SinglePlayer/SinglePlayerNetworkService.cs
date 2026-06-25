using Cysharp.Threading.Tasks;
using Infrastructure.Events;
using VContainer.Unity;

namespace Infrastructure.Networking
{
    internal class SinglePlayerNetworkService : IInitializable, INetworkService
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
            Console.LogWarning("Client is not supported in singleplayer");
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
            Console.LogWarning("SteamIds are not supported in singleplayer mode");
            return default(ulong);
        }

        public ulong GetSteamId(ulong netcodeId)
        {
            Console.LogWarning("SteamIds are not supported in singleplayer mode");
            return default(ulong);
        }

        public void Dispose()
        {
            Shutdown();
        }
    }
}