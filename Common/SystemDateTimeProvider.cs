using System;

namespace Common
{
    public class SystemDateTimeProvider : IDateTimeProvider
    {
        public DateTime GetCurrentCstTime()
        {
            return DateTime.UtcNow;
        }
    }
}
