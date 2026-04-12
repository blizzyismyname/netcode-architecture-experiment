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

            SetupHealth(linker);

            if (NetworkManager.Singleton.LocalClientId == ownerClientId)
            {
                var playerLocomotion = SetupLocomotion(linker);

                player.Initialize(playerLocomotion, linker.Config);
            }

            return networkObject;
        }

        private void SetupHealth(PlayerLinker linker)
        {
            linker.Health.Initialize(linker.Config.MaxHealth);
        }

        private PlayerLocomotion SetupLocomotion(PlayerLinker linker)
        {
            return new PlayerLocomotion(linker.CharacterController, linker.PlayerTransform, linker.Config);
        }
    }
}