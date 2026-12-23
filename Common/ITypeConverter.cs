using System;

namespace Common
{
    public interface ITypeConverter
    {
        bool ConvertToBoolean(string? value);
        decimal ConvertToDecimal(string? value);
        DateTime ConvertToDateTime(string? value);
    }
}
