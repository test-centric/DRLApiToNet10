using Xunit;

namespace Common.Tests
{
    public class EmailSenderTests
    {
        private static SmtpSettings Valid() => new()
        {
            Host = "smtp.example.com",
            Port = 587,
            From = "from@example.com",
            EnableSsl = false
        };

        [Fact]
        public void SendEmail_InvalidRecipient_ReturnsFalse_NoThrow()
        {
            var sut = new EmailSender();
            var s = Valid();
            // Invalid email address → FormatException from MailAddress constructor
            // Legacy contract: any failure returns false, never throws
            var result = sut.SendEmail("not-an-email", "s", "b", null, s);
            Assert.False(result);
        }

        [Fact]
        public void SendEmail_ValidSettings_ReturnsFalse_NoNetwork()
        {
            var sut = new EmailSender();
            var s = Valid();
            // No real SMTP server → connection failure → false
            var result = sut.SendEmail("to@example.com", "s", "b", null, s);
            Assert.False(result);
        }

        [Fact]
        public async System.Threading.Tasks.Task SendMailAsync_InvalidRecipient_ReturnsFalse_NoThrow()
        {
            var sut = new EmailSender();
            var s = Valid();
            var result = await sut.SendMailAsync("not-an-email", "s", "b", null, s, default);
            Assert.False(result);
        }
    }
}
