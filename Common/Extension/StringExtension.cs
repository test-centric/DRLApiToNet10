using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Common.Extension
{

    public static class StringExtended
    {
        public static String GetEmptyToNull(this String myString)
        {
            if (String.IsNullOrEmpty(myString))
                return null;

            return myString;

        }

        public static String GetNullToEmpty(this String myString)
        {
            if (String.IsNullOrEmpty(myString))
                myString = String.Empty;

            return myString;

        }
        public static int ToInt32(this String myString)
        {
            int id = 0;

            if (!String.IsNullOrEmpty(myString))
                Int32.TryParse(myString, out id);

            return id;

        }
        public static Int64 ToSugarInt64(this String myString)
        {
            Int64 id = 0;

            if (!String.IsNullOrEmpty(myString))
                Int64.TryParse(myString, out id);

            return id;

        }
        public static Int32? ToSugarNullableInt32(this String myString)
        {
            if (!String.IsNullOrEmpty(myString))
            {
                Int32 id = 0;
                Int32.TryParse(myString, out id);
                return id;
            }
            return null;
        }
        public static Int64? ToSugarNullableInt64(this String myString)
        {
            if (!String.IsNullOrEmpty(myString))
            {
                Int64 id = 0;
                Int64.TryParse(myString, out id);
                return id;
            }
            return null;
        }
        public static DateTime? ToDRLDateTime(this String myString)
        {
            if (!String.IsNullOrEmpty(myString))
                return DateTime.ParseExact(myString, "yyyy-MM-dd", new CultureInfo("en-US"));
            else
                return Common.Library.GetCurrentCSTTime();
        }
        public static Decimal? ToNullableDecimal(this String myString)
        {
            if (!String.IsNullOrEmpty(myString))
            {
                Decimal id = 0;
                Decimal.TryParse(myString, out id);
                return id;
            }
            return null;
        }
        public static bool? ToBoolFromYesNo(this String myString)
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
