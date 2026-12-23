using Xunit;

namespace Common.Tests
{
    public class SessionManagerTests
    {
        [Fact]
        public void Default_TimeoutIs20()
        {
            var sut = new SessionManager();
            Assert.Equal(20, sut.CurrentSessionTimeout);
        }

        [Fact]
        public void WithSettings_OverrideHonored()
        {
            var settings = new FakeAppSettings();
            settings.Set("SessionTimeout", "30");
            var sut = new SessionManager(settings);
            Assert.Equal(30, sut.CurrentSessionTimeout);
        }

        [Fact]
        public void WithSettings_MissingKey_Default20()
        {
            var settings = new FakeAppSettings();
            var sut = new SessionManager(settings);
            Assert.Equal(20, sut.CurrentSessionTimeout);
        }

        [Fact]
        public void WithSettings_Null_Default20()
        {
            var sut = new SessionManager((IAppSettings?)null);
            Assert.Equal(20, sut.CurrentSessionTimeout);
        }
    }
}
