using UnityEngine;
using Unity.Netcode;
using Infrastructure.Events;

namespace Infrastructure.Networking
{
    public class NetworkingBootstrap
    {
        public (NetworkService, NetworkEventBus) Initialize()
        {
            SetupNetworkManagerFromPrefab();

            var steamNetworkManager = SetupSteamNetworkManager();
            var gameNetworkManager = SetupGameNetworkManager();
            var networkBridge = SetupNetworkBridge();
            var networkEventBus = SetupNetworkEventBus();
            var networkService = SetupNetworkService(steamNetworkManager, gameNetworkManager, networkBridge, networkEventBus);

            return (networkService, networkEventBus);
        }

        private void SetupNetworkManagerFromPrefab()
        {
            var prefab = Resources.Load<GameObject>("Prefabs/Networking/NetworkManagerPrefab");

            if (prefab != null)
            {
                var instance = Object.Instantiate(prefab);
                instance.name = "NetworkManager";
                Object.DontDestroyOnLoad(instance);

                Debug.Log($"NetworkManager initialized: {NetworkManager.Singleton != null}");
            }
            else
            {
                Debug.LogError("NetworkManager prefab not found in Resources!");
            }
        }

        private SteamNetworkManager SetupSteamNetworkManager()
        {
            var steamNetworkManager = new SteamNetworkManager();
            steamNetworkManager.Initialize();
            return steamNetworkManager;
        }

        private GameNetworkManager SetupGameNetworkManager()
        {
            var gameNetworkManager = new GameNetworkManager();
            gameNetworkManager.Initialize();
            return gameNetworkManager;
        }

        private NetworkBridge SetupNetworkBridge()
        {
            return new NetworkBridge();
        }

        private NetworkEventBus SetupNetworkEventBus()
        {
            return new NetworkEventBus();
        }

        private NetworkService SetupNetworkService(SteamNetworkManager steamNetworkManager, 
            GameNetworkManager gameNetworkManager, NetworkBridge networkBridge, NetworkEventBus networkEventBus)
        {
            return new NetworkService(steamNetworkManager, gameNetworkManager, networkBridge, networkEventBus);
        }

    }
}
