namespace Infrastructure.Settings
{
    public class SettingsService
    {
        public float PlayerCameraSensitivity { get; private set; } = 5f;

        public SettingsChanger GetSettingsChanger()
        {
            return new SettingsChanger()
            {
                NewPlayerCameraSensetivity = PlayerCameraSensitivity,
            };
        }

        public void ApplyChangedSettings(SettingsChanger settingsChanger)
        {
            PlayerCameraSensitivity = settingsChanger.NewPlayerCameraSensetivity;
        }
    }
}