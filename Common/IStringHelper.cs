using System.Globalization;

namespace Common
{
    public interface IStringHelper
    {
        string ConvertToTitleCase(string? strToConvert, CultureInfo? culture = null);
        string CheckEscape(string? value);
        string? Base64Decode(string? data);
    }
}
