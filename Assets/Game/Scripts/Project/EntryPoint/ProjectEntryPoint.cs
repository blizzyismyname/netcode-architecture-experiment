using UnityEngine;
using VContainer;

namespace Project.EntryPoint
{
    public class ProjectEntryPoint
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void Initialize()
        {
            var diContainer = SetupDiContainer();
            SetupNetworkPrefabFactories(diContainer);
            SetupAppCore(diContainer);

#if UNITY_EDITOR || DEVELOPMENT_BUILD
            UnityEngine.Application.targetFrameRate = 60;
#endif
        }

        private static IObjectResolver SetupDiContainer()
        {
            return new DiContainerBootstrap()
                .Initialize();
        }

        private static void SetupNetworkPrefabFactories(IObjectResolver container)
        {
            new NetworkFactoriesBootstrap()
                .Initialize(container);
        }

        private static void SetupAppCore(IObjectResolver diContainer)
        {
            new ProjectContext(diContainer)
                .Initialize();
        }
    }
}
