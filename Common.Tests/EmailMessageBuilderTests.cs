using Xunit;
using System.Net.Mail;
using System.IO;

namespace Common.Tests
{
    public class EmailMessageBuilderTests
    {
        [Fact]
        public void AddRecipients_Comma_SplitsAndTrims()
        {
            var msg = new MailMessage();
            EmailMessageBuilder.AddRecipients(msg, " a@b.com , c@d.com");
            Assert.Collection(msg.To,
                m => Assert.Equal("a@b.com", m.Address),
                m => Assert.Equal("c@d.com", m.Address));
        }

        [Fact]
        public void AddRecipients_Semicolon_Splits()
        {
            var msg = new MailMessage();
            EmailMessageBuilder.AddRecipients(msg, "a@b.com;c@d.com");
            Assert.Collection(msg.To,
                m => Assert.Equal("a@b.com", m.Address),
                m => Assert.Equal("c@d.com", m.Address));
        }

        [Fact]
        public void AddRecipients_EmptyEntriesSkipped()
        {
            var msg = new MailMessage();
            EmailMessageBuilder.AddRecipients(msg, "a@b.com,,;c@d.com");
            Assert.Collection(msg.To,
                m => Assert.Equal("a@b.com", m.Address),
                m => Assert.Equal("c@d.com", m.Address));
        }

        [Fact]
        public void AddRecipients_Single_NoSeparator()
        {
            var msg = new MailMessage();
            EmailMessageBuilder.AddRecipients(msg, " solo@x.com ");
            var to = Assert.Single(msg.To);
            Assert.Equal("solo@x.com", to.Address);
        }

        [Fact]
        public void AddAttachments_AddsNonNull()
        {
            var msg = new MailMessage();
            var att = new Attachment(new MemoryStream(System.Text.Encoding.UTF8.GetBytes("x")), "f.txt");
            var atts = new Attachment[3];
            atts[1] = att;
            EmailMessageBuilder.AddAttachments(msg, atts);
            Assert.Single(msg.Attachments);
        }

        [Fact]
        public void AddAttachments_Null_DoesNothing()
        {
            var msg = new MailMessage();
            EmailMessageBuilder.AddAttachments(msg, null);
            Assert.Empty(msg.Attachments);
        }
    }
}
