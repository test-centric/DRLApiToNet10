using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Common
{
    public class CrmTokenProvider : ICrmTokenProvider
    {
        [DataMember(Name = "grant_type", EmitDefaultValue = false, Order = 0)]
        [JsonProperty("grant_type")]
        public string GrantType { get; }

        [DataMember(Name = "client_id", EmitDefaultValue = false, Order = 1)]
        [JsonProperty("client_id")]
        public string ClientId { get; }

        [DataMember(Name = "client_secret", EmitDefaultValue = false, Order = 2)]
        [JsonProperty("client_secret")]
        public string ClientSecret { get; }

        [DataMember(Name = "username", EmitDefaultValue = false, Order = 3)]
        [JsonProperty("username")]
        public string Username { get; }

        [DataMember(Name = "password", EmitDefaultValue = false, Order = 4)]
        [JsonProperty("password")]
        public string Password { get; }

        [DataMember(Name = "platform", EmitDefaultValue = false, Order = 5)]
        [JsonProperty("platform")]
        public string Platform { get; }

        /// <summary>
        /// Creates token provider with legacy hardcoded defaults.
        /// </summary>
        /// <remarks>
        /// Legacy defaults: password, sugar, "", softwebservice, Password1, softweb.
        /// Prefer the IAppSettings overload for production use.
        /// </remarks>
        public CrmTokenProvider()
        {
            GrantType = "password";
            ClientId = "sugar";
            ClientSecret = "";
            Username = "softwebservice";
            Password = "Password1";
            Platform = "softweb";
        }

        public CrmTokenProvider(IAppSettings? settings)
        {
            GrantType = GetSetting(settings, "Crm:GrantType", "password");
            ClientId = GetSetting(settings, "Crm:ClientId", "sugar");
            ClientSecret = GetSetting(settings, "Crm:ClientSecret", "");
            Username = GetSetting(settings, "Crm:Username", "softwebservice");
            Password = GetSetting(settings, "Crm:Password", "Password1");
            Platform = GetSetting(settings, "Crm:Platform", "softweb");
        }

        private static string GetSetting(IAppSettings? settings, string key, string defaultValue)
        {
            if (settings == null)
            {
                return defaultValue;
            }
            var value = settings.GetValue(key);
            return string.IsNullOrEmpty(value) ? defaultValue : value;
        }
    }
}
