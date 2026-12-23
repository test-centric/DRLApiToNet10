using System;
using System.Globalization;

namespace Common.Extension
{

    public static class StringExtended
    {
        public static string? GetEmptyToNull(this string? myString)
        {
            if (String.IsNullOrEmpty(myString))
                return null;

            return myString;

        }

        public static string GetNullToEmpty(this string? myString)
        {
            if (String.IsNullOrEmpty(myString))
                myString = String.Empty;

            return myString;

        }
        public static int ToInt32(this string? myString)
        {
            int id = 0;

            if (!String.IsNullOrEmpty(myString))
                Int32.TryParse(myString, out id);

            return id;

        }
        public static Int64 ToSugarInt64(this string? myString)
        {
            Int64 id = 0;

            if (!String.IsNullOrEmpty(myString))
                Int64.TryParse(myString, out id);

            return id;

        }
        public static Int32? ToSugarNullableInt32(this string? myString)
        {
            if (!String.IsNullOrEmpty(myString))
            {
                Int32 id = 0;
                Int32.TryParse(myString, out id);
                return id;
            }
            return null;
        }
        public static Int64? ToSugarNullableInt64(this string? myString)
        {
            if (!String.IsNullOrEmpty(myString))
            {
                Int64 id = 0;
                Int64.TryParse(myString, out id);
                return id;
            }
            return null;
        }
        public static DateTime? ToDRLDateTime(this string? myString)
        {
            if (!String.IsNullOrEmpty(myString))
                return DateTime.ParseExact(myString, "yyyy-MM-dd", new CultureInfo("en-US"));
            else
                return null;
        }

        public static DateTime? ToDRLDateTimeOrNull(this string? myString)
        {
            if (!String.IsNullOrEmpty(myString) &&
                DateTime.TryParseExact(myString, "yyyy-MM-dd", new CultureInfo("en-US"), DateTimeStyles.None, out var d))
            {
                return d;
            }
            return null;
        }
        public static Decimal? ToNullableDecimal(this string? myString)
        {
            if (!String.IsNullOrEmpty(myString))
            {
                Decimal id = 0;
                Decimal.TryParse(myString, out id);
                return id;
            }
            return null;
        }
        public static bool? ToBoolFromYesNo(this string? myString)
        {
            Boolean val = false;
            if (!String.IsNullOrEmpty(myString))
            {
                val = myString.Equals("Yes", StringComparison.CurrentCultureIgnoreCase);
            }
            return val;
        }
    }
}
