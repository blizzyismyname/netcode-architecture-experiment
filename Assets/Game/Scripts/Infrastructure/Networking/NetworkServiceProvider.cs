using Infrastructure.Events;
using Unity.Netcode;
using Unity.Netcode.Transports.SinglePlayer;
using Unity.Netcode.Transports.UTP;
using VContainer.Unity;

#if !DEVELOPMENT_BUILD && !UNITY_EDITOR
using Netcode.Transports.Facepunch;
#endif

namespace Infrastructure.Networking
{
    public class NetworkServiceProvider : IInitializable
    {
        private readonly NetworkEventBus _eventBus;
        private readonly SinglePlayerTransport _singlePlayerTransport;
#if DEVELOPMENT_BUILD || UNITY_EDITOR
        private readonly UnityTransport _unityTransport;
#else
        private readonly FacepunchTransport _facepunchTransport;
#endif
        private readonly NetworkServiceFactory _networkServiceFactory;

        private INetworkService _networkService;

        public NetworkServiceProvider(
            NetworkEventBus eventBus,
            NetworkServiceFactory networkServiceFactory,
            SinglePlayerTransport singlePlayerTransport,
#if DEVELOPMENT_BUILD || UNITY_EDITOR
            UnityTransport unityTransport
#else
            FacepunchTransport facepunchTransport
#endif
            )
        {
            _eventBus = eventBus;
            _networkServiceFactory = networkServiceFactory;
            _singlePlayerTransport = singlePlayerTransport;

#if DEVELOPMENT_BUILD || UNITY_EDITOR
            _unityTransport = unityTransport;
#else
            _facepunchTransport = facepunchTransport
#endif
        }

        public void Initialize()
        {
            _eventBus.Subscribe<StartHostRequestEvent>(HandleStartHostRequestEvent);
            _eventBus.Subscribe<StartClientRequestEvent>(HandleStartClientRequestEvent);
        }

        private void HandleStartHostRequestEvent(StartHostRequestEvent ctx)
        {
            ChangeNetworkService(ctx.NetworkingMode);
            _networkService.StartHostAsync().Forget();
        }

        private void HandleStartClientRequestEvent(StartClientRequestEvent _)
        {
            ChangeNetworkService(NetworkingMode.Multiplayer);
            _networkService.StartClientAsync().Forget();
        }

        private void ChangeNetworkService(NetworkingMode networkingMode)
        {
            _networkService?.Dispose();

            SwitchTransport(networkingMode);

            _networkService = _networkServiceFactory.Create(networkingMode);
        }

        private void SwitchTransport(NetworkingMode networkingMode)
        {
            switch (networkingMode)
            {
                case NetworkingMode.Singleplayer:
                    NetworkManager.Singleton.NetworkConfig.NetworkTransport = _singlePlayerTransport;
                    break;
                case NetworkingMode.Multiplayer:
#if DEVELOPMENT_BUILD || UNITY_EDITOR
                    NetworkManager.Singleton.NetworkConfig.NetworkTransport = _unityTransport;
#else
                    NetworkManager.Singleton.NetworkConfig.NetworkTransport = _facepunchTransport;
#endif
                    break;
            }
        }
    }
}