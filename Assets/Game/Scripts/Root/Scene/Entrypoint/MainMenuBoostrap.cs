using Game.Factories;
using Game.Systems;
using UnityEngine;
using VContainer;
using VContainer.Unity;
using Root.Project;

namespace Root.Scene.Entrypoint
{
    public class MainMenuBootstrap : SceneBootstrap
    {
        [SerializeField] private Transform _uiParent;
        [SerializeField] private UiPrefabsConfig _config;

        protected override void Awake()
        {
            ProjectContext.Instance.ProjectContainer.Inject(this);

            var sceneContainer = SetupSceneContainer(_container);
            var sceneContext = SetupSceneContext(sceneContainer);

            InstantiateUi(sceneContainer);
        }

        protected override IScopedObjectResolver SetupSceneContainer(IObjectResolver projectContainer)
        {
            return projectContainer.CreateScope(builder =>
            {
                RegisterSystems(builder);
            });
        }

        private void RegisterSystems(IContainerBuilder builder)
        {
            builder.RegisterEntryPoint<GameStarter>(Lifetime.Singleton).AsSelf();
        }

        private void InstantiateUi(IScopedObjectResolver container)
        {
            var settingsMenu = new SettingsMenuFactory(container, _config.SettingsMenuPrefab).Create(_uiParent);
            new MainMenuFactory(container, _config.MainMenuPrefab).Create(_uiParent, settingsMenu);
        }
    }
}