using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;

namespace Common
{

    public static class CRM_TokenCommon
    {
        #region "Get Token"
        [DataMember(Name = "grant_type", EmitDefaultValue = false, Order = 0)]
        public static string grant_type = "password";
        [DataMember(Name = "client_id", EmitDefaultValue = false, Order = 1)]
        public static string client_id = "sugar";
        [DataMember(Name = "client_secret", EmitDefaultValue = false, Order = 2)]
        public static string client_secret = "";
#if Dev
        [DataMember(Name = "username", EmitDefaultValue = false, Order = 3)]
        public static string username = "softwebservice";
        [DataMember(Name = "password", EmitDefaultValue = false, Order = 4)]
        public static string password = "Password1";

#endif
#if Live
        [DataMember(Name = "username", EmitDefaultValue = false, Order = 3)]
        public static string username = "softwebservice";
        [DataMember(Name = "password", EmitDefaultValue = false, Order = 4)]
        public static string password = "Password1";

#endif

        [DataMember(Name = "platform", EmitDefaultValue = false, Order = 5)]
        public static string platform = "softweb";

        #endregion
    }
}
