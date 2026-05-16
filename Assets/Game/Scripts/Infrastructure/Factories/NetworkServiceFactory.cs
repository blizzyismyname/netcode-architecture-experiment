using Infrastructure.Events;
using VContainer;

#if !DEVELOPMENT_BUILD && !UNITY_EDITOR
using Netcode.Transports.Facepunch;
#endif

namespace Infrastructure.Networking
{
    public class NetworkServiceFactory
    {
        private readonly IObjectResolver _container;

        public NetworkServiceFactory(IObjectResolver container)
        {
            _container = container;
        }

        public INetworkService Create(NetworkingMode networkingMode)
        {
            switch (networkingMode)
            {
                case NetworkingMode.Multiplayer:
                    return CreateMultiPlayer();
                case NetworkingMode.Singleplayer:
                    return CreateSinglePlayer();
                default:
                    return null;
            }
        }

        private INetworkService CreateSinglePlayer()
        {
            var networkBus = _container.Resolve<NetworkEventBus>();

            var singleplayerGameNetworkManager = new SinglePlayerGameNetworkManager();

            return new SinglePlayerNetworkService(networkBus, singleplayerGameNetworkManager);
        }

#if DEVELOPMENT_BUILD || UNITY_EDITOR
        private INetworkService CreateMultiPlayer()
        {
            var networkBus = _container.Resolve<NetworkEventBus>();

            var gameNetworkService = new DevGameNetworkManager();
            gameNetworkService.Initialize();

            return new DevNetworkService(gameNetworkService, networkBus);
        }
#else
        private INetworkService CreateMultiPlayer()
        {
            var networkBus = _container.Resolve<NetworkEventBus>();

            var networkBridge = new NetworkBridge();

            var facepunchTransport = _container.Resolve<FacepunchTransport>();

            var gameNetworkService = new GameNetworkManager(facepunchTransport);
            var steamNetworkService = new SteamNetworkManager();
            gameNetworkService.Initialize();

            return new NetworkService(steamNetworkService, gameNetworkService, networkBridge, networkBus);
        }
#endif
    }
}