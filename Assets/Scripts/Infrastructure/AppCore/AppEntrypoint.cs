using Infrastructure.Di;
using Infrastructure.Events;
using Infrastructure.Networking;
using UnityEngine;
using VContainer;

namespace Infrastructure.App
{
    public class AppEntrypoint
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void Initialize()
        {
            var truple = SetupNetworkingLayer();
            var diContainer = SetupDiContainer(truple.Item1, truple.Item2);
            SetupAppCore(diContainer);
        }

        private static (NetworkService, NetworkEventBus) SetupNetworkingLayer()
        {
            return new NetworkingBootstrap()
                .Initialize();
        }

        private static IObjectResolver SetupDiContainer(NetworkService networkService, NetworkEventBus networkEventBus)
        {
            return new DiContainerBootstrap()
                .Intiialize(networkEventBus, networkService);
        }

        private static void SetupAppCore(IObjectResolver diContainer)
        {
            new App(diContainer)
                .Initialize();
        }
    }
}
