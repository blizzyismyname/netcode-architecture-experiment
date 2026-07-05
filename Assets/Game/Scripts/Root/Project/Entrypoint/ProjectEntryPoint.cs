using UnityEngine;
using VContainer;

namespace Root.Project.Entrypoint
{
    public class ProjectEntryPoint
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void Initialize()
        {
            var diContainer = SetupDiContainer();
            SetupAppCore(diContainer);

#if UNITY_EDITOR || DEVELOPMENT_BUILD
            UnityEngine.Application.targetFrameRate = 2000;
#endif
        }

        private static IObjectResolver SetupDiContainer()
        {
            return new DiContainerBootstrap()
                .Initialize();
        }

        private static void SetupAppCore(IObjectResolver diContainer)
        {
            new ProjectContext(diContainer)
                .Initialize();
        }
    }
}
