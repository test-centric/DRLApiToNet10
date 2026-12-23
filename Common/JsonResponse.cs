namespace Common
{
    public class JsonResponse
    {
        public bool IsSuccess { get; set; }
        public string? Messages { get; set; }
        public object? ResultData { get; set; }
        public object? ExtraData { get; set; }
    }
}
