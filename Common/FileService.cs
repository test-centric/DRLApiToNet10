using System;
using System.IO;

namespace Common
{
    public class FileService : IFileService
    {
        public string? GetTemplate(string? path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return string.Empty;
            }

            try
            {
                return File.ReadAllText(path);
            }
            catch
            {
                return string.Empty;
            }
        }

        public string? GetFileByteStream(string? fileName, int fileType, string contentRootPath)
        {
            try
            {
                if (fileName == null)
                {
                    return string.Empty;
                }

                // Path-traversal guard: only bare file names are allowed.
                var sanitized = Path.GetFileName(fileName);
                if (string.IsNullOrEmpty(sanitized) ||
                    !string.Equals(sanitized, fileName, StringComparison.Ordinal))
                {
                    return string.Empty;
                }

                string contentFolder;
                switch (fileType)
                {
                    case (int)Library.FileType.Product:
                        contentFolder = "Product";
                        break;
                    case (int)Library.FileType.Customer:
                        contentFolder = "Customer";
                        break;
                    case (int)Library.FileType.SalesDocument:
                        contentFolder = "SalesDocument";
                        break;
                    case (int)Library.FileType.Category:
                        contentFolder = "Category";
                        break;
                    case (int)Library.FileType.BrandStyle:
                        contentFolder = "BrandStyle";
                        break;
                    default:
                        return string.Empty;
                }

                string filePath = Path.Combine(contentRootPath, "Content", contentFolder, sanitized);
                if (!File.Exists(filePath))
                {
                    return string.Empty;
                }

                return Convert.ToBase64String(File.ReadAllBytes(filePath));
            }
            catch
            {
                return null;
            }
        }
    }
}
