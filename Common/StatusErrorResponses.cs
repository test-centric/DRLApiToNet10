using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Common
{
    public static class StatusErrorResponses
    {
        public const string ResponseStatus200 = "200";
        public const string ResponseStatus400 = "400";
        public const string ResponseStatus401 = "401";
        public const string ResponseStatus403 = "403";
        public const string ResponseStatus500 = "500";
        public const string CommonErrorMsg = "Something went wrong. Please try again later. ";
        public const string ResponseDateFormat = "MM/dd/yyyy HH:mm:ss";
        public const string ResponseDateFormatInSqlLite = "M/d/yyyy HH:mm:ss tt";
        public const string CallDateFormat = "MM/dd/yyyy";
        public const string ServiceDateFormat = "yyyy-MM-ddTHH:mm:ss";
        public const string ServiceDateFormatRequest = "yyyy-MM-dd";
        public const string CustomerTerritoryChangeMessage = "Customer territory updates required.";
        public const string UserTerritoryChangeMessage = "User territory updates required.";
        public const string ParentTerritoryChangeMessage = "Parent Call Activity updates required.";
    }


}


