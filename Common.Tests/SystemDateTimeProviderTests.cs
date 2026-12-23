using Xunit;
using System;

namespace Common.Tests
{
    public class SystemDateTimeProviderTests
    {
        [Fact]
        public void GetCurrentCstTime_ReturnsUtcNow()
        {
            var sut = new SystemDateTimeProvider();
            var result = sut.GetCurrentCstTime();
            var now = DateTime.UtcNow;
            Assert.True(result <= now.AddSeconds(1), "result should not be more than 1s in the future");
            Assert.True(result >= now.AddSeconds(-1), "result should not be more than 1s in the past");
        }

        [Fact]
        public void GetLocalDateFromUTCDate_MatchesOriginalBehavior()
        {
            var sut = new SystemDateTimeProvider();
            var utcDate = new DateTime(2026, 6, 15, 10, 30, 0, DateTimeKind.Utc);
            var result = sut.GetLocalDateFromUTCDate(utcDate);

            // Original (558a2d7): format with "u", parse with InvariantCulture.
            // Round-trip to UTC must match regardless of machine timezone.
            Assert.Equal(utcDate, result.ToUniversalTime());
        }
    }
}
