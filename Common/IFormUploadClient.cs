using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Common
{
    public interface IFormUploadClient
    {
        HttpResponseMessage MultipartFormDataPost(string postUrl, string userAgent, Dictionary<string, object> postParameters);

        Task<HttpResponseMessage> MultipartFormDataPostAsync(string postUrl, string userAgent, Dictionary<string, object> postParameters, CancellationToken ct = default);
    }
}
