using Game.Factories;
using Unity.Netcode;
using Game.Systems;
using UnityEngine;
using VContainer;
using VContainer.Unity;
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

            InstantiateUi(sceneContainer);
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
            builder.RegisterEntryPoint<PlayerConnectionHandler>(Lifetime.Singleton).WithParameter(_networkPrefabsConfig).AsSelf();
        }

        private void InstantiateUi(IScopedObjectResolver container)
        {
        }

        private void SpawnPlayer()
        {
            NetworkObject.InstantiateAndSpawn(_networkPrefabsConfig.PlayerPrefab, NetworkManager.Singleton);
        }
    }
}