using System;

namespace Common
{
    public interface IDateTimeProvider
    {
        DateTime GetCurrentCstTime();
        DateTime GetLocalDateFromUTCDate(DateTime UTCDate);
    }
}
