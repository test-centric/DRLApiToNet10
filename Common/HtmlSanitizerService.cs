using Ganss.Xss;

namespace Common
{
    public class HtmlSanitizerService : IHtmlSanitizer
    {
        private readonly HtmlSanitizer _sanitizer;

        public HtmlSanitizerService()
        {
            _sanitizer = new HtmlSanitizer();
        }

        public string GetSafeHtml(string? inputText)
        {
            if (string.IsNullOrEmpty(inputText))
            {
                return string.Empty;
            }
            return _sanitizer.Sanitize(inputText);
        }

        public string GetSafeText(string? inputText)
        {
            return inputText ?? string.Empty;
        }
    }
}
