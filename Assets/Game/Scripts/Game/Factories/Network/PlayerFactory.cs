using Game.Entities;
using Game.Events;
using Unity.Netcode;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Game.Factories
{
    public class PlayerFactory : NetworkPrefabFactory
    {
        private readonly NetworkManager _networkManager;
        private readonly GameEventBus _gameEventBus;

        public PlayerFactory(IObjectResolver container, GameObject playerPrefab, NetworkManager networkManager, GameEventBus gameEventBus) : base(container, playerPrefab) 
        {
            _networkManager = networkManager;
            _gameEventBus = gameEventBus;
        }

        public override NetworkObject Instantiate(ulong ownerClientId, Vector3 position, Quaternion rotation)
        {
            var obj = _container.Instantiate(Prefab, position, rotation);

            if (!obj.TryGetComponent<NetworkObject>(out var networkObject))
            {
                Console.LogError("Prefab does not contain NetworkObject component!");
                return null;
            }
            if (!obj.TryGetComponent(out Player player))
            {
                Console.LogError("Player prefab does not contain Player component");
                return null;
            }
            if (!obj.TryGetComponent(out PlayerLinker linker))
            {
                Console.LogError("Player prefab does not contain PlayerLinker component");
                return null;
            }

            bool isLocalClientOwner = _networkManager.LocalClientId == ownerClientId;

            Console.Log($"Spawning player with parameters: [OwnerClientId-{ownerClientId}] [IsLocalClientOwner-{isLocalClientOwner}]");

            SetupPlayer(player, linker);
            SetupPlayerCameraController(linker, isLocalClientOwner);
            
            if (isLocalClientOwner)
                _gameEventBus.Publish(new LocalPlayerSpawnEvent(linker));

            return networkObject;
        }

        private void SetupPlayer(Player player, PlayerLinker linker)
        {
            var playerConfig = linker.Config;

            var groundChecker = new SurfaceChecker(playerConfig.GroundCheckerConfig, linker.PlayerTransform);
            var ceilingChecker = new SurfaceChecker(playerConfig.CeilingCheckerConfig, linker.PlayerTransform);

            var coyoteTimeHandler = new PlayerCoyoteTimeHandler(groundChecker, playerConfig);
            var jumpBufferHandler = new PlayerJumpBufferHandler(playerConfig);

            var playerColliderAdjuster = new PlayerColliderAdjuster(linker.CharacterController, playerConfig);

            var playerLocomotion = new PlayerLocomotion(linker.CharacterController, linker.PlayerTransform, linker.Config);
            var stateMachine = PlayerFSMbuilder.Build(
                playerLocomotion,
                playerConfig,
                groundChecker,
                ceilingChecker,
                coyoteTimeHandler,
                jumpBufferHandler,
                playerColliderAdjuster
                );

            linker.Health.Initialize(playerConfig.MaxHealth);

            player.Construct(
                playerLocomotion,
                stateMachine,
                jumpBufferHandler,
                coyoteTimeHandler,
                groundChecker,
                ceilingChecker
                );
            player.Initialize();
        }

        private void SetupPlayerCameraController(PlayerLinker linker, bool isLocalClientOwner)
        {
            var cameraController = linker.PlayerCameraController;

            cameraController.Construct(linker.HeadTransform);
            cameraController.SetEnabled(isLocalClientOwner);

            linker.CameraObject.SetActive(isLocalClientOwner);
        }
    }
}