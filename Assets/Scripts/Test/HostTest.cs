#if DEVELOPMENT_BUILD || UNITY_EDITOR

using Infrastructure.App;
using Infrastructure.Networking;
using UnityEngine;
using VContainer;

public class HostTest : MonoBehaviour
{
    [Inject] private NetworkService _networkService;

    void Start()
    {
        App.Instance.ProjectContainer.Inject(this);
    }

    [ContextMenu("StartHost")]
    public void StartHost()
    {
        _networkService.StartHostAsync().Forget();
    }

    [ContextMenu("Shutdown")]
    public void Shutdown()
    {
        _networkService.Shutdown();
    }
}

#endif