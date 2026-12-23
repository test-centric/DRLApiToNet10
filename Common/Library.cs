using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Mail;
using System.Threading;
using System.Configuration;
#if NETFRAMEWORK
using System.Net.Configuration;
using Microsoft.Security.Application;
#else
using Ganss.Xss;
#endif
using System.IO;
using System.Net;


namespace Common
{
    public static class Library
    {

        public enum ResourceType
        {
            ERP = 1,
            Sugar = 2,
            IOSIpad = 3
        }

        public enum OperationMode
        {
            Add = 0,
            Edit = 1,
            Delete = 2
        }

        public enum ProductDocumentType
        {
            FactSheetImageORPDF = 1,
            ProductImage = 2,
            PDFLink = 3,
            RetailImageName = 4,
            ImpImageName = 5,
            Other = 0
        }

        public enum FileType
        {
            Product = 1,
            Customer = 2,
            SalesDocument = 3,
            Category = 4,
            BrandStyle = 5, 
            Signature = 6,
            CallActivity = 7,
            Sqllite = 8,
            CustomerZip = 9,
            SignatureZip = 10,
            SRCZIP = 11

        }
        public enum BrandStyle
        {
            Brand = 1,
            Style = 1
        }

        public enum UserRole
        {
            TerritotyManager = 1,
            RegionManager = 2,
            ZoneManager = 3,
            KeyAccountManager = 4,
            SalesAministrator = 5,
            SalesHeadNational = 6

        }

        public enum CustomerType
        {
            DistributorDirectCustomer = 1,
            InDirectCustomer = 2
        }

        //public enum SalesType
        //{
        //    CashSale = 1,
        //    RackPOS = 2,
        //    Distributor = 3,
        //    Prebook = 4,
        //    BillThrough = 5,
        //    SuggestedOrder = 6,
        //    DistributerInvoice = 7
        //}

        public enum SalesType
        {
            CashSale = 1,
            Prebook = 2,
            BillThrough = 3,
            SuggestedOrder = 4,
            RackPOS = 5,
            Distributor = 6,
            DistributerInvoice = 7
        }

        public enum NonCashSalesType
        {
            Prebook = 1,
            BillThrough = 2,
            SuggestedOrder = 3
        }

        public enum CallActivityType
        {
            PhoneCall = 1,
            StoreVisit = 2,
            Sales = 3,
            NarrativeWeeklyReport = 4,
            Vacation = 5,
            SickDay = 6


        }
        #if NETFRAMEWORK
        public enum status
        {
            DeActive = 0,
            Active = 1,
            Delete = 2
        }
#else
        public enum Status
        {
            DeActive = 0,
            Active = 1,
            Delete = 2
        }
#endif

        public static string ConvertToTitleCase(string strToConvert)
        {
            CultureInfo cultureInfo = Thread.CurrentThread.CurrentCulture;
            TextInfo textInfo = cultureInfo.TextInfo;
            return textInfo.ToTitleCase(strToConvert.ToLower());

        }

        public static string GetConfigValue(string strKeyValue)
        {
            try
            {
                return Convert.ToString(System.Configuration.ConfigurationManager.AppSettings[strKeyValue]);
            }
            catch
            {
                return null;
            }

        }

        public static string GetTemplate(string strPath)
        {
            try
            {
                return System.IO.File.ReadAllText(strPath);
            }
            catch
            {
                return "";
            }
        }

        public static DateTime GetCurrentCSTTime()
        {
            //TimeZoneInfo cstZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time");
            //DateTime cstTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, cstZone);
            return DateTime.UtcNow;
        }

        public static string GetSafeHtml(string inputText)
        {
#if NETFRAMEWORK
            return Sanitizer.GetSafeHtmlFragment(inputText);
#else
            return new HtmlSanitizer().Sanitize(inputText);
#endif
        }

        public static string GetSafeText(string inputText)
        {
            //return Microsoft.Security.Application.Encoder.HtmlEncode(inputText);
            return inputText;

        }

        public static string GetFileContent(string strPostURL)
        {
            Dictionary<string, object> postParameters = new Dictionary<string, object>();
            postParameters.Add("filename", "People.doc");
            postParameters.Add("fileformat", "doc");
            postParameters.Add("file", new FormUpload.FileParameter(null, "images.jpg", "image/JPEG"));

            string userAgent = "Someone";
#if NETFRAMEWORK
            HttpWebResponse webResponse = FormUpload.MultipartFormDataPost(strPostURL, userAgent, null);
            StreamReader responseReader = new StreamReader(webResponse.GetResponseStream());
            string fullResponse = responseReader.ReadToEnd();
            webResponse.Close();
            return fullResponse;
#else
            using (System.Net.Http.HttpResponseMessage webResponse = FormUpload.MultipartFormDataPost(strPostURL, userAgent, postParameters))
            {
                webResponse.EnsureSuccessStatusCode();
                using (Stream responseStream = webResponse.Content.ReadAsStream())
                using (StreamReader responseReader = new StreamReader(responseStream))
                {
                    return responseReader.ReadToEnd();
                }
            }
#endif
        }

        public static bool SendEmail(string strTo, string strSubject, string strBody, Attachment[] objAttachments)
        {
#if NETFRAMEWORK
            try
            {
                var smtpSection = (SmtpSection)ConfigurationManager.GetSection("system.net/mailSettings/smtp");
                return SendEmail(strTo, strSubject, strBody, objAttachments, new SmtpSettings
                {
                    Host = smtpSection.Network.Host,
                    Port = smtpSection.Network.Port,
                    EnableSsl = smtpSection.Network.EnableSsl,
                    From = smtpSection.From,
                    UserName = smtpSection.Network.UserName,
                    Password = smtpSection.Network.Password,
                    UseDefaultCredentials = smtpSection.Network.DefaultCredentials
                });
            }
            catch
            {
                return false;
            }
#else
            throw new InvalidOperationException("Modern callers must supply SmtpSettings when sending email.");
#endif
        }

        public static bool SendEmail(string strTo, string strSubject, string strBody, Attachment[] objAttachments, SmtpSettings smtpSettings)
        {
            SmtpClient smtpClient = CreateSmtpClient(smtpSettings);
            bool result = false;
            try
            {
                MailMessage mailMessage = new MailMessage();
                if (strTo.Contains(",") || strTo.Contains(";"))
                {
                    if (strTo.Contains(","))
                    {
                        List<string> lstTo = new List<string>();
                        lstTo = strTo.Split(',').ToList();
                        foreach (var item in lstTo)
                        {
                            if (!string.IsNullOrEmpty(item))
                                mailMessage.To.Add(new MailAddress(item.Trim()));
                        }
                    }
                    else if (strTo.Contains(";"))
                    {
                        List<string> lstTo = new List<string>();
                        lstTo = strTo.Split(';').ToList();
                        foreach (var item in lstTo)
                        {
                            if (!string.IsNullOrEmpty(item))
                                mailMessage.To.Add(new MailAddress(item.Trim()));
                        }
                    }
                }
                else
                    mailMessage.To.Add(new MailAddress(strTo.Trim()));

                mailMessage.IsBodyHtml = true;
                mailMessage.Body = strBody;
                mailMessage.Subject = strSubject;
                mailMessage.Priority = MailPriority.Normal;
                if (objAttachments != null && objAttachments.Length > 0)
                {
                    for (int i = 0; i < objAttachments.Length; i++)
                    {
                        if (objAttachments[i] != null)
                        {
                            mailMessage.Attachments.Add(objAttachments[i]);
                        }
                    }
                }

                mailMessage.From = new MailAddress(smtpSettings.From);
                smtpClient.Send(mailMessage);
                result = true;
            }
            catch
            {
            }
            return result;
        }

        public static bool SendEmailAsync(string strTo, string strSubject, string strBody, Attachment[] objAttachments)
        {
#if NETFRAMEWORK
            try
            {
                var smtpSection = (SmtpSection)ConfigurationManager.GetSection("system.net/mailSettings/smtp");
                return SendEmailAsync(strTo, strSubject, strBody, objAttachments, new SmtpSettings
                {
                    Host = smtpSection.Network.Host,
                    Port = smtpSection.Network.Port,
                    EnableSsl = smtpSection.Network.EnableSsl,
                    From = smtpSection.From,
                    UserName = smtpSection.Network.UserName,
                    Password = smtpSection.Network.Password,
                    UseDefaultCredentials = smtpSection.Network.DefaultCredentials
                });
            }
            catch
            {
                return false;
            }
#else
            throw new InvalidOperationException("Modern callers must supply SmtpSettings when sending email.");
#endif
        }

        public static bool SendEmailAsync(string strTo, string strSubject, string strBody, Attachment[] objAttachments, SmtpSettings smtpSettings)
        {
            SmtpClient smtpClient = CreateSmtpClient(smtpSettings);
            bool result = false;
            try
            {
                MailMessage mailMessage = new MailMessage();
                if (strTo.Contains(";"))
                {
                    List<string> lstTo = new List<string>();
                    lstTo = strTo.Split(';').ToList();
                    foreach (var item in lstTo)
                    {
                        if (!string.IsNullOrEmpty(item))
                            mailMessage.To.Add(new MailAddress(item.Trim()));
                    }
                }
                else
                    mailMessage.To.Add(new MailAddress(strTo.Trim()));

                mailMessage.IsBodyHtml = true;
                mailMessage.Body = strBody;
                mailMessage.Subject = strSubject;
                mailMessage.Priority = MailPriority.Normal;
                if (objAttachments != null && objAttachments.Length > 0)
                {
                    for (int i = 0; i < objAttachments.Length; i++)
                    {
                        if (objAttachments[i] != null)
                        {
                            mailMessage.Attachments.Add(objAttachments[i]);
                        }
                    }
                }

                mailMessage.From = new MailAddress(smtpSettings.From);
                smtpClient.SendAsync(mailMessage, null);
                result = true;
            }
            catch
            {
            }
            return result;
        }

        private static SmtpClient CreateSmtpClient(SmtpSettings smtpSettings)
        {
            if (smtpSettings == null)
                throw new ArgumentNullException(nameof(smtpSettings));
            if (string.IsNullOrWhiteSpace(smtpSettings.Host))
                throw new ArgumentException("SMTP host is required.", nameof(smtpSettings));
            if (smtpSettings.Port < 1 || smtpSettings.Port > 65535)
                throw new ArgumentOutOfRangeException(nameof(smtpSettings), "SMTP port must be between 1 and 65535.");
            if (string.IsNullOrWhiteSpace(smtpSettings.From))
                throw new ArgumentException("SMTP sender address is required.", nameof(smtpSettings));

            var smtpClient = new SmtpClient(smtpSettings.Host, smtpSettings.Port)
            {
                EnableSsl = smtpSettings.EnableSsl,
                UseDefaultCredentials = smtpSettings.UseDefaultCredentials
            };
            if (!string.IsNullOrEmpty(smtpSettings.UserName))
                smtpClient.Credentials = new NetworkCredential(smtpSettings.UserName, smtpSettings.Password ?? string.Empty);
            return smtpClient;
        }

        public static string base64Decode(string data)
        {
            byte[] toDecodeByte = Convert.FromBase64String(data);

            System.Text.UTF8Encoding encoder = new System.Text.UTF8Encoding();
            System.Text.Decoder utf8Decode = encoder.GetDecoder();

            int charCount = utf8Decode.GetCharCount(toDecodeByte, 0, toDecodeByte.Length);

            char[] decodedChar = new char[charCount];
            utf8Decode.GetChars(toDecodeByte, 0, toDecodeByte.Length, decodedChar, 0);
            string result = new String(decodedChar);
            return result;
        }

        #if NETFRAMEWORK
        public static string GetFileByteStream(string strFileName, Int32 intFileType)
        {
            try
            {
                string contentRootPath = System.Web.HttpContext.Current.Server.MapPath("~/");
                return GetFileByteStream(strFileName, intFileType, contentRootPath);
            }
            catch
            {
                return null;
            }
        }
#endif

        public static string GetFileByteStream(string strFileName, Int32 intFileType, string contentRootPath)
        {
            try
            {
                if (strFileName == null)
                {
                    return string.Empty;
                }

                string contentFolder;
                switch (intFileType)
                {
                    case (int)Library.FileType.Product:
                        contentFolder = "Product";
                        break;
                    case (int)Library.FileType.Customer:
                        contentFolder = "Customer";
                        break;
                    case (int)Library.FileType.SalesDocument:
                        contentFolder = "SalesDocument";
                        break;
                    case (int)Library.FileType.Category:
                        contentFolder = "Category";
                        break;
                    case (int)Library.FileType.BrandStyle:
                        contentFolder = "BrandStyle";
                        break;
                    default:
                        return string.Empty;
                }

                string filePath = Path.Combine(contentRootPath, "Content", contentFolder, strFileName);
                if (!File.Exists(filePath))
                {
                    return string.Empty;
                }

                return Convert.ToBase64String(File.ReadAllBytes(filePath));
            }
            catch
            {
                return null;
            }
        }

        public static Int32 GetSugarTimeDiff()
        {
            try
            {
                return Convert.ToInt32(ConfigurationManager.AppSettings.GetValues("TimeDifferenceinMinute").FirstOrDefault());
            }
            catch
            {
                return -4;
            }
        }

        public static bool ConvertToBoolean(string value)
        {
            bool returnVal;
            bool.TryParse(value, out returnVal);
            return returnVal;
        }

        public static decimal ConvertToDecimal(string value)
        {
            decimal returnVal;
            decimal.TryParse(value, out returnVal);
            return returnVal;
        }

        public static DateTime ConvertToDateTime(string value)
        {
            DateTime returnVal;
            return DateTime.TryParse(value, out returnVal)?returnVal:default;           
        }

        public static DateTime GetLocalDateFromUTCDate(DateTime UTCDate)
        {
            string loginDate = UTCDate.ToString("u", System.Globalization.CultureInfo.InvariantCulture);
            return DateTime.Parse(loginDate, System.Globalization.CultureInfo.InvariantCulture);
        }

        public static string CheckEscape(string value)
        {
            return (!string.IsNullOrEmpty(value) ? value.Replace("'", "''") : value);
        }
    }
}

