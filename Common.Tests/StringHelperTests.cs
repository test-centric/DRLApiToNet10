using Xunit;
using System;
using System.Globalization;

namespace Common.Tests
{
    public class StringHelperTests
    {
        [Fact]
        public void ConvertToTitleCase_Null_ReturnsEmpty()
        {
            var sut = new StringHelper();
            Assert.Equal(string.Empty, sut.ConvertToTitleCase(null));
        }

        [Fact]
        public void ConvertToTitleCase_Empty_ReturnsEmpty()
        {
            var sut = new StringHelper();
            Assert.Equal(string.Empty, sut.ConvertToTitleCase(string.Empty));
        }

        [Fact]
        public void ConvertToTitleCase_Converts()
        {
            var sut = new StringHelper();
            Assert.Equal("Hello World", sut.ConvertToTitleCase("hello world"));
        }

        [Fact]
        public void ConvertToTitleCase_WithCulture_UsesCulture()
        {
            var sut = new StringHelper();
            var turkish = new CultureInfo("tr-TR");
            Assert.Equal("İ", sut.ConvertToTitleCase("i", turkish));
        }

        [Fact]
        public void CheckEscape_Quote_Doubled()
        {
            var sut = new StringHelper();
            Assert.Equal("it''s", sut.CheckEscape("it's"));
        }

        [Fact]
        public void CheckEscape_Null_ReturnsEmpty()
        {
            var sut = new StringHelper();
            Assert.Equal(string.Empty, sut.CheckEscape(null));
        }

        [Fact]
        public void Base64Decode_RoundTrip()
        {
            var sut = new StringHelper();
            var original = "hello world";
            var encoded = System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(original));
            Assert.Equal(original, sut.Base64Decode(encoded));
        }

        [Fact]
        public void Base64Decode_Null_ReturnsNull()
        {
            var sut = new StringHelper();
            Assert.Null(sut.Base64Decode(null));
        }

        [Fact]
        public void Base64Decode_Empty_ReturnsNull()
        {
            var sut = new StringHelper();
            Assert.Null(sut.Base64Decode(string.Empty));
        }

        [Fact]
        public void Base64Decode_Invalid_ThrowsFormatException()
        {
            var sut = new StringHelper();
            Assert.Throws<FormatException>(() => sut.Base64Decode("!!!not-base64!!!"));
        }
    }
}
