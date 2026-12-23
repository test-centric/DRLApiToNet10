using System;
using System.Globalization;
using System.Text;
using System.Threading;

namespace Common
{
    public class StringHelper : IStringHelper
    {
        public string ConvertToTitleCase(string? strToConvert)
        {
            if (string.IsNullOrEmpty(strToConvert))
            {
                return string.Empty;
            }

            CultureInfo cultureInfo = Thread.CurrentThread.CurrentCulture;
            TextInfo textInfo = cultureInfo.TextInfo;
            return textInfo.ToTitleCase(strToConvert.ToLower());
        }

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

            UTF8Encoding encoder = new UTF8Encoding();
            Decoder utf8Decode = encoder.GetDecoder();

            int charCount = utf8Decode.GetCharCount(toDecodeByte, 0, toDecodeByte.Length);

            char[] decodedChar = new char[charCount];
            utf8Decode.GetChars(toDecodeByte, 0, toDecodeByte.Length, decodedChar, 0);
            string result = new String(decodedChar);
            return result;
        }
    }
}
