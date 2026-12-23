namespace Common
{
    public interface IStringHelper
    {
        string ConvertToTitleCase(string? strToConvert);
        string CheckEscape(string? value);
        string? Base64Decode(string? data);
    }
}
