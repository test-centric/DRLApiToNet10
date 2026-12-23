using Newtonsoft.Json;
using System;

namespace Common
{
    public class BaseResponse<T>
    {
        public BaseResponse()
        {
            Error = new Error();
        }

        [JsonProperty("data")]
        public T? Data { get; set; }

        [JsonIgnore]
        private Error? _error;

        [JsonProperty("error")]
        public Error? Error
        {
            get { return _error; }
            set { _error = value; }
        }
        [JsonIgnore]
        public bool IsSuccess { get; set; }

        [JsonIgnore]
        public Exception? exception { get; set; }
    }

    public class Error
    {
        [JsonIgnore]
        private string? _userMessage = string.Empty;

        [JsonProperty("usermessage")]
        public string UserMessage { get { return _userMessage ?? string.Empty; } set { _userMessage = value; } }

        [JsonIgnore]
        private string? _internalMessage = string.Empty;

        [JsonProperty("internalmessage")]
        public string InternalMessage { get { return _internalMessage ?? string.Empty; } set { _internalMessage = value; } }

        [JsonIgnore]
        public Exception? exception { get; set; }
    }
}
