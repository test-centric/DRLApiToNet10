using Xunit;
using System;
using System.Threading.Tasks;

namespace Common.Tests
{
    public class EmailSenderValidationTests
    {
        private static SmtpSettings Valid() => new()
        {
            Host = "smtp.example.com",
            Port = 587,
            From = "from@example.com",
            EnableSsl = false
        };

        [Fact]
        public void SendEmail_NullSettings_ThrowsArgumentNullException()
        {
            var sut = new EmailSender();
            Assert.Throws<ArgumentNullException>(() => sut.SendEmail("a@b.com", "s", "b", null, null!));
        }

        [Fact]
        public void SendEmail_MissingHost_ThrowsArgumentException()
        {
            var sut = new EmailSender();
            var s = Valid();
            s.Host = "";
            Assert.Throws<ArgumentException>(() => sut.SendEmail("a@b.com", "s", "b", null, s));
        }

        [Fact]
        public void SendEmail_PortZero_ThrowsArgumentOutOfRangeException()
        {
            var sut = new EmailSender();
            var s = Valid();
            s.Port = 0;
            Assert.Throws<ArgumentOutOfRangeException>(() => sut.SendEmail("a@b.com", "s", "b", null, s));
        }

        [Fact]
        public void SendEmail_Port70000_ThrowsArgumentOutOfRangeException()
        {
            var sut = new EmailSender();
            var s = Valid();
            s.Port = 70000;
            Assert.Throws<ArgumentOutOfRangeException>(() => sut.SendEmail("a@b.com", "s", "b", null, s));
        }

        [Fact]
        public void SendEmail_MissingFrom_ThrowsArgumentException()
        {
            var sut = new EmailSender();
            var s = Valid();
            s.From = "";
            Assert.Throws<ArgumentException>(() => sut.SendEmail("a@b.com", "s", "b", null, s));
        }

        [Fact]
        public async Task SendMailAsync_NullSettings_ThrowsArgumentNullException()
        {
            var sut = new EmailSender();
            await Assert.ThrowsAsync<ArgumentNullException>(() => sut.SendMailAsync("a@b.com", "s", "b", null, null!, default));
        }
    }
}
