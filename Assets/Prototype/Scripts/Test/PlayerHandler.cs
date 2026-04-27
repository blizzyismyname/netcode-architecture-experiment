using Infrastructure.App;
using Infrastructure.Events;
using Infrastructure.Networking;
using Unity.Netcode;
using VContainer;
using UnityEngine;

public class PlayerHandler : NetworkBehaviour
{
    [Inject] private NetworkEventBus _networkEventBus;
    [SerializeField] private GameObject _playerPrefab;
    [SerializeField] private Transform _spawnPoint;

    private void Awake()
    {
        App.Instance.ProjectContainer.Inject(this);

        _networkEventBus.Subscribe<HostStartedEvent>(HostStartHandler);
        _networkEventBus.Subscribe<ShutdownEvent>(Shutdown);
    }

    private void HostStartHandler(HostStartedEvent _)
    {
        _networkEventBus.Subscribe<MemberConnectedEvent>(HandleMemberJoin);
        NetworkObject.InstantiateAndSpawn(_playerPrefab, NetworkManager.Singleton);
    }

    private void Shutdown(ShutdownEvent _)
    {
        _networkEventBus.Unsubscribe<MemberConnectedEvent>(HandleMemberJoin);
    }

    private void HandleMemberJoin(MemberConnectedEvent ctx)
    {
        Debug.Log("Spawning player");
        NetworkObject.InstantiateAndSpawn(_playerPrefab, NetworkManager.Singleton, ctx.NetcodeId, false, true, false, _spawnPoint.position);
    }
}