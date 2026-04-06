using VContainer;
using Infrastructure.Events;
using Infrastructure.Networking;
using Infrastructure.Settings;
using Infrastructure.Input;
using VContainer.Unity;
using Unity.Netcode;
using UnityEngine;

namespace Infrastructure.Di
{
    public class DiContainerBootstrap
    {
        public IObjectResolver Intiialize()
        {
            var builder = new ContainerBuilder();

            RegisterSettingsService(builder);
            RegisterInput(builder);
            RegisterNetworkLayer(builder);

            var container = builder.Build();
            ResolveNonLazy(container);
            return container;
        }

        private void RegisterSettingsService(ContainerBuilder builder)
        {
            builder.Register<SettingsService>(Lifetime.Singleton).AsSelf();
        }

        private void RegisterInput(ContainerBuilder builder)
        {
            builder.Register<InputActions>(Lifetime.Singleton).AsSelf();

            builder.RegisterEntryPoint<PlayerInput>(Lifetime.Singleton).AsSelf();
        }

        private void RegisterNetworkLayer(ContainerBuilder builder)
        {
            if (!InstantiateNetworkManager())
                return;

            builder.Register<NetworkEventBus>(Lifetime.Singleton).AsSelf();
            builder.Register<NetworkBridge>(Lifetime.Singleton).AsSelf();
            builder.Register<GameNetworkManager>(Lifetime.Singleton).AsSelf();

            builder.RegisterEntryPoint<SteamNetworkManager>(Lifetime.Singleton).AsSelf();
            builder.RegisterEntryPoint<NetworkService>(Lifetime.Singleton).AsSelf();
        }

        private bool InstantiateNetworkManager()
        {
            var prefab = Resources.Load<GameObject>("Prefabs/Networking/NetworkManagerPrefab");

            if (prefab != null)
            {
                var instance = Object.Instantiate(prefab);
                instance.name = "NetworkManager";
                Object.DontDestroyOnLoad(instance);
                
                if (!instance.TryGetComponent<NetworkManager>(out var _))
                {
                    Debug.Log($"NetworkManager prefab initialized does not contain NetworkManager script");
                    return false;
                }

                Debug.Log($"NetworkManager initialized: {NetworkManager.Singleton != null}");
                return true;
            }
            else
            {
                Debug.LogError("NetworkManager prefab not found in Resources!");
                return false;
            }
        }

        public void ResolveNonLazy(IObjectResolver container)
        {
            container.Resolve<NetworkService>();
        }
    }
}