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

        /// <summary>
        /// Returns input text unchanged.
        /// </summary>
        /// <remarks>
        /// Legacy behavior: HTML encoding was commented out in original code (558a2d7).
        /// Name is historical — use <see cref="GetSafeHtml"/> for actual HTML sanitization.
        /// </remarks>
        public string GetSafeText(string? inputText)
        {
            return inputText ?? string.Empty;
        }
    }
}
