using Infrastructure.App;
using Infrastructure.Networking;
using UnityEngine;
using VContainer;

public class HostTest : MonoBehaviour
{
    [Inject] private INetworkService _networkService;

    private void Start()
    {
        App.Instance.ProjectContainer.Inject(this);
    }

    [ContextMenu("StartHost")]
    public void StartHost()
    {
        _networkService.StartHostAsync().Forget();
    }

    [ContextMenu("StartClient")]
    public void StartClient()
    {
        _networkService.StartClientAsync().Forget();
    }

    [ContextMenu("Shutdown")]
    public void Shutdown()
    {
        _networkService.Shutdown();
    }
}