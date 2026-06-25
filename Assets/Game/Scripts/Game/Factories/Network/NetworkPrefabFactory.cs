using Unity.Netcode;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Game.Factories
{
    public abstract class NetworkPrefabFactory : INetworkPrefabInstanceHandler
    {
        protected readonly IObjectResolver _container;
        public readonly GameObject Prefab;

        public NetworkPrefabFactory(IObjectResolver container, GameObject prefab)
        {
            _container = container;
            Prefab = prefab;
        }

        public virtual NetworkObject Instantiate(ulong ownerClientId, Vector3 position, Quaternion rotation)
        {
            var obj = _container.Instantiate(Prefab, position, rotation);

            if (!obj.TryGetComponent<NetworkObject>(out var networkObject))
            {
                Console.LogError("Prefab does not contain NetworkObject component!");
                return null;
            }

            return networkObject;
        }

        public virtual void Destroy(NetworkObject networkObject) { }
    }
}