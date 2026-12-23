using System.Collections.Generic;
using System.Net.Http;

namespace Common
{
    public interface IFormUploadClient
    {
        HttpResponseMessage MultipartFormDataPost(string postUrl, string userAgent, Dictionary<string, object> postParameters);
    }
}
