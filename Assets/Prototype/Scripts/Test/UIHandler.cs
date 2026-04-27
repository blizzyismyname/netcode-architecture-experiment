using Infrastructure.App;
using Infrastructure.Events;
using Infrastructure.Networking;
using UnityEngine;
using VContainer;

public class UIHandler : MonoBehaviour
{
    [Inject] private NetworkEventBus _networkEventBus;

    [SerializeField] private GameObject _mainMenu;
    [SerializeField] private NotificationMessageHandler _notificationMessageHandler;

    private void Awake()
    {
        App.Instance.ProjectContainer.Inject(this);

        _networkEventBus.Subscribe<NetworkErrorEvent>(OnNetworkErrorHandler);
        _networkEventBus.Subscribe<RemoteHostShutdownEvent>(OnRemoteHostShutdownHandler);
        _networkEventBus.Subscribe<HostStartedEvent>(OnHostStartedHandler);
        _networkEventBus.Subscribe<ClientStartedEvent>(OnClientStartedHandler);
        _networkEventBus.Subscribe<ShutdownEvent>(OnShutdownHandler);
    }

    private void OnNetworkErrorHandler(NetworkErrorEvent error)
    {
        _notificationMessageHandler.SetHeader("ERROR");
        _notificationMessageHandler.SetMessage(error.Result.Message);
        _notificationMessageHandler.Enable();
    }

    private void OnRemoteHostShutdownHandler(RemoteHostShutdownEvent error)
    {
        _notificationMessageHandler.SetHeader("INFO");
        _notificationMessageHandler.SetMessage("Shutting down client due to remote host shutdown");
        _notificationMessageHandler.Enable();
    }

    private void OnHostStartedHandler(HostStartedEvent _)
    {
        _mainMenu.SetActive(false);
    }

    private void OnClientStartedHandler(ClientStartedEvent _)
    {
        _mainMenu.SetActive(false);
    }

    private void OnShutdownHandler(ShutdownEvent _)
    {
        _mainMenu.SetActive(true);
    }
}
