using System;
using System.Globalization;
using System.Text;
using System.Threading;

namespace Common
{
    public class StringHelper : IStringHelper
    {
        public string ConvertToTitleCase(string? strToConvert, CultureInfo? culture = null)
        {
            if (string.IsNullOrEmpty(strToConvert))
            {
                return string.Empty;
            }

            CultureInfo cultureInfo = culture ?? Thread.CurrentThread.CurrentCulture;
            TextInfo textInfo = cultureInfo.TextInfo;
            return textInfo.ToTitleCase(strToConvert.ToLower(cultureInfo));
        }

        /// <summary>
        /// Escapes a single quote by doubling it (' -> '').
        /// </summary>
        /// <remarks>
        /// This quote-escaping helper is NOT a substitute for parameterized SQL queries.
        /// Always prefer parameterized commands to avoid SQL injection.
        /// </remarks>
        public string CheckEscape(string? value)
        {
            return (!string.IsNullOrEmpty(value) ? value.Replace("'", "''") : value ?? string.Empty);
        }

        public string? Base64Decode(string? data)
        {
            if (string.IsNullOrEmpty(data))
            {
                return null;
            }

            byte[] toDecodeByte = Convert.FromBase64String(data);
            return Encoding.UTF8.GetString(toDecodeByte);
        }
    }
}
