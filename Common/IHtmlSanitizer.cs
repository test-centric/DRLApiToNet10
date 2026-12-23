namespace Common
{
    public interface IHtmlSanitizer
    {
        string GetSafeHtml(string? inputText);
        string GetSafeText(string? inputText);
    }
}
