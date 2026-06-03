using Project;
using Game.Factories;
using UnityEngine;
using VContainer;

namespace Game.Systems
{
    public class MainMenuBootstrap : SceneBootstrap
    {
        [SerializeField] private Transform _uiParent;
        [SerializeField] private UiPrefabsConfig _config;

        protected override void Awake()
        {
            ProjectContext.Instance.ProjectContainer.Inject(this);

            var sceneContainer = SetupSceneContainer(_container);

            InstantiateUi(sceneContainer);

            SetupSceneContext(sceneContainer);
        }

        protected override IScopedObjectResolver SetupSceneContainer(IObjectResolver projectContainer)
        {
            IScopedObjectResolver sceneContainer = projectContainer.CreateScope(builder =>
            {
                RegisterSystems(builder);
            });

            return sceneContainer;
        }

        private void RegisterSystems(IContainerBuilder builder)
        {
            builder.Register<NetworkFacade>(Lifetime.Singleton).AsSelf();
        }

        private void InstantiateUi(IScopedObjectResolver container)
        {
            new MainMenuFactory(container, _config.MainMenuPrefab).Create(_uiParent);
        }
    }
}