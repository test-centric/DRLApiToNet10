using System.Collections.Generic;

namespace Common.Tests
{
    public class FakeAppSettings : IAppSettings
    {
        private readonly Dictionary<string, string> _values = new();

        public void Set(string key, string? value) => _values[key] = value ?? string.Empty;

        public string? GetValue(string key) => _values.TryGetValue(key, out var v) ? v : null;

        public int GetIntValue(string key, int defaultValue)
        {
            if (_values.TryGetValue(key, out var v) && int.TryParse(v, out var result))
            {
                return result;
            }
            return defaultValue;
        }
    }
}
