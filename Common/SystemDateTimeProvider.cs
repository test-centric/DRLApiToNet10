using System;

namespace Common
{
    public class SystemDateTimeProvider : IDateTimeProvider
    {
        /// <summary>
        /// Returns current UTC time.
        /// </summary>
        /// <remarks>
        /// Legacy behavior: CST conversion was commented out in original code (558a2d7).
        /// Name is historical — returns UTC, not CST.
        /// </remarks>
        public DateTime GetCurrentCstTime()
        {
            return DateTime.UtcNow;
        }

        public DateTime GetLocalDateFromUTCDate(DateTime UTCDate)
        {
            // Copy original (558a2d7) body exactly:
            string loginDate = UTCDate.ToString("u", System.Globalization.CultureInfo.InvariantCulture);
            return DateTime.Parse(loginDate, System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}
