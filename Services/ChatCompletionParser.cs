using LLMPlayground.Models;
using OpenAI.Chat;
using System.Text.RegularExpressions;

namespace LLMPlayground.Services
{
    internal class ChatCompletionParser : IChatCompletionParser
    {
        private readonly Regex JavascriptCodeRegex = new Regex(@"```\s*javascript\s*(?<code>(?:(?!```)[\s\S])*)\s*```", RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.Multiline);
        private readonly Regex JsonCodeRegex = new Regex(@"```\s*json\s*(?<json>(?:(?!```)[\s\S])*)\s*```", RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.Multiline);
        private readonly Regex ModelThinkingTagsRegex = new Regex("^(?:<think>\\s*(?<thinking>[\\s\\S]*?)\\s*<\\/think>)?\\s*(?<message>[\\s\\S]*)$", RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.Multiline);


        public ChatCompletionParser()
        {
           
        }


        public async Task<AIResponseModel> Parse(ChatCompletion chatCompletion)
        {
            if (chatCompletion == null)
            {
                throw new Exception("Chat completion is null.");
            }

            if (chatCompletion.Content.Count == 0)
            {
                throw new Exception("Chat completion content is empty.");
            }

            var content = chatCompletion.Content[0];
            var messageText = string.Empty;
            var thinkingText = string.Empty;

            if (!string.IsNullOrWhiteSpace(content.Text))
            {
                if (ModelThinkingTagsRegex.IsMatch(content.Text))
                {
                    var match = ModelThinkingTagsRegex.Match(content.Text);
                    thinkingText = match.Groups["thinking"].Value;
                    messageText = match.Groups["message"].Value;
                }
                else
                {
                    messageText = content.Text;
                }
            }
            else
            {
                throw new Exception("Chat completion content is empty.");
            }

            var aIResponseModel = await CreateResponseModel(messageText);
            aIResponseModel.Thinking = thinkingText;
            aIResponseModel.RawResponse = content.Text;

            return await Task.FromResult(aIResponseModel);
        }


        private async Task<AIResponseModel> CreateResponseModel(string responseMessage)
        {
            var responseModel = new AIResponseModel();

            var codeRegexMatch = JavascriptCodeRegex.Match(responseMessage);
            if (codeRegexMatch.Success)
            {
                responseModel.IsCode = true;
                responseModel.CodeToRun = codeRegexMatch.Groups["code"].Value.Trim();
                return responseModel;
            }

            var jsonRegexMatch = JsonCodeRegex.Match(responseMessage);
            if (jsonRegexMatch.Success)
            {
                responseModel.JsonString = jsonRegexMatch.Groups["json"].Value.Trim();
                return responseModel;
            }

            var result = new AIResponseModel
            {
                IsCode = false,
                MessageToTheUser = responseMessage.Trim()
            };

            return await Task.FromResult(result);
        }
    }
}
