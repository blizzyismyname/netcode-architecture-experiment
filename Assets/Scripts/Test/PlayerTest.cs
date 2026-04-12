#if DEVELOPMENT_BUILD || UNITY_EDITOR

using Infrastructure.App;
using Infrastructure.Events;
using Infrastructure.Networking;
using Unity.Netcode;
using VContainer;
using UnityEngine;

public class PlayerTest : NetworkBehaviour
{
    [Inject] private NetworkService _networkService;
    [Inject] private NetworkEventBus _networkEventBus;
    [SerializeField] private GameObject _playerPrefab;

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
        NetworkObject.InstantiateAndSpawn(_playerPrefab, NetworkManager.Singleton, ctx.NetcodeId);
    }
}

#endif