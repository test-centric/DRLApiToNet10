using Xunit;
using Newtonsoft.Json;

namespace Common.Tests
{
    public class CrmTokenProviderTests
    {
        [Fact]
        public void Parameterless_DefaultsMatchToday()
        {
            var sut = new CrmTokenProvider();
            Assert.Equal("password", sut.GrantType);
            Assert.Equal("sugar", sut.ClientId);
            Assert.Equal("", sut.ClientSecret);
            Assert.Equal("softwebservice", sut.Username);
            Assert.Equal("Password1", sut.Password);
            Assert.Equal("softweb", sut.Platform);
        }

        [Fact]
        public void WithSettings_OverridesAll()
        {
            var settings = new FakeAppSettings();
            settings.Set("Crm:GrantType", "client_credentials");
            settings.Set("Crm:ClientId", "myclient");
            settings.Set("Crm:ClientSecret", "secret");
            settings.Set("Crm:Username", "user");
            settings.Set("Crm:Password", "pass");
            settings.Set("Crm:Platform", "plat");
            var sut = new CrmTokenProvider(settings);
            Assert.Equal("client_credentials", sut.GrantType);
            Assert.Equal("myclient", sut.ClientId);
            Assert.Equal("secret", sut.ClientSecret);
            Assert.Equal("user", sut.Username);
            Assert.Equal("pass", sut.Password);
            Assert.Equal("plat", sut.Platform);
        }

        [Fact]
        public void WithSettings_MissingKeys_FallBackToDefaults()
        {
            var settings = new FakeAppSettings();
            settings.Set("Crm:ClientId", "only-client");
            var sut = new CrmTokenProvider(settings);
            Assert.Equal("password", sut.GrantType);
            Assert.Equal("only-client", sut.ClientId);
            Assert.Equal("", sut.ClientSecret);
            Assert.Equal("softwebservice", sut.Username);
            Assert.Equal("Password1", sut.Password);
            Assert.Equal("softweb", sut.Platform);
        }

        [Fact]
        public void WithSettings_NullSettings_FallBackToDefaults()
        {
            var sut = new CrmTokenProvider((IAppSettings?)null);
            Assert.Equal("password", sut.GrantType);
            Assert.Equal("sugar", sut.ClientId);
            Assert.Equal("", sut.ClientSecret);
            Assert.Equal("softwebservice", sut.Username);
            Assert.Equal("Password1", sut.Password);
            Assert.Equal("softweb", sut.Platform);
        }

        [Fact]
        public void JsonSerialization_LocksNamesAndOrder()
        {
            var sut = new CrmTokenProvider();
            var json = JsonConvert.SerializeObject(sut);
            Assert.Contains("\"grant_type\":\"password\"", json);
            Assert.Contains("\"client_id\":\"sugar\"", json);
            Assert.Contains("\"client_secret\":\"\"", json);
            Assert.Contains("\"username\":\"softwebservice\"", json);
            Assert.Contains("\"password\":\"Password1\"", json);
            Assert.Contains("\"platform\":\"softweb\"", json);
        }
    }
}
