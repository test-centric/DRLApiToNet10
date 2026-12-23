using System;

namespace Common
{
    public class TypeConverter : ITypeConverter
    {
        public bool ConvertToBoolean(string? value)
        {
            bool returnVal;
            bool.TryParse(value, out returnVal);
            return returnVal;
        }

        public decimal ConvertToDecimal(string? value)
        {
            decimal returnVal;
            decimal.TryParse(value, out returnVal);
            return returnVal;
        }

        public DateTime ConvertToDateTime(string? value)
        {
            DateTime returnVal;
            return DateTime.TryParse(value, out returnVal) ? returnVal : default;
        }
    }
}
