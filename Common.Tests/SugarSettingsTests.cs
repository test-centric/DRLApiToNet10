using Xunit;

namespace Common.Tests
{
    public class SugarSettingsTests
    {
        [Fact]
        public void MissingKey_ReturnsMinus4()
        {
            var settings = new FakeAppSettings();
            var sut = new SugarSettings(settings);
            Assert.Equal(-4, sut.GetSugarTimeDiff());
        }

        [Fact]
        public void CustomValue_ReturnsConfigured()
        {
            var settings = new FakeAppSettings();
            settings.Set("TimeDifferenceinMinute", "45");
            var sut = new SugarSettings(settings);
            Assert.Equal(45, sut.GetSugarTimeDiff());
        }

        [Fact]
        public void InvalidValue_ReturnsMinus4()
        {
            var settings = new FakeAppSettings();
            settings.Set("TimeDifferenceinMinute", "not-a-number");
            var sut = new SugarSettings(settings);
            Assert.Equal(-4, sut.GetSugarTimeDiff());
        }

        [Fact]
        public void NullSettings_UsesConfigurationManager_ReturnsMinus4()
        {
            var sut = new SugarSettings((IAppSettings?)null);
            // No app.config entry exists, so defaults to -4
            Assert.Equal(-4, sut.GetSugarTimeDiff());
        }
    }
}
