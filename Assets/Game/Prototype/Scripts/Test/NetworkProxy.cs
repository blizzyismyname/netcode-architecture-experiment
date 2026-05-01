using Infrastructure.App;
using Infrastructure.Networking;
using TMPro;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using VContainer;

public class NetworkProxy : MonoBehaviour
{
    [SerializeField] private TMP_InputField _ipInputField;
    [SerializeField] private TMP_InputField _portInputField;

    [Inject] private INetworkService _networkService;
    [Inject] private UnityTransport _transport;

    private void Start()
    {
        App.Instance.ProjectContainer.Inject(this);
    }

    [ContextMenu("StartHost")]
    public void StartHost()
    {
        _transport.ConnectionData.Address = _ipInputField.text;
        _transport.ConnectionData.Port = ushort.Parse(_portInputField.text);

        _networkService.StartHostAsync().Forget();
    }

    [ContextMenu("StartClient")]
    public void StartClient()
    {
        _transport.ConnectionData.Address = _ipInputField.text;
        _transport.ConnectionData.Port = ushort.Parse(_portInputField.text);

        _networkService.StartClientAsync().Forget();
    }

    [ContextMenu("Shutdown")]
    public void Shutdown()
    {
        _networkService.Shutdown();
    }
}