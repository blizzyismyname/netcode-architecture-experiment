using Infrastructure.App;
using Infrastructure.Settings;
using TMPro;
using UnityEngine;
using VContainer;

public class SettingsHandler : MonoBehaviour
{
    [Inject] private SettingsService _settingsService;

    [SerializeField] private GameObject SettingsMenu;
    [SerializeField] private TMP_InputField SensitivityInputField;

    private void Awake()
    {
        App.Instance.ProjectContainer.Inject(this);
    }

    public void OpenSettingsMenu()
    {
        SettingsMenu.SetActive(true);
        UpdateSettingsMenu();
    }

    private void UpdateSettingsMenu()
    {
        var settings = _settingsService.GetSettingsSnapshot();

        SensitivityInputField.text = settings.PlayerCameraSensetivity.ToString();
    }

    public void ApplySettings()
    {
        var settingsSnapshot = new SettingsSnapshot
        {
            PlayerCameraSensetivity = float.Parse(SensitivityInputField.text)
        };

        _settingsService.ChangeSettings(settingsSnapshot);
    }

    public void ResetSettingsMenu()
    {
        UpdateSettingsMenu();
    }

    public void CloseSettingsMenu()
    {
        SettingsMenu.SetActive(false);
    }
}
