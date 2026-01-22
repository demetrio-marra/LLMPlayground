using LLMPlayground.Models;
using OpenAI.Chat;

namespace LLMPlayground.Services
{
    internal interface IChatCompletionParser
    {
        Task<AIResponseModel> Parse(ChatCompletion chatCompletion);
    }
}
