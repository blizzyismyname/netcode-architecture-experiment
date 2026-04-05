namespace Infrastructure.Settings
{
    public class SettingsService
    {
        public float PlayerCameraSensetivity { get; private set; } = 5f;

        public SettingsChanger GetSettingsChanger()
        {
            return new SettingsChanger()
            {
                NewPlayerCameraSensetivity = PlayerCameraSensetivity,
            };
        }

        public void ApplyChangedSettings(SettingsChanger settingsChanger)
        {
            PlayerCameraSensetivity = settingsChanger.NewPlayerCameraSensetivity;
        }
    }
}