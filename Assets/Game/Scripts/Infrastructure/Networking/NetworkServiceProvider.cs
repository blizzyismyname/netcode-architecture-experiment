using Unity.Netcode;
using Unity.Netcode.Transports.SinglePlayer;
using Unity.Netcode.Transports.UTP;

#if !DEVELOPMENT_BUILD && !UNITY_EDITOR
using Netcode.Transports.Facepunch;
#endif

namespace Infrastructure.Networking
{
    public class NetworkServiceProvider
    {
        private readonly SinglePlayerTransport _singlePlayerTransport;
#if DEVELOPMENT_BUILD || UNITY_EDITOR
        private readonly UnityTransport _unityTransport;
#else
        private readonly FacepunchTransport _facepunchTransport;
#endif
        private readonly NetworkServiceFactory _networkServiceFactory;

        public INetworkService NetworkService { get; private set; }
        public NetworkingMode NetworkingMode { get; private set; }

        public NetworkServiceProvider(
            NetworkServiceFactory networkServiceFactory,
            SinglePlayerTransport singlePlayerTransport,
#if DEVELOPMENT_BUILD || UNITY_EDITOR
            UnityTransport unityTransport
#else
            FacepunchTransport facepunchTransport
#endif
            )
        {
            _networkServiceFactory = networkServiceFactory;
            _singlePlayerTransport = singlePlayerTransport;

#if DEVELOPMENT_BUILD || UNITY_EDITOR
            _unityTransport = unityTransport;
#else
            _facepunchTransport = facepunchTransport
#endif
        }

        public void ChangeNetworkService(NetworkingMode networkingMode)
        {
            NetworkService?.Dispose();

            SwitchTransport(networkingMode);
            NetworkingMode = networkingMode;

            NetworkService = _networkServiceFactory.Create(networkingMode);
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