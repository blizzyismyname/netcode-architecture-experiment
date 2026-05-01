using Game.Entities;
using Unity.Netcode;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Infrastructure.Factories
{
    public class PlayerFactory : NetworkPrefabFactory
    {
        public PlayerFactory(IObjectResolver container, GameObject playerPrefab) : base(container)
        {
            Prefab = playerPrefab;
        }

        public override NetworkObject Instantiate(ulong ownerClientId, Vector3 position, Quaternion rotation)
        {
            var obj = _container.Instantiate(Prefab, position, rotation);

            if (!obj.TryGetComponent<NetworkObject>(out var networkObject))
            {
#if DEVELOPMENT_BUILD || UNITY_EDITOR
                Debug.LogError("Prefab does not contain NetworkObject component!");
#endif
                return null;
            }
            if (!obj.TryGetComponent(out Player player))
            {
#if DEVELOPMENT_BUILD || UNITY_EDITOR
                Debug.LogError("Player prefab does not contain Player script");
#endif
                return null;
            }
            if (!obj.TryGetComponent(out PlayerLinker linker))
            {
#if DEVELOPMENT_BUILD || UNITY_EDITOR
                Debug.LogError("Player prefab does not contain PlayerLinker script");
#endif
                return null;
            }

            SetupPlayer(player, linker, networkObject);

            return networkObject;
        }

        private void SetupPlayer(Player player, PlayerLinker linker, NetworkObject networkObject)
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
    }
}