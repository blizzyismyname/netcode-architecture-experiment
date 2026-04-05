using Infrastructure.Di;
using Infrastructure.Events;
using Infrastructure.Input;
using Infrastructure.Networking;
using Infrastructure.Settings;
using UnityEngine;
using VContainer;

namespace Infrastructure.App
{
    public class AppEntrypoint
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void Initialize()
        {
            var truple = SetupNetworkingLayer();
            var settingsService = SetupSettingsService();
            var playerInput = SetupPlayerInput();
            var diContainer = SetupDiContainer(truple.Item1, truple.Item2, settingsService, playerInput);
            SetupAppCore(diContainer);
        }

        private static (NetworkService, NetworkEventBus) SetupNetworkingLayer()
        {
            return new NetworkingBootstrap()
                .Initialize();
        }

        private static SettingsService SetupSettingsService()
        {
            return new SettingsServiceBootstrap()
                .Initialize();
        }

        private static PlayerInput SetupPlayerInput()
        {
            return new InputBootstrap()
                .Initialize();
        }

        private static IObjectResolver SetupDiContainer(NetworkService networkService, NetworkEventBus networkEventBus, 
            SettingsService settingsService, PlayerInput playerInput)
        {
            return new DiContainerBootstrap()
                .Intiialize(networkEventBus, networkService, settingsService, playerInput);
        }

        private static void SetupAppCore(IObjectResolver diContainer)
        {
            new App(diContainer)
                .Initialize();
        }
    }
}
