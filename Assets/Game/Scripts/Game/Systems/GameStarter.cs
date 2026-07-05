using Infrastructure.EventBus;
using Infrastructure.GameServices;
using Infrastructure.Networking;
using VContainer.Unity;

namespace Game.Systems
{
    public class GameStarter : IInitializable
    {
        private readonly NetworkServiceProvider _networkServiceProvider;
        private readonly SceneChanger _sceneChanger;
        private readonly NetworkEventBus _networkEventBus;

        public GameStarter(NetworkServiceProvider networkServiceProvider, SceneChanger sceneChanger, NetworkEventBus networkEventBus)
        {
            _networkServiceProvider = networkServiceProvider;
            _sceneChanger = sceneChanger;
            _networkEventBus = networkEventBus;
        }

        public void Initialize()
        {
            RegisterHandlers();
        }

        public void StartAsHost()
        {
            _networkServiceProvider.StartHost(NetworkingMode.Multiplayer);
        }

        public void StartAsSingleplayer()
        {
            _networkServiceProvider.StartHost(NetworkingMode.Singleplayer);
        }

        public void StartAsClient()
        {
            _networkServiceProvider.StartClient();
        }

        private void RegisterHandlers()
        {
            _networkEventBus.Subscribe<HostStartedEvent>(HandleHostStartedEvent);
        }

        private void HandleHostStartedEvent(HostStartedEvent _)
        {
            _sceneChanger.ChangeScene("Game");
        }
    }
}