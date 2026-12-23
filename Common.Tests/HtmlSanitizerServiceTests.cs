using Xunit;

namespace Common.Tests
{
    public class HtmlSanitizerServiceTests
    {
        [Fact]
        public void GetSafeHtml_StripsScript()
        {
            var sut = new HtmlSanitizerService();
            var result = sut.GetSafeHtml("<script>alert('x')</script>Hello");
            Assert.DoesNotContain("<script>", result);
            Assert.Contains("Hello", result);
        }

        [Fact]
        public void GetSafeHtml_Null_ReturnsEmpty()
        {
            var sut = new HtmlSanitizerService();
            Assert.Equal(string.Empty, sut.GetSafeHtml(null));
        }

        [Fact]
        public void GetSafeHtml_Empty_ReturnsEmpty()
        {
            var sut = new HtmlSanitizerService();
            Assert.Equal(string.Empty, sut.GetSafeHtml(string.Empty));
        }

        [Fact]
        public void GetSafeText_ReturnsInputUnchanged()
        {
            var sut = new HtmlSanitizerService();
            Assert.Equal("<b>hi</b>", sut.GetSafeText("<b>hi</b>"));
        }

        [Fact]
        public void GetSafeText_Null_ReturnsEmpty()
        {
            var sut = new HtmlSanitizerService();
            Assert.Equal(string.Empty, sut.GetSafeText(null));
        }
    }
}
