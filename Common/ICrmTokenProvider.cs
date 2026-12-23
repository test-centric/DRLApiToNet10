using System.Runtime.Serialization;

namespace Common
{
    public interface ICrmTokenProvider
    {
        [DataMember(Name = "grant_type", EmitDefaultValue = false, Order = 0)]
        string GrantType { get; }

        [DataMember(Name = "client_id", EmitDefaultValue = false, Order = 1)]
        string ClientId { get; }

        [DataMember(Name = "client_secret", EmitDefaultValue = false, Order = 2)]
        string ClientSecret { get; }

        [DataMember(Name = "username", EmitDefaultValue = false, Order = 3)]
        string Username { get; }

        [DataMember(Name = "password", EmitDefaultValue = false, Order = 4)]
        string Password { get; }

        [DataMember(Name = "platform", EmitDefaultValue = false, Order = 5)]
        string Platform { get; }
    }
}
