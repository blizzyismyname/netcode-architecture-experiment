using System.Collections.Generic;
using Game.Events;
using Unity.Netcode;
using UnityEngine;
using VContainer;
using Game.Factories;

namespace Root.Scene.Entrypoint
{
    public class NetworkFactoriesBootstrap
    {
        private readonly IObjectResolver _container;
        private readonly NetworkManager _networkManager;
        
        private List<NetworkPrefabFactory> _factories = new();

        public NetworkFactoriesBootstrap(IObjectResolver container, NetworkManager networkManager)
        {
            _container = container;
            _networkManager = networkManager;
        }

        public void Initialize()
        {
            var config = Resources.Load<NetworkPrefabsConfig>("Configs/Infrastructure/NetworkPrefabsConfig");

            if (config == null)
            {
                Console.LogError("Could not find network prefabs config");
                return;
            }

            SetupFactories(_container, config);
            RegisterFactories(_networkManager);
        }

        private void SetupFactories(IObjectResolver container, NetworkPrefabsConfig config)
        {
            var playerFactory = new PlayerFactory(container, config.PlayerPrefab, 
                container.Resolve<NetworkManager>(), container.Resolve<GameEventBus>());
            _factories.Add(playerFactory);
        }

        private void RegisterFactories(NetworkManager networkManager)
        {
            var prefabHandler = networkManager.PrefabHandler;

            foreach (var factory in _factories)
            {
                prefabHandler.AddHandler(factory.Prefab, factory);
            }
        }
    }
}