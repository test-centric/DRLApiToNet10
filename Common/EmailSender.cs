using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;

namespace Common
{
    public class EmailSender : IEmailSender
    {
        public bool SendEmail(string strTo, string strSubject, string strBody, Attachment[]? objAttachments, SmtpSettings smtpSettings)
        {
            SmtpClient smtpClient = CreateSmtpClient(smtpSettings);
            bool result = false;
            try
            {
                MailMessage mailMessage = new MailMessage();
                AddRecipients(mailMessage, strTo);

                mailMessage.IsBodyHtml = true;
                mailMessage.Body = strBody;
                mailMessage.Subject = strSubject;
                mailMessage.Priority = MailPriority.Normal;
                AddAttachments(mailMessage, objAttachments);

                mailMessage.From = new MailAddress(smtpSettings.From!);
                smtpClient.Send(mailMessage);
                result = true;
            }
            catch
            {
            }
            return result;
        }

        public bool SendEmailAsync(string strTo, string strSubject, string strBody, Attachment[]? objAttachments, SmtpSettings smtpSettings)
        {
            SmtpClient smtpClient = CreateSmtpClient(smtpSettings);
            bool result = false;
            try
            {
                MailMessage mailMessage = new MailMessage();
                AddRecipients(mailMessage, strTo);

                mailMessage.IsBodyHtml = true;
                mailMessage.Body = strBody;
                mailMessage.Subject = strSubject;
                mailMessage.Priority = MailPriority.Normal;
                AddAttachments(mailMessage, objAttachments);

                mailMessage.From = new MailAddress(smtpSettings.From!);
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
            {
                throw new ArgumentNullException(nameof(smtpSettings));
            }
            if (string.IsNullOrWhiteSpace(smtpSettings.Host))
            {
                throw new ArgumentException("SMTP host is required.", nameof(smtpSettings));
            }
            if (smtpSettings.Port < 1 || smtpSettings.Port > 65535)
            {
                throw new ArgumentOutOfRangeException(nameof(smtpSettings), "SMTP port must be between 1 and 65535.");
            }
            if (string.IsNullOrWhiteSpace(smtpSettings.From))
            {
                throw new ArgumentException("SMTP sender address is required.", nameof(smtpSettings));
            }

            var smtpClient = new SmtpClient(smtpSettings.Host, smtpSettings.Port)
            {
                EnableSsl = smtpSettings.EnableSsl,
                UseDefaultCredentials = smtpSettings.UseDefaultCredentials
            };
            if (!string.IsNullOrEmpty(smtpSettings.UserName))
            {
                smtpClient.Credentials = new NetworkCredential(smtpSettings.UserName, smtpSettings.Password ?? string.Empty);
            }
            return smtpClient;
        }

        private static void AddRecipients(MailMessage mailMessage, string strTo)
        {
            if (strTo.Contains(",") || strTo.Contains(";"))
            {
                char[] separators = { ',', ';' };
                foreach (var item in strTo.Split(separators))
                {
                    if (!string.IsNullOrEmpty(item))
                    {
                        mailMessage.To.Add(new MailAddress(item.Trim()));
                    }
                }
            }
            else
            {
                mailMessage.To.Add(new MailAddress(strTo.Trim()));
            }
        }

        private static void AddAttachments(MailMessage mailMessage, Attachment[]? objAttachments)
        {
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
        }
    }
}
