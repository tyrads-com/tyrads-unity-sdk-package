namespace TyrAds.Data
{
    public sealed class InitConfig
    {
        public SessionConfig SessionConfig { get; }
        public ScreenOrientationPreference? ScreenOrientationPreference { get; }

        public InitConfig(SessionConfig sessionConfig, ScreenOrientationPreference? screenOrientationPreference = null)
        {
            SessionConfig = sessionConfig;
            ScreenOrientationPreference = screenOrientationPreference;
        }
    }
}
