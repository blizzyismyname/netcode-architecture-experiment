using VContainer;
using Infrastructure.Events;
using Infrastructure.Networking;
using Infrastructure.Settings;
using Infrastructure.Input;
using VContainer.Unity;
using Unity.Netcode;
using UnityEngine;
using Netcode.Transports.Facepunch;

namespace Infrastructure.Di
{
    public class DiContainerBootstrap
    {
        public IObjectResolver Initialize()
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
            if (!InstantiateNetworkManager(out var transport))
                return;

            builder.RegisterInstance(transport).As<FacepunchTransport>();
            builder.Register<NetworkEventBus>(Lifetime.Singleton).AsSelf();
            builder.Register<NetworkBridge>(Lifetime.Singleton).AsSelf();

            builder.RegisterEntryPoint<GameNetworkManager>(Lifetime.Singleton).AsSelf();
            builder.RegisterEntryPoint<SteamNetworkManager>(Lifetime.Singleton).AsSelf();
            builder.RegisterEntryPoint<NetworkService>(Lifetime.Singleton).AsSelf();
        }

        private bool InstantiateNetworkManager(out FacepunchTransport transport)
        {
            transport = null;
            var prefab = Resources.Load<GameObject>("Prefabs/Networking/NetworkManagerPrefab");

            if (prefab != null)
            {
                var instance = Object.Instantiate(prefab);
                instance.name = "NetworkManager";
                Object.DontDestroyOnLoad(instance);
                
                if (!instance.TryGetComponent<NetworkManager>(out var _))
                {
#if DEVELOPMENT_BUILD || UNITY_EDITOR
                    Debug.Log($"NetworkManager prefab does not contain NetworkManager component");
#endif
                    return false;
                }
                
                if (!instance.TryGetComponent<FacepunchTransport>(out var transportComponent))
                {
#if DEVELOPMENT_BUILD || UNITY_EDITOR
                    Debug.Log($"NetworkManager prefab does not contain FacepunchTransport component");
#endif
                    return false;
                }

                Debug.Log($"NetworkManager initialized: {NetworkManager.Singleton != null}");

                transport = transportComponent;
                return true;
            }
            else
            {
#if DEVELOPMENT_BUILD || UNITY_EDITOR
                Debug.LogError("NetworkManager prefab not found in Resources!");
#endif
                return false;
            }
        }

        public void ResolveNonLazy(IObjectResolver container)
        {
            container.Resolve<NetworkService>();
        }
    }
}