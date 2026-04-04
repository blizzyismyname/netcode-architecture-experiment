using VContainer;
using Infrastructure.Events;
using Infrastructure.Networking;

namespace Infrastructure.Di
{
    public class DiContainerBootstrap
    {
        public IObjectResolver Intiialize(NetworkEventBus networkEventBus, NetworkService networkService)
        {
            var builder = new ContainerBuilder();

            builder.RegisterInstance(networkEventBus);
            builder.RegisterInstance(networkService);

            return builder.Build();
        }
    }
}