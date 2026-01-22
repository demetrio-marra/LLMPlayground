namespace LLMPlayground.Sandbox
{
    internal interface IJSSandbox
    {
        Task<string> RunCode(string agentId, string code);
    }
}
