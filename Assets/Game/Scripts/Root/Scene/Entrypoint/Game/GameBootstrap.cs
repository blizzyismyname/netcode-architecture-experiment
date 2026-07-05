using Game.Events;
using Game.Factories;
using Game.Presenters;
using Unity.Netcode;
using Game.Systems;
using Game.Ui;
using UnityEngine;
using VContainer;
using Root.Project;

namespace Root.Scene.Entrypoint
{
    public class GameBootstrap : SceneBootstrap
    {
        [SerializeField] private Transform _uiParent;
        [SerializeField] private UiPrefabsConfig _uiPrefabsConfig;
        [SerializeField] private NetworkPrefabsConfig _networkPrefabsConfig;

        protected override void Awake()
        {
            ProjectContext.Instance.ProjectContainer.Inject(this);

            var sceneContainer = SetupSceneContainer(_container);
            var sceneContext = SetupSceneContext(sceneContainer);

            SetupSystems(sceneContainer);
            
            SetupUi(sceneContainer);
            SpawnPlayer();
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
            builder.Register<NetworkFactoriesBootstrap>(Lifetime.Singleton).AsSelf();
            builder.Register<GameEventBus>(Lifetime.Singleton).AsSelf();
        }

        private void SetupSystems(IObjectResolver container)
        {
            container.Resolve<NetworkFactoriesBootstrap>().Initialize();
            
            var playerConnectionHandler = CreateSystem<PlayerConnectionHandler>("PlayerConnectionHandler");
            container.Inject(playerConnectionHandler);
            playerConnectionHandler.Construct(_networkPrefabsConfig);
            playerConnectionHandler.Initialize();
        }

        private void SetupUi(IScopedObjectResolver container)
        {
            var settingsMenu = new UiFactory<SettingsMenuUi>(container).Create(_uiParent, _uiPrefabsConfig.SettingsMenuPrefab, "SettingsMenuUi");
            var escapeMenuUi = new UiFactory<EscapeMenuUi>(container).Create(_uiParent, _uiPrefabsConfig.EscapeMenuPrefab, "EscapeMenuUi");
            var placeholderUi = new UiFactory<PlaceholderUi>(container).Create(_uiParent, _uiPrefabsConfig.PlaceholderPrefab, "PlaceholderUi");
            
            var settingsPresenter = CreateSystem<SettingsMenuPresenter>("SettingsMenuPresenter");
            container.Inject(settingsPresenter);
            settingsPresenter.Construct(settingsMenu);
            settingsPresenter.Initialize();
            
            var escapeMenuPresenter = CreateSystem<EscapeMenuPresenter>("EscapeMenuPresenter");
            container.Inject(escapeMenuPresenter);
            escapeMenuPresenter.Construct(escapeMenuUi);
            escapeMenuPresenter.Initialize();
            
            var placeholderPresenter = CreateSystem<PlaceholderPresenter>("PlaceholderPresenter");
            container.Inject(placeholderPresenter);
            placeholderPresenter.Construct(placeholderUi);
            placeholderPresenter.Initialize();
            
            var coordinator = CreateSystem<GamePresenterCoordinator>("GamePresenterCoordinator");
            coordinator.Construct(escapeMenuPresenter, settingsPresenter, placeholderPresenter);
            coordinator.Initialize();
            
            placeholderPresenter.ShowUi();
            placeholderPresenter.SetFocused();
        }

        private T CreateSystem<T>(string name) where T : MonoBehaviour
        {
            var go = new GameObject(name);
            go.transform.SetParent(_systemsParent);
            return go.AddComponent<T>();
        }
        
        private void SpawnPlayer()
        {
            NetworkObject.InstantiateAndSpawn(_networkPrefabsConfig.PlayerPrefab, NetworkManager.Singleton);
        }
    }
}