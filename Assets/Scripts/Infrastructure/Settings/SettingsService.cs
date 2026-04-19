namespace Infrastructure.Settings
{
    public class SettingsService
    {
        public float MouseSensitivity { get; private set; } = 5f;

        public SettingsChanger GetSettingsChanger()
        {
            return new SettingsChanger()
            {
                NewPlayerCameraSensetivity = MouseSensitivity,
            };
        }

        public void ApplyChangedSettings(SettingsChanger settingsChanger)
        {
            MouseSensitivity = settingsChanger.NewPlayerCameraSensetivity;
        }
    }
}