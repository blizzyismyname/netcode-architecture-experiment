using Infrastructure.EventBus;
using Unity.Netcode;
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
                    return CreateMultiplayer();
                case NetworkingMode.Singleplayer:
                    return CreateSinglePlayer();
                default:
                    return null;
            }
        }

        private INetworkService CreateSinglePlayer()
        {
            var networkBus = _container.Resolve<NetworkEventBus>();
            var networkManager = _container.Resolve<NetworkManager>();

            var singleplayerGameNetworkManager = new SinglePlayerGameNetworkManager(networkManager);
            singleplayerGameNetworkManager.Initialize();

            return new SinglePlayerNetworkService(networkBus, singleplayerGameNetworkManager);
        }

#if DEVELOPMENT_BUILD || UNITY_EDITOR || NON_STEAM_BUILD
        private INetworkService CreateMultiplayer()
        {
            var networkBus = _container.Resolve<NetworkEventBus>();
            var networkManager = _container.Resolve<NetworkManager>();

            var gameNetworkService = new DevGameNetworkManager(networkManager);
            gameNetworkService.Initialize();

            var devNetworkService = new DevNetworkService(gameNetworkService, networkBus);
            devNetworkService.Initialize();
            return devNetworkService;
        }
#else
        private INetworkService CreateMultiplayer()
        {
            var networkBus = _container.Resolve<NetworkEventBus>();
            var networkManager = _container.Resolve<NetworkManager>();

            var networkBridge = new NetworkBridge();

            var facepunchTransport = _container.Resolve<FacepunchTransport>();

            var gameNetworkService = new GameNetworkManager(networkManager);
            var steamNetworkService = new SteamNetworkManager(facepunchTransport);
            gameNetworkService.Initialize();

            return new ReleaseNetworkService(steamNetworkService, gameNetworkService, networkBridge, networkBus);
        }
#endif
    }
}