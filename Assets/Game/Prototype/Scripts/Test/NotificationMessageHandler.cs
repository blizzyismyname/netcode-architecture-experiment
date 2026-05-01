using Unity.Netcode;
using UnityEngine;
using TMPro;

public class NotificationMessageHandler : NetworkBehaviour
{
    [SerializeField] private GameObject _notificationContainer;
    [SerializeField] private TMP_Text _header;
    [SerializeField] private TMP_Text _message;

    public void SetHeader(string text)
    {
        _header.text = text;
    }

    public void SetMessage(string text)
    {
        _message.text = text;
    }

    public void Enable()
    {
        _notificationContainer.SetActive(true);
    }

    public void Disable()
    {
        _notificationContainer.SetActive(false);
    }
}