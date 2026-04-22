using Unity.Netcode;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Infrastructure.Factories
{
    public abstract class NetworkPrefabFactory : INetworkPrefabInstanceHandler
    {
        protected readonly IObjectResolver _container;

        public GameObject Prefab { get; protected set; }

        public NetworkPrefabFactory(IObjectResolver container)
        {
            _container = container;
        }

        public virtual NetworkObject Instantiate(ulong ownerClientId, Vector3 position, Quaternion rotation)
        {
            var obj = _container.Instantiate(Prefab, position, rotation);

            if (!obj.TryGetComponent<NetworkObject>(out var networkObject))
            {
#if DEVELOPMENT_BUILD || UNITY_EDITOR
                Debug.LogError("Prefab does not contain NetworkObject component!");
#endif
                return null;
            }

            return networkObject;
        }

        public virtual void Destroy(NetworkObject networkObject) { }
    }
}