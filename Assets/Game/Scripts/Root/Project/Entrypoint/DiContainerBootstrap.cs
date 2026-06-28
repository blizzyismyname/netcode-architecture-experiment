using Infrastructure.Events;
using Infrastructure.GameServices;
using Infrastructure.Networking;
using Netcode.Transports.Facepunch;
using Unity.Netcode;
using Unity.Netcode.Transports.SinglePlayer;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Root.Project.Entrypoint
{
    public class DiContainerBootstrap
    {
        public IObjectResolver Initialize()
        {
            var builder = new ContainerBuilder();

            RegisterNetworkLayer(builder);
            RegisterGameServices(builder);

            var container = builder.Build();
            ResolveNonLazy(container);
            return container;
        }

        private void RegisterGameServices(IContainerBuilder builder)
        {
            RegisterSettingsService(builder);
            RegisterInput(builder);
            RegisterUi(builder);

            builder.Register<SceneChanger>(Lifetime.Singleton).AsSelf();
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

            builder.RegisterEntryPoint<InputController>(Lifetime.Singleton).AsSelf();
        }

        private void RegisterUi(IContainerBuilder builder)
        {
            builder.Register<UiEventBus>(Lifetime.Singleton).AsSelf();

            builder.RegisterEntryPoint<CursorController>(Lifetime.Singleton).AsSelf();
            builder.RegisterEntryPoint<UiController>(Lifetime.Singleton).AsSelf();
        }

        private void RegisterNetworkLayer(IContainerBuilder builder)
        {
            var networkManagerInstatiated = InstantiateNetworkManager(
                out NetworkManager networkManager,
                out SinglePlayerTransport singlePlayerTransport,
#if DEVELOPMENT_BUILD || UNITY_EDITOR || NON_STEAM_BUILD
                out UnityTransport unityTransport
#else
                out FacepunchTransport facepunchTransport
#endif
            );

            if (!networkManagerInstatiated)
            {
                Console.LogError("Could not instantiate network manager correctly, skipping network layer registration.");
                return;
            }

            builder.RegisterInstance(networkManager).AsSelf();
            builder.RegisterInstance(singlePlayerTransport).AsSelf();
#if DEVELOPMENT_BUILD || UNITY_EDITOR || NON_STEAM_BUILD
            builder.RegisterInstance(unityTransport).AsSelf();
#else
            builder.RegisterInstance(facepunchTransport).AsSelf();
#endif

            builder.Register<NetworkEventBus>(Lifetime.Singleton).AsSelf();
            builder.Register<NetworkServiceFactory>(Lifetime.Singleton).AsSelf();
            builder.RegisterEntryPoint<NetworkServiceProvider>(Lifetime.Singleton).AsSelf();
        }

        private bool InstantiateNetworkManager(
            out NetworkManager networkManager,
            out SinglePlayerTransport singlePlayerTransport,
#if DEVELOPMENT_BUILD || UNITY_EDITOR || NON_STEAM_BUILD
            out UnityTransport unityTransport
#else
            out FacepunchTransport facepunchTransport
#endif
            )
        {
            networkManager = null;
            singlePlayerTransport = null;
#if DEVELOPMENT_BUILD || UNITY_EDITOR || NON_STEAM_BUILD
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

                if (!instance.TryGetComponent<NetworkManager>(out var networkManagerComponent))
                {
                    Console.LogInfo($"NetworkManager prefab does not contain NetworkManager component");
                    return false;
                }
                if (!instance.TryGetComponent<SinglePlayerTransport>(out var singlePlayerTransportComponent))
                {
                    Console.LogInfo($"NetworkManager prefab does not contain SinglePlayerTransport component");
                    return false;
                }
                if (!instance.TryGetComponent<UnityTransport>(out var unityTransportComponent))
                {
                    Console.LogInfo($"NetworkManager prefab does not contain UnityTransport component");
                    return false;
                }
                if (!instance.TryGetComponent<FacepunchTransport>(out var facepunchTransportComponent))
                {
                    Console.LogInfo($"NetworkManager prefab does not contain FacepunchTransport component");
                    return false;
                }

                networkManager = networkManagerComponent;
                singlePlayerTransport = singlePlayerTransportComponent;
#if DEVELOPMENT_BUILD || UNITY_EDITOR || NON_STEAM_BUILD
                unityTransport = unityTransportComponent;
#else
                facepunchTransport = facepunchTransportComponent;
#endif

                Console.LogInfo($"NetworkManager initialized: {NetworkManager.Singleton != null}");

                return true;
            }
            else
            {
                Console.LogError("NetworkManager prefab not found in Resources!");
                return false;
            }
        }

        private void ResolveNonLazy(IObjectResolver container)
        {
            container.Resolve<InputController>();
            container.Resolve<UiController>();
        }
    }
}