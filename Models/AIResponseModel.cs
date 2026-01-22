namespace LLMPlayground.Models
{
    internal class AIResponseModel
    {
        public bool IsCode { get; set; }
        public string? MessageToTheUser { get; set; }
        public string? Thinking { get; set; }
        public string? CodeToRun { get; set; }
        public string? JsonString { get; set; }
        public string RawResponse { get; set; } = string.Empty;
    }
}
