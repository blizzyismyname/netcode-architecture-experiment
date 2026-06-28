using Game.Factories;
using Game.Presenters;
using Game.Systems;
using Game.Ui;
using UnityEngine;
using VContainer;
using VContainer.Unity;
using Root.Project;

namespace Root.Scene.Entrypoint
{
    public class MainMenuBootstrap : SceneBootstrap
    {
        [SerializeField] private Transform _uiParent;
        [SerializeField] private UiPrefabsConfig _uiPrefabsConfig;

        protected override void Awake()
        {
            ProjectContext.Instance.ProjectContainer.Inject(this);

            var sceneContainer = SetupSceneContainer(_container);
            var sceneContext = SetupSceneContext(sceneContainer);

            SetupUi(sceneContainer);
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

        private void SetupUi(IScopedObjectResolver container)
        {
            var settingsMenu = new UiFactory<SettingsMenuUi>(container).Create(_uiParent, _uiPrefabsConfig.SettingsMenuPrefab, "SettingsMenuUi");
            var mainMenu = new UiFactory<MainMenuUi>(container).Create(_uiParent, _uiPrefabsConfig.MainMenuPrefab, "MainMenuUi");
            
            var settingsPresenter = CreateSystem<SettingsMenuPresenter>("SettingsMenuPresenter");
            container.Inject(settingsPresenter);
            settingsPresenter.Construct(settingsMenu);
            settingsPresenter.Initialize();
    
            var mainMenuPresenter = CreateSystem<MainMenuPresenter>("MainMenuPresenter");
            container.Inject(mainMenuPresenter);
            mainMenuPresenter.Construct(mainMenu);
            mainMenuPresenter.Initialize();
    
            var coordinator = CreateSystem<MainMenuPresenterCoordinator>("MainMenuCoordinator");
            coordinator.Construct(mainMenuPresenter, settingsPresenter);
            coordinator.Initialize();
            
            mainMenuPresenter.ShowUi();
            mainMenuPresenter.SetFocused();
        }

        private T CreateSystem<T>(string name) where T : MonoBehaviour
        {
            var go = new GameObject(name);
            go.transform.SetParent(_systemsParent);
            return go.AddComponent<T>();
        }
    }
}