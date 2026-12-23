namespace Common
{
    public interface IAppSettings
    {
        string? GetValue(string key);
        int GetIntValue(string key, int defaultValue);
    }
}
