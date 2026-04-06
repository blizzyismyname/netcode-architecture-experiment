using Infrastructure.Di;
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
            SetupAppCore(diContainer);
        }

        private static IObjectResolver SetupDiContainer()
        {
            return new DiContainerBootstrap()
                .Intiialize();
        }

        private static void SetupAppCore(IObjectResolver diContainer)
        {
            new App(diContainer)
                .Initialize();
        }
    }
}
