using Xunit;
using System;
using System.IO;

namespace Common.Tests
{
    public class FileServiceTests
    {
        [Fact]
        public void GetFileByteStream_MappedTypes_ReturnBase64()
        {
            using var dir = new TempDir();
            var productDir = Path.Combine(dir.Path, "Content", "Product");
            Directory.CreateDirectory(productDir);
            File.WriteAllText(Path.Combine(productDir, "foo.txt"), "hello");

            var sut = new FileService();
            var expected = System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes("hello"));
            Assert.Equal(expected, sut.GetFileByteStream("foo.txt", (int)Library.FileType.Product, dir.Path));
        }

        [Fact]
        public void GetFileByteStream_UnmappedType_ReturnsEmpty()
        {
            var sut = new FileService();
            Assert.Equal(string.Empty, sut.GetFileByteStream("foo.txt", 6, "/tmp"));
            Assert.Equal(string.Empty, sut.GetFileByteStream("foo.txt", 99, "/tmp"));
        }

        [Fact]
        public void GetFileByteStream_MissingFile_ReturnsEmpty()
        {
            var sut = new FileService();
            Assert.Equal(string.Empty, sut.GetFileByteStream("nope.txt", (int)Library.FileType.Product, "/tmp"));
        }

        [Fact]
        public void GetFileByteStream_NullFileName_ReturnsEmpty()
        {
            var sut = new FileService();
            Assert.Equal(string.Empty, sut.GetFileByteStream(null, (int)Library.FileType.Product, "/tmp"));
        }

        [Fact]
        public void GetFileByteStream_TraversalBlocked_ReturnsEmpty()
        {
            var sut = new FileService();
            Assert.Equal(string.Empty, sut.GetFileByteStream(@"..\..\secret.txt", (int)Library.FileType.Product, "/tmp"));
            Assert.Equal(string.Empty, sut.GetFileByteStream("folder/file.txt", (int)Library.FileType.Product, "/tmp"));
        }

        [Fact]
        public void GetTemplate_Existing_ReturnsContent()
        {
            var path = Path.GetTempFileName();
            try
            {
                File.WriteAllText(path, "template content");
                var sut = new FileService();
                Assert.Equal("template content", sut.GetTemplate(path));
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void GetTemplate_Missing_ReturnsEmpty()
        {
            var sut = new FileService();
            Assert.Equal(string.Empty, sut.GetTemplate("/nonexistent/path.txt"));
        }
    }

    public class TempDir : IDisposable
    {
        public string Path { get; }

        public TempDir()
        {
            Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path);
        }

        public void Dispose()
        {
            try
            {
                Directory.Delete(Path, true);
            }
            catch
            {
            }
        }
    }
}
