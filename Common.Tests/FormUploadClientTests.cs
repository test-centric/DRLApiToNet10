using Xunit;
using System.Net;
using System.Net.Http;
using System.IO;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Common.Tests
{
    public class FakeHandler : HttpMessageHandler
    {
        public HttpRequestMessage? LastRequest { get; private set; }
        public string? LastRequestBody { get; private set; }
        public HttpResponseMessage Response { get; set; } = new HttpResponseMessage(HttpStatusCode.OK);

        protected override HttpResponseMessage Send(HttpRequestMessage request, CancellationToken ct)
        {
            LastRequest = request;
            LastRequestBody = request.Content is not null ? request.Content.ReadAsStringAsync(ct).Result : null;
            return Response;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            LastRequest = request;
            LastRequestBody = request.Content is not null ? request.Content.ReadAsStringAsync(ct).Result : null;
            return Task.FromResult(Response);
        }
    }

    public class FormUploadClientTests
    {
        [Fact]
        public async Task Sync_PostsMultipart()
        {
            var handler = new FakeHandler();
            using var client = new HttpClient(handler);
            var sut = new FormUploadClient(client);
            var parms = new Dictionary<string, object>
            {
                { "filename", "People.doc" },
                { "fileformat", "doc" },
                { "file", new FileParameter(System.Text.Encoding.UTF8.GetBytes("bytes"), "images.jpg", "image/JPEG") },
            };

            var resp = sut.MultipartFormDataPost("http://example.com/upload", "Someone", parms);

            Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
            Assert.NotNull(handler.LastRequest);
            Assert.Equal("Someone", handler.LastRequest!.Headers.UserAgent.ToString());
            Assert.Contains("multipart/form-data", handler.LastRequest!.Content!.Headers.ContentType!.MediaType);
            Assert.Contains("filename", handler.LastRequestBody);
            Assert.Contains("images.jpg", handler.LastRequestBody);
        }

        [Fact]
        public async Task Async_PostsMultipart()
        {
            var handler = new FakeHandler();
            using var client = new HttpClient(handler);
            var sut = new FormUploadClient(client);
            var parms = new Dictionary<string, object>
            {
                { "filename", "People.doc" },
                { "file", new FileParameter(System.Text.Encoding.UTF8.GetBytes("bytes"), "images.jpg", "image/JPEG") },
            };

            var resp = await sut.MultipartFormDataPostAsync("http://example.com/upload", "Someone", parms);

            Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
            Assert.NotNull(handler.LastRequest);
        }
    }
}
