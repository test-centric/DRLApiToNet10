using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Text;

namespace Common
{
    public class FormUploadClient : IFormUploadClient
    {
        private readonly HttpClient _httpClient;
        private readonly Encoding _encoding = Encoding.UTF8;

        public FormUploadClient(HttpClient httpClient)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        }

        public HttpResponseMessage MultipartFormDataPost(string postUrl, string userAgent, Dictionary<string, object> postParameters)
        {
            if (postParameters == null)
            {
                throw new ArgumentNullException(nameof(postParameters));
            }

            using var content = new MultipartFormDataContent();
            foreach (var param in postParameters)
            {
                if (param.Value is FileParameter fileToUpload)
                {
                    var fileContent = new ByteArrayContent(fileToUpload.File ?? Array.Empty<byte>());
                    fileContent.Headers.TryAddWithoutValidation("Content-Type", fileToUpload.ContentType ?? "application/octet-stream");
                    content.Add(fileContent, param.Key, fileToUpload.FileName ?? param.Key);
                }
                else
                {
                    string value = Convert.ToString(param.Value, CultureInfo.InvariantCulture) ?? string.Empty;
                    content.Add(new StringContent(value, _encoding), param.Key);
                }
            }

            using var request = new HttpRequestMessage(HttpMethod.Post, postUrl);
            if (!string.IsNullOrEmpty(userAgent))
            {
                request.Headers.TryAddWithoutValidation("User-Agent", userAgent);
            }
            request.Content = content;
            return _httpClient.Send(request);
        }
    }

    public class FileParameter
    {
        public byte[]? File { get; set; }
        public string? FileName { get; set; }
        public string? ContentType { get; set; }

        public FileParameter(byte[]? file) : this(file, null) { }
        public FileParameter(byte[]? file, string? filename) : this(file, filename, null) { }
        public FileParameter(byte[]? file, string? filename, string? contenttype)
        {
            File = file;
            FileName = filename;
            ContentType = contenttype;
        }
    }
}
