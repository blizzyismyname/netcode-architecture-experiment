namespace Infrastructure.GameServices
{
    public class SettingsService
    {
        public float MouseSensitivity { get; private set; } = 5f;

        public SettingsSnapshot GetSettingsSnapshot()
        {
            return new SettingsSnapshot()
            {
                PlayerCameraSensitivity = MouseSensitivity,
            };
        }

        public void ChangeSettings(SettingsSnapshot settingsChanger)
        {
            MouseSensitivity = settingsChanger.PlayerCameraSensitivity;
        }
    }
}