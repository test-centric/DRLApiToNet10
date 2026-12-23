using System;
using System.IO;

namespace Common
{
    public class FileService : IFileService
    {
        public string? GetTemplate(string path)
        {
            try
            {
                return File.ReadAllText(path);
            }
            catch
            {
                return string.Empty;
            }
        }

        public string? GetFileByteStream(string fileName, int fileType, string contentRootPath)
        {
            try
            {
                if (fileName == null)
                {
                    return string.Empty;
                }

                string contentFolder;
                switch (fileType)
                {
                    case 1: // Product
                        contentFolder = "Product";
                        break;
                    case 2: // Customer
                        contentFolder = "Customer";
                        break;
                    case 3: // SalesDocument
                        contentFolder = "SalesDocument";
                        break;
                    case 4: // Category
                        contentFolder = "Category";
                        break;
                    case 5: // BrandStyle
                        contentFolder = "BrandStyle";
                        break;
                    default:
                        return string.Empty;
                }

                string filePath = Path.Combine(contentRootPath, "Content", contentFolder, fileName);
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
