namespace LLMPlayground.Configuration
{
    internal class OpenAIConfiguration
    {
        public string Endpoint { get; set; } = string.Empty;
        public string ApiKey { get; set; } = string.Empty;
        public string CoderModel { get; set; } = string.Empty;
        public string ReviewerModel { get; set; } = string.Empty;
        public string SystemPromptFilePath { get; set; } = string.Empty;
        public string Profile { get; set; } = string.Empty;
        public string AgentId { get; set; } = string.Empty;
        public string MCPServerUrl { get; set; } = string.Empty;
        public float? CoderLLMTemperature { get; set; } = 0.6f;
        public float? ReviewerLLMTemperature { get; set; } = 0.6f;
        public IEnumerable<QuestionConfigurationItem> Questions { get; set; } = [];
    }


    class QuestionConfigurationItem
    {
        public string Profile { get; set; } = string.Empty;
        public IEnumerable<string> Questions { get; set; } = Array.Empty<string>();
    }
}
