namespace Infrastructure.GameServices
{
    public class SettingsService
    {
        public float MouseSensitivity { get; private set; } = 5f;

        public SettingsSnapshot GetSettingsSnapshot()
        {
            return new SettingsSnapshot()
            {
                PlayerCameraSensetivity = MouseSensitivity,
            };
        }

        public void ChangeSettings(SettingsSnapshot settingsChanger)
        {
            MouseSensitivity = settingsChanger.PlayerCameraSensetivity;
        }
    }
}