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
using Unity.Netcode.Transports.SinglePlayer;

#if !DEVELOPMENT_BUILD && !UNITY_EDITOR
using Netcode.Transports.Facepunch;
#endif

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

        private void RegisterSettingsService(IContainerBuilder builder)
        {
            builder.Register<SettingsService>(Lifetime.Singleton).AsSelf();
        }

        private void RegisterInput(IContainerBuilder builder)
        {
            builder.Register<InputActions>(Lifetime.Singleton).AsSelf();

            builder.RegisterEntryPoint<PlayerInput>(Lifetime.Singleton).AsSelf();
            builder.RegisterEntryPoint<UiInput>(Lifetime.Singleton).AsSelf();
        }

        private void RegisterUi(IContainerBuilder builder)
        {
            builder.Register<UiEventBus>(Lifetime.Singleton).AsSelf();

            builder.Register<UiController>(Lifetime.Singleton).AsSelf();
        }

        private void RegisterNetworkLayer(IContainerBuilder builder)
        {
            InstantiateNetworkManager(
            out SinglePlayerTransport singlePlayerTransport,
#if DEVELOPMENT_BUILD || UNITY_EDITOR
            out UnityTransport unityTransport
#else
            out FacepunchTransport facepunchTransport
#endif
            );

            builder.RegisterInstance(singlePlayerTransport).AsSelf();
#if DEVELOPMENT_BUILD || UNITY_EDITOR
            builder.RegisterInstance(unityTransport).AsSelf();
#else
            builder.RegisterInstance(facepunchTransport).AsSelf();
#endif

            builder.Register<NetworkEventBus>(Lifetime.Singleton).AsSelf();
            builder.Register<NetworkServiceFactory>(Lifetime.Singleton).AsSelf();
            builder.Register<NetworkServiceProvider>(Lifetime.Singleton).AsSelf();
        }

        private bool InstantiateNetworkManager(
            out SinglePlayerTransport singlePlayerTransport,
#if DEVELOPMENT_BUILD || UNITY_EDITOR
            out UnityTransport unityTransport
#else
            out FacepunchTransport facepunchTransport
#endif
            )
        {
            singlePlayerTransport = null;
#if DEVELOPMENT_BUILD || UNITY_EDITOR
            unityTransport = null;
#else
            facepunchTransport = null;
#endif

            var prefab = Resources.Load<GameObject>("Prefabs/Infrastructure/NetworkManagerPrefab");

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
                if (!instance.TryGetComponent<SinglePlayerTransport>(out var singlePlayerTransportComponent))
                {
                    Debug.Log($"NetworkManager prefab does not contain SinglePlayerTransport component");
                    return false;
                }
#if DEVELOPMENT_BUILD || UNITY_EDITOR
                if (!instance.TryGetComponent<UnityTransport>(out var unityTransportComponent))
                {
                    Debug.Log($"NetworkManager prefab does not contain UnityTransport component");
                    return false;
                }
#else
                if (!instance.TryGetComponent<FacepunchTransport>(out var facepunchTransportComponent))
                {
                    Debug.Log($"NetworkManager prefab does not contain FacepunchTransport component");
                    return false;
                }
#endif

                singlePlayerTransport = singlePlayerTransportComponent;
#if DEVELOPMENT_BUILD || UNITY_EDITOR
                unityTransport = unityTransportComponent;
#else
                facepunchTransport = facepunchTransportComponent;
#endif

                Debug.Log($"NetworkManager initialized: {NetworkManager.Singleton != null}");

                return true;
            }
            else
            {
                Debug.LogError("NetworkManager prefab not found in Resources!");
                return false;
            }
        }

        private void ResolveNonLazy(IObjectResolver container)
        {
        }
    }
}