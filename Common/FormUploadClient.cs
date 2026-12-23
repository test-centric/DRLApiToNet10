using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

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

        /// <summary>
        /// Asynchronously posts multipart form data.
        /// </summary>
        /// <remarks>The caller owns disposal of the returned <see cref="HttpResponseMessage"/>.</remarks>
        public Task<HttpResponseMessage> MultipartFormDataPostAsync(string postUrl, string userAgent, Dictionary<string, object> postParameters, CancellationToken ct = default)
        {
            if (postParameters == null)
            {
                throw new ArgumentNullException(nameof(postParameters));
            }

            var content = new MultipartFormDataContent();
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

            var request = new HttpRequestMessage(HttpMethod.Post, postUrl);
            if (!string.IsNullOrEmpty(userAgent))
            {
                request.Headers.TryAddWithoutValidation("User-Agent", userAgent);
            }
            request.Content = content;
            return _httpClient.SendAsync(request, ct);
        }
    }
}
