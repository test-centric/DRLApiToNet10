using System.Configuration;

namespace Common
{
    public class ConfigurationManagerAppSettings : IAppSettings
    {
        public string? GetValue(string key)
        {
            try
            {
                return ConfigurationManager.AppSettings[key];
            }
            catch (ConfigurationErrorsException)
            {
                return null;
            }
        }

        public int GetIntValue(string key, int defaultValue)
        {
            try
            {
                var values = ConfigurationManager.AppSettings.GetValues(key);
                if (values != null && values.Length > 0 && int.TryParse(values[0], out int result))
                {
                    return result;
                }
            }
            catch (ConfigurationErrorsException)
            {
            }
            return defaultValue;
        }
    }
}
