using Infrastructure.Di;
using Infrastructure.Factories;
using UnityEngine;
using VContainer;

namespace Infrastructure.App
{
    public class AppEntrypoint
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void Initialize()
        {
            var diContainer = SetupDiContainer();
            SetupNetworkPrefabFactories(diContainer);
            SetupAppCore(diContainer);
        }

        private static IObjectResolver SetupDiContainer()
        {
            return new DiContainerBootstrap()
                .Intiialize();
        }

        private static void SetupNetworkPrefabFactories(IObjectResolver container)
        {
            new NetworkFactoriesBootstrap()
                .Initialize(container);
        }

        private static void SetupAppCore(IObjectResolver diContainer)
        {
            new App(diContainer)
                .Initialize();
        }
    }
}
