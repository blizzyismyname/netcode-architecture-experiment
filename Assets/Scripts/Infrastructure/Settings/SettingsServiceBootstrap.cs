namespace Infrastructure.Settings
{
    public class SettingsServiceBootstrap
    {
        public SettingsService Initialize()
        {
            return new SettingsService();
        }
    }
}