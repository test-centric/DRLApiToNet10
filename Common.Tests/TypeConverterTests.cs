using Xunit;
using System;

namespace Common.Tests
{
    public class TypeConverterTests
    {
        [Fact]
        public void ConvertToBoolean_Valid_ReturnsTrue()
        {
            var sut = new TypeConverter();
            Assert.True(sut.ConvertToBoolean("true"));
            Assert.True(sut.ConvertToBoolean("True"));
            Assert.False(sut.ConvertToBoolean("1")); // bool.TryParse does not accept "1"
        }

        [Fact]
        public void ConvertToBoolean_Invalid_ReturnsFalse()
        {
            var sut = new TypeConverter();
            Assert.False(sut.ConvertToBoolean("yes"));
            Assert.False(sut.ConvertToBoolean(null));
            Assert.False(sut.ConvertToBoolean(string.Empty));
        }

        [Fact]
        public void ConvertToDecimal_Valid_ReturnsValue()
        {
            var sut = new TypeConverter();
            Assert.Equal(3.14m, sut.ConvertToDecimal("3.14"));
        }

        [Fact]
        public void ConvertToDecimal_Invalid_ReturnsDefault()
        {
            var sut = new TypeConverter();
            Assert.Equal(0m, sut.ConvertToDecimal("abc"));
            Assert.Equal(0m, sut.ConvertToDecimal(null));
        }

        [Fact]
        public void ConvertToDateTime_Valid_ReturnsValue()
        {
            var sut = new TypeConverter();
            Assert.Equal(new DateTime(2026, 1, 1), sut.ConvertToDateTime("2026-01-01"));
        }

        [Fact]
        public void ConvertToDateTime_Invalid_ReturnsDefault()
        {
            var sut = new TypeConverter();
            Assert.Equal(default, sut.ConvertToDateTime("not-a-date"));
            Assert.Equal(default, sut.ConvertToDateTime(null));
        }
    }
}
