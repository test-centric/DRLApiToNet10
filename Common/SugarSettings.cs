namespace Common
{
    public class SugarSettings : ISugarSettings
    {
        private readonly IAppSettings _settings;

        public SugarSettings(IAppSettings? settings)
        {
            _settings = settings ?? new ConfigurationManagerAppSettings();
        }

        public SugarSettings() : this(null) { }

        public int GetSugarTimeDiff()
        {
            // Original (558a2d7): Convert.ToInt32 of first config value, catch → -4
            // Observable behavior: missing key → -4, invalid value → -4
            return _settings.GetIntValue("TimeDifferenceinMinute", -4);
        }
    }
}
