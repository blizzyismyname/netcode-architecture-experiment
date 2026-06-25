using Game.Factories;
using Infrastructure.Events;
using Unity.Netcode;
using VContainer.Unity;

namespace Game.Systems
{
    public class PlayerConnectionHandler : IInitializable
    {
        private readonly NetworkEventBus _networkEventBus;
        private readonly NetworkManager _networkManager;
        private readonly NetworkPrefabsConfig _networkPrefabsConfig;

        public PlayerConnectionHandler(NetworkEventBus networkEventBus, NetworkManager networkManager, NetworkPrefabsConfig networkPrefabsConfig)
        {
            _networkEventBus = networkEventBus;
            _networkManager = networkManager;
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