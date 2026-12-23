using Xunit;
using Newtonsoft.Json;

namespace Common.Tests
{
    public class WireContractTests
    {
        [Fact]
        public void BaseResponse_SerializesDataAndError()
        {
            var response = new BaseResponse<string> { Data = "abc", IsSuccess = true };
            var json = JsonConvert.SerializeObject(response);
            Assert.Contains("\"data\":\"abc\"", json);
            Assert.Contains("\"error\"", json);
            Assert.Contains("\"usermessage\"", json);
            Assert.Contains("\"internalmessage\"", json);
            Assert.DoesNotContain("\"IsSuccess\"", json);
            Assert.DoesNotContain("\"exception\"", json);
        }

        [Fact]
        public void Error_ExcludesException()
        {
            var err = new Error { UserMessage = "um", InternalMessage = "im" };
            var json = JsonConvert.SerializeObject(err);
            Assert.Contains("\"usermessage\":\"um\"", json);
            Assert.Contains("\"internalmessage\":\"im\"", json);
            Assert.DoesNotContain("\"exception\"", json);
        }

        [Fact]
        public void JsonResponse_HasExpectedProperties()
        {
            var resp = new JsonResponse { IsSuccess = true, Messages = "m", ResultData = new { Id = 1 }, ExtraData = "x" };
            var json = JsonConvert.SerializeObject(resp);
            Assert.Contains("\"Messages\":\"m\"", json);
        }
    }
}
