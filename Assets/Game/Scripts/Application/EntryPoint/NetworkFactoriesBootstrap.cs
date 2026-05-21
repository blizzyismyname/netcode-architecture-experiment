using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using VContainer;
using Game.Factories;

namespace Application.EntryPoint
{
    public class NetworkFactoriesBootstrap
    {
        private List<NetworkPrefabFactory> _factories = new List<NetworkPrefabFactory>();

        public void Initialize(IObjectResolver container, NetworkManager networkManager)
        {
            var config = Resources.Load<NetworkPrefabsConfig>("Configs/Infrastructure/NetworkPrefabsConfig");

            if (config == null)
            {
#if DEVELOPMENT_BUILD || UNITY_EDITOR
                Debug.LogError("Could not find Network prefabs config");
#endif
                return;
            }

            SetupFactories(container, config);
            RegisterFactories(networkManager);
        }

        private void SetupFactories(IObjectResolver container, NetworkPrefabsConfig config)
        {
            _factories.Add(new PlayerFactory(container, config.PlayerPrefab));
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