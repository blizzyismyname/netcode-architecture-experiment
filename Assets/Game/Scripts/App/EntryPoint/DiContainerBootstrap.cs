using VContainer;
using Infrastructure.Events;
using Infrastructure.Networking;
using Infrastructure.Settings;
using Infrastructure.Input;
using VContainer.Unity;
using Unity.Netcode;
using UnityEngine;
using Unity.Netcode.Transports.UTP;
using Infrastructure.Ui;

namespace Application.EntryPoint
{
    public class DiContainerBootstrap
    {
        public IObjectResolver Initialize()
        {
            var builder = new ContainerBuilder();

            RegisterSettingsService(builder);
            RegisterInput(builder);
            RegisterUi(builder);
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
            builder.RegisterEntryPoint<UiInput>(Lifetime.Singleton).AsSelf();
        }

        private void RegisterUi(ContainerBuilder builder)
        {
            builder.Register<UiEventBus>(Lifetime.Singleton).AsSelf();

            builder.Register<UiController>(Lifetime.Singleton).AsSelf();
        }

#if DEVELOPMENT_BUILD || UNITY_EDITOR
        private void RegisterNetworkLayer(ContainerBuilder builder)
        {
            if (!InstantiateNetworkManager(out var transport))
                return;

            builder.RegisterInstance(transport).AsSelf();
            builder.Register<NetworkEventBus>(Lifetime.Singleton).AsSelf();

            builder.RegisterEntryPoint<DevGameNetworkManager>(Lifetime.Singleton).AsSelf();
            builder.RegisterEntryPoint<DevNetworkService>(Lifetime.Singleton).As<INetworkService>();
        }
#else
        private void RegisterNetworkLayer(ContainerBuilder builder)
        {
            if (!InstantiateNetworkManager(out var transport))
                return;

            builder.RegisterInstance(transport).As<FacepunchTransport>();
            builder.Register<NetworkEventBus>(Lifetime.Singleton).AsSelf();
            builder.Register<NetworkBridge>(Lifetime.Singleton).AsSelf();

            builder.RegisterEntryPoint<GameNetworkManager>(Lifetime.Singleton).AsSelf();
            builder.RegisterEntryPoint<SteamNetworkManager>(Lifetime.Singleton).AsSelf();
            builder.RegisterEntryPoint<NetworkService>(Lifetime.Singleton).As<INetworkService>();
        }
#endif

#if DEVELOPMENT_BUILD || UNITY_EDITOR
        private bool InstantiateNetworkManager(out UnityTransport unityTransport)
        {
            var prefab = Resources.Load<GameObject>("Prefabs/Infrastructure/DevNetworkManagerPrefab");
            unityTransport = null;

            if (prefab != null)
            {
                var instance = Object.Instantiate(prefab);
                instance.name = "NetworkManager";
                Object.DontDestroyOnLoad(instance);

                if (!instance.TryGetComponent<NetworkManager>(out var _))
                {
                    Debug.Log($"NetworkManager prefab does not contain NetworkManager component");
                    return false;
                }
                if (!instance.TryGetComponent<UnityTransport>(out var transport))
                {
                    Debug.Log($"NetworkManager prefab does not contain UnityTransport component");
                    return false;
                }

                unityTransport = transport;

                Debug.Log($"NetworkManager initialized: {NetworkManager.Singleton != null}");

                return true;
            }
            else
            {
                Debug.LogError("NetworkManager prefab not found in Resources!");
                return false;
            }
        }
#else
        private bool InstantiateNetworkManager(out FacepunchTransport transport)
        {
            transport = null;
            var prefab = Resources.Load<GameObject>("Prefabs/Infrastructure/NetworkManagerPrefab");

            if (prefab != null)
            {
                var instance = Object.Instantiate(prefab);
                instance.name = "NetworkManager";
                Object.DontDestroyOnLoad(instance);
                
                if (!instance.TryGetComponent<NetworkManager>(out var _))
                {
                    return false;
                }
                
                if (!instance.TryGetComponent<FacepunchTransport>(out var transportComponent))
                {
                    return false;
                }

                Debug.Log($"NetworkManager initialized: {NetworkManager.Singleton != null}");

                transport = transportComponent;
                return true;
            }
            else
            {
                return false;
            }
        }
#endif

        public void ResolveNonLazy(IObjectResolver container)
        {
            container.Resolve<INetworkService>();
        }
    }
}