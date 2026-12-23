using Xunit;
using System;
using Common.Extension;

namespace Common.Tests
{
    public class StringExtensionTests
    {
        [Fact]
        public void ToInt32_Valid_ReturnsValue()
        {
            Assert.Equal(42, "42".ToInt32());
        }

        [Fact]
        public void ToInt32_Invalid_ReturnsZero()
        {
            Assert.Equal(0, "abc".ToInt32());
            Assert.Equal(0, ((string?)null).ToInt32());
            Assert.Equal(0, string.Empty.ToInt32());
        }

        [Fact]
        public void ToSugarInt64_Valid_ReturnsValue()
        {
            Assert.Equal(123L, "123".ToSugarInt64());
        }

        [Fact]
        public void ToSugarInt64_Invalid_ReturnsZero()
        {
            Assert.Equal(0L, "abc".ToSugarInt64());
        }

        [Fact]
        public void ToSugarNullableInt32_Valid_ReturnsValue()
        {
            Assert.Equal(42, "42".ToSugarNullableInt32());
        }

        [Fact]
        public void ToSugarNullableInt32_Null_ReturnsNull()
        {
            Assert.Null(((string?)null).ToSugarNullableInt32());
            Assert.Null(string.Empty.ToSugarNullableInt32());
        }

        [Fact]
        public void ToBoolFromYesNo_Yes_ReturnsTrue()
        {
            Assert.True("Yes".ToBoolFromYesNo());
            Assert.True("yes".ToBoolFromYesNo());
        }

        [Fact]
        public void ToBoolFromYesNo_NotYes_ReturnsFalse()
        {
            Assert.False("No".ToBoolFromYesNo());
            Assert.False(((string?)null).ToBoolFromYesNo());
        }

        [Fact]
        public void ToDRLString_Null_ReturnsZero()
        {
            int? n = null;
            Assert.Equal("0", n.ToDRLString());
        }

        [Fact]
        public void ToDRLString_Value_ReturnsString()
        {
            int? n = 7;
            Assert.Equal("7", n.ToDRLString());
        }

        [Fact]
        public void DecimalToDRLString_Null_ReturnsZeroPointZeroZero()
        {
            decimal? d = null;
            Assert.Equal("0.00", d.DecimalToDRLString());
        }

        [Fact]
        public void DecimalToDRLString_Value_ReturnsString()
        {
            decimal? d = 3.5m;
            Assert.Equal("3.5", d.DecimalToDRLString());
        }

        [Fact]
        public void ToComma_Joins()
        {
            var items = new[] { new { Id = 1 }, new { Id = 2 }, new { Id = 3 } };
            Assert.Equal("1,2,3", items.ToComma(x => x!.Id));
        }

        [Fact]
        public void GetEmptyToNull_Null_ReturnsNull()
        {
            Assert.Null(((string?)null).GetEmptyToNull());
        }

        [Fact]
        public void GetEmptyToNull_Empty_ReturnsNull()
        {
            Assert.Null(string.Empty.GetEmptyToNull());
        }

        [Fact]
        public void GetEmptyToNull_Value_ReturnsValue()
        {
            Assert.Equal("abc", "abc".GetEmptyToNull());
        }

        [Fact]
        public void GetNullToEmpty_Null_ReturnsEmpty()
        {
            Assert.Equal(string.Empty, ((string?)null).GetNullToEmpty());
        }

        [Fact]
        public void GetNullToEmpty_Value_ReturnsValue()
        {
            Assert.Equal("abc", "abc".GetNullToEmpty());
        }

        [Fact]
        public void ToDRLDateTime_Valid_ReturnsDate()
        {
            Assert.Equal(new DateTime(2026, 1, 1), "2026-01-01".ToDRLDateTime());
        }

        [Fact]
        public void ToDRLDateTime_Invalid_ThrowsFormatException()
        {
            Assert.Throws<FormatException>(() => "not-a-date".ToDRLDateTime());
        }

        [Fact]
        public void ToDRLDateTime_Null_ReturnsNull()
        {
            Assert.Null(((string?)null).ToDRLDateTime());
            Assert.Null(string.Empty.ToDRLDateTime());
        }

        [Fact]
        public void ToDRLDateTimeOrNull_Valid_ReturnsDate()
        {
            Assert.Equal(new DateTime(2026, 1, 1), "2026-01-01".ToDRLDateTimeOrNull());
        }

        [Fact]
        public void ToDRLDateTimeOrNull_Invalid_ReturnsNull()
        {
            Assert.Null("not-a-date".ToDRLDateTimeOrNull());
            Assert.Null(((string?)null).ToDRLDateTimeOrNull());
        }
    }
}
