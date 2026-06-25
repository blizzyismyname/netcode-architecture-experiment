using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using VContainer;
using Game.Factories;

namespace Root.Project.Entrypoint
{
    public class NetworkFactoriesBootstrap
    {
        private List<NetworkPrefabFactory> _factories = new List<NetworkPrefabFactory>();

        public void Initialize(IObjectResolver container, NetworkManager networkManager)
        {
            var config = Resources.Load<NetworkPrefabsConfig>("Configs/Infrastructure/NetworkPrefabsConfig");

            if (config == null)
            {
                Console.LogError("Could not find Network prefabs config");
                return;
            }

            SetupFactories(container, config, networkManager);
            RegisterFactories(networkManager);
        }

        private void SetupFactories(IObjectResolver container, NetworkPrefabsConfig config, NetworkManager networkManager)
        {
            _factories.Add(new PlayerFactory(container, config.PlayerPrefab, networkManager));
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