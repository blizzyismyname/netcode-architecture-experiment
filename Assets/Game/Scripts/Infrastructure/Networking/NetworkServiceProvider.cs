using Infrastructure.Events;
using Unity.Netcode;
using Unity.Netcode.Transports.SinglePlayer;
using Unity.Netcode.Transports.UTP;

namespace Infrastructure.Networking
{
    /// <summary>
    /// Orchestrates network session initialization by dynamically switching transport layers
    /// and creating the appropriate <see cref="INetworkService"/> based on the selected <see cref="NetworkingMode"/>.
    /// Handles differentiation between single-player, local multiplayer (Unity Transport), 
    /// and Steam multiplayer (Facepunch Transport) depending on the build configuration.
    /// </summary>
    public class NetworkServiceProvider
    {
        private readonly NetworkManager _networkManager;
        private readonly NetworkEventBus _eventBus;
        private readonly SinglePlayerTransport _singlePlayerTransport;
#if DEVELOPMENT_BUILD || UNITY_EDITOR || NON_STEAM_BUILD
        private readonly UnityTransport _unityTransport;
#else
        private readonly FacepunchTransport _facepunchTransport;
#endif
        private readonly NetworkServiceFactory _networkServiceFactory;

        /// <summary>
        /// Gets the currently active network service instance.
        /// </summary>
        public INetworkService NetworkService { get; private set; }

        /// <summary>
        /// Gets the networking mode that is currently active.
        /// </summary>
        public NetworkingMode NetworkingMode { get; private set; }

        internal NetworkServiceProvider(
            NetworkManager networkManager,
            NetworkEventBus eventBus,
            NetworkServiceFactory networkServiceFactory,
            SinglePlayerTransport singlePlayerTransport,
#if DEVELOPMENT_BUILD || UNITY_EDITOR || NON_STEAM_BUILD
            UnityTransport unityTransport
#else
            FacepunchTransport facepunchTransport
#endif
            )
        {
            _networkManager = networkManager;
            _eventBus = eventBus;
            _networkServiceFactory = networkServiceFactory;
            _singlePlayerTransport = singlePlayerTransport;

#if DEVELOPMENT_BUILD || UNITY_EDITOR || NON_STEAM_BUILD
            _unityTransport = unityTransport;
#else
            _facepunchTransport = facepunchTransport;
#endif
        }

        /// <summary>
        /// Configures the network for hosting a session and starts the host asynchronously.
        /// </summary>
        /// <param name="networkingMode">The desired networking mode (e.g., Singleplayer or Multiplayer).</param>
        public void StartHost(NetworkingMode networkingMode)
        {
            ChangeNetworkService(networkingMode);
            NetworkService.StartHostAsync().Forget();
        }

        /// <summary>
        /// Configures the network for multiplayer and starts the client asynchronously.
        /// </summary>
        public void StartClient()
        {
            ChangeNetworkService(NetworkingMode.Multiplayer);
            NetworkService.StartClientAsync().Forget();
        }

        private void ChangeNetworkService(NetworkingMode networkingMode)
        {
            NetworkService?.Dispose();

            SwitchTransport(networkingMode);

            NetworkService = _networkServiceFactory.Create(networkingMode);
        }

        private void SwitchTransport(NetworkingMode networkingMode)
        {
            switch (networkingMode)
            {
                case NetworkingMode.Singleplayer:
                    _networkManager.NetworkConfig.NetworkTransport = _singlePlayerTransport;
                    break;
                case NetworkingMode.Multiplayer:
#if DEVELOPMENT_BUILD || UNITY_EDITOR || NON_STEAM_BUILD
                    _networkManager.NetworkConfig.NetworkTransport = _unityTransport;
#else
                    _networkManager.NetworkConfig.NetworkTransport = _facepunchTransport;
#endif
                    break;
            }
        }
    }
}