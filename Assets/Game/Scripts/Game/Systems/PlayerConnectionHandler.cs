using Game.Factories;
using Infrastructure.EventBus;
using Unity.Netcode;
using UnityEngine;
using VContainer;

namespace Game.Systems
{
    public class PlayerConnectionHandler : MonoBehaviour
    {
        [Inject] private NetworkEventBus _networkEventBus;
        [Inject] private NetworkManager _networkManager;
        private NetworkPrefabsConfig _networkPrefabsConfig;

        public void Construct(NetworkPrefabsConfig networkPrefabsConfig)
        {
            _networkPrefabsConfig = networkPrefabsConfig;
        }

        public void Initialize()
        {
            if (!_networkManager.IsServer) return;
            
            _networkEventBus.Subscribe<MemberConnectedEvent>(HandleMemberConnectedEvent);
        }

        private void HandleMemberConnectedEvent(MemberConnectedEvent ctx)
        {
            NetworkObject.InstantiateAndSpawn(_networkPrefabsConfig.PlayerPrefab, _networkManager, ctx.NetcodeId);
        }
    }
}