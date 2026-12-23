namespace Common
{
    public interface IFileService
    {
        string? GetTemplate(string? path);
        string? GetFileByteStream(string? fileName, int fileType, string contentRootPath);
    }
}
