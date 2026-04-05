using VContainer;
using Infrastructure.Events;
using Infrastructure.Networking;
using Infrastructure.Settings;
using Infrastructure.Input;

namespace Infrastructure.Di
{
    public class DiContainerBootstrap
    {
        public IObjectResolver Intiialize(NetworkEventBus networkEventBus, NetworkService networkService, 
            SettingsService settingsService, PlayerInput playerInput)
        {
            var builder = new ContainerBuilder();

            builder.RegisterInstance(networkEventBus).AsSelf();
            builder.RegisterInstance(networkService).AsSelf();
            builder.RegisterInstance(settingsService).AsSelf();
            builder.RegisterInstance(playerInput).AsSelf();

            return builder.Build();
        }
    }
}