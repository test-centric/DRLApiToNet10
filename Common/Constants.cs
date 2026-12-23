using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Common
{
    public class ServiceName
    {
        public const string Order = "Orders";
        public const string User = "Users";
        public const string Travel = "Travel";
        public const string Vrip = "Vrip";
        public const string RouteList = "RouteList";
        public const string CorporateProgram = "CorporateProgram";
        public const string SugarUpdated = "SugarUpdated";
        public const string ContractProgram = "ContractProgram";
        public const string Promotion = "Promotion";
        public const string CallActivity = "CallActivity";
        public const string CustomerDocument = "CustomerDocument";
        public const string Contact = "Contact";
        public const string Note = "Note";

    }
    public class RoleName
    {
        public const string Administrator = "Administrator";
    }

    public static class Constants
    {
        #region "For Pushnotification"
        public static string PushNotificationCertificatePath { get; set; }
        public static string PushNotificationCertificatePassword { get; set; }
        public static string PushNotificationMessage { get; set; }

        public static string IPadApp { get; set; }
        #endregion "For Pushnotification"

        public static string WebServiceUrl { get; set; }
        public static int WebRequestLength { get; set; }
    }

    public class RackDetails
    {
        public const int ParentID = -88;
    }
}
