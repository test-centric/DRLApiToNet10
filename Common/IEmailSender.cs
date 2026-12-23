using System.Net.Mail;

namespace Common
{
    public interface IEmailSender
    {
        bool SendEmail(string strTo, string strSubject, string strBody, Attachment[]? objAttachments, SmtpSettings smtpSettings);
        bool SendEmailAsync(string strTo, string strSubject, string strBody, Attachment[]? objAttachments, SmtpSettings smtpSettings);
    }
}
