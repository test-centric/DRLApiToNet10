using System.Net.Mail;
using System.Threading;
using System.Threading.Tasks;

namespace Common
{
    public interface IEmailSender
    {
        bool SendEmail(string strTo, string strSubject, string strBody, Attachment[]? objAttachments, SmtpSettings smtpSettings);
        bool SendEmailAsync(string strTo, string strSubject, string strBody, Attachment[]? objAttachments, SmtpSettings smtpSettings);
        Task<bool> SendMailAsync(string strTo, string strSubject, string strBody, Attachment[]? objAttachments, SmtpSettings smtpSettings, CancellationToken ct = default);
    }
}
