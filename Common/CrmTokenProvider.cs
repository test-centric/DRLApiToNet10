using System.Runtime.Serialization;

namespace Common
{
    public class CrmTokenProvider : ICrmTokenProvider
    {
        [DataMember(Name = "grant_type", EmitDefaultValue = false, Order = 0)]
        public string GrantType { get; } = "password";

        [DataMember(Name = "client_id", EmitDefaultValue = false, Order = 1)]
        public string ClientId { get; } = "sugar";

        [DataMember(Name = "client_secret", EmitDefaultValue = false, Order = 2)]
        public string ClientSecret { get; } = "";

        [DataMember(Name = "username", EmitDefaultValue = false, Order = 3)]
        public string Username { get; } = "softwebservice";

        [DataMember(Name = "password", EmitDefaultValue = false, Order = 4)]
        public string Password { get; } = "Password1";

        [DataMember(Name = "platform", EmitDefaultValue = false, Order = 5)]
        public string Platform { get; } = "softweb";
    }
}
