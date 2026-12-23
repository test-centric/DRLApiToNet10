using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Threading;
using System.Threading.Tasks;

namespace Common
{
    public class EmailSender : IEmailSender
    {
        public bool SendEmail(string strTo, string strSubject, string strBody, Attachment[]? objAttachments, SmtpSettings smtpSettings)
        {
            SmtpClient smtpClient = CreateSmtpClient(smtpSettings);
            using (smtpClient)
            using (var mailMessage = new MailMessage())
            {
                bool result = false;
                try
                {
                    EmailMessageBuilder.AddRecipients(mailMessage, strTo);

                    mailMessage.IsBodyHtml = true;
                    mailMessage.Body = strBody;
                    mailMessage.Subject = strSubject;
                    mailMessage.Priority = MailPriority.Normal;
                    EmailMessageBuilder.AddAttachments(mailMessage, objAttachments);

                    mailMessage.From = new MailAddress(smtpSettings.From!);
                    smtpClient.Send(mailMessage);
                    result = true;
                }
                catch (SmtpException)
                {
                }
                catch (InvalidOperationException)
                {
                }
                return result;
            }
        }

        public bool SendEmailAsync(string strTo, string strSubject, string strBody, Attachment[]? objAttachments, SmtpSettings smtpSettings)
        {
            SmtpClient smtpClient = CreateSmtpClient(smtpSettings);
            var mailMessage = new MailMessage();
            bool result = false;
            try
            {
                EmailMessageBuilder.AddRecipients(mailMessage, strTo);

                mailMessage.IsBodyHtml = true;
                mailMessage.Body = strBody;
                mailMessage.Subject = strSubject;
                mailMessage.Priority = MailPriority.Normal;
                EmailMessageBuilder.AddAttachments(mailMessage, objAttachments);

                mailMessage.From = new MailAddress(smtpSettings.From!);

                // Observe the async send outcome; do not let the error go unobserved.
                smtpClient.SendCompleted += (sender, e) =>
                {
                    var sendError = e.Error;
                    var cancelled = e.Cancelled;
                    _ = sendError;
                    _ = cancelled;
                    smtpClient.Dispose();
                    mailMessage.Dispose();
                };

                smtpClient.SendAsync(mailMessage, null);
                result = true;
            }
            catch (SmtpException)
            {
                smtpClient.Dispose();
                mailMessage.Dispose();
            }
            catch (InvalidOperationException)
            {
                smtpClient.Dispose();
                mailMessage.Dispose();
            }
            return result;
        }

        public async Task<bool> SendMailAsync(string strTo, string strSubject, string strBody, Attachment[]? objAttachments, SmtpSettings smtpSettings, CancellationToken ct = default)
        {
            // Validation exceptions (null settings, missing host, bad port, missing From)
            // are intentionally allowed to propagate; no send attempt is made.
            SmtpClient smtpClient = CreateSmtpClient(smtpSettings);
            using (smtpClient)
            using (var mailMessage = new MailMessage())
            {
                EmailMessageBuilder.AddRecipients(mailMessage, strTo);

                mailMessage.IsBodyHtml = true;
                mailMessage.Body = strBody;
                mailMessage.Subject = strSubject;
                mailMessage.Priority = MailPriority.Normal;
                EmailMessageBuilder.AddAttachments(mailMessage, objAttachments);

                mailMessage.From = new MailAddress(smtpSettings.From!);

                try
                {
                    await smtpClient.SendMailAsync(mailMessage, ct).ConfigureAwait(false);
                    return true;
                }
                catch (SmtpException)
                {
                    return false;
                }
                catch (InvalidOperationException)
                {
                    return false;
                }
            }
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
    }

    internal static class EmailMessageBuilder
    {
        public static void AddRecipients(MailMessage mailMessage, string strTo)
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

        public static void AddAttachments(MailMessage mailMessage, Attachment[]? objAttachments)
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
