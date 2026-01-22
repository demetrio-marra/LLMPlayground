using LLMPlayground.Configuration;
using LLMPlayground.Models;
using LLMPlayground.Sandbox;
using OpenAI;
using OpenAI.Chat;
using System.ClientModel;
using System.Text.Json.Serialization;

namespace LLMPlayground.Services
{
    internal class MyOpenAIPlayground
    {
        private readonly OpenAIConfiguration _configuration;
        private readonly IJSSandbox _jSSandbox;
        private readonly IChatCompletionParser _chatCompletionParser;
        private readonly StateObject _stateObject;
        private const string Qwen3SingleTokenSeparator = "================================================================";
        private const int HeaderLabelTotalWidth = 50;
        

        public MyOpenAIPlayground(OpenAIConfiguration configuration,
            IJSSandbox jSSandbox,
            IChatCompletionParser chatCompletionParser)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            _jSSandbox = jSSandbox;
            _chatCompletionParser = chatCompletionParser;
            _stateObject = new StateObject();
        }

        public async Task Run()
        {
            var test_prompts_battery = _configuration.Questions
                .FirstOrDefault(q => q.Profile == _configuration.Profile)?
                .Questions
                .ToArray() ?? Array.Empty<string>();

            var reviewsList = new List<UserReviews>();

            ChatClient client = new(
                model: _configuration.CoderModel,
                credential: new ApiKeyCredential(_configuration.ApiKey),
                options: new OpenAIClientOptions()
                {
                    Endpoint = new Uri(_configuration.Endpoint)
                }
            );

            var toolsFileContent = await LoadProfileFile();
            var revisoreSystemPrompt = File.ReadAllText("reviewer-system-prompt.txt");
            revisoreSystemPrompt = revisoreSystemPrompt.Replace("<!apis_list>", toolsFileContent);
            revisoreSystemPrompt = revisoreSystemPrompt.Replace("{current_date}", DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ"));

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Welcome to the LLM Playground!\n");
            PrintAlignedLabelValue("Selected profile: ", _configuration.Profile);
            PrintAlignedLabelValue("Provider: ", Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT")!);
            PrintAlignedLabelValue("Coder Model: ", _configuration.CoderModel);
            PrintAlignedLabelValue("Reviewer Model: ", _configuration.ReviewerModel);

            var enableAutoTest = false;
            Console.Write("\n\nEnable autoTest mode? (y/n): ");
            if (Console.ReadKey().Key == ConsoleKey.Y)
            {
                enableAutoTest = true;
                Console.WriteLine();
            }

            

            while (true)
            {
                var revisoreChat = new List<ChatMessage>();
                revisoreChat.Add(ChatMessage.CreateSystemMessage(revisoreSystemPrompt));

                if (_stateObject.ReviewerHints != null && _stateObject.ReviewerHints.Length > 0)
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine($"\n\nCurrent suggestions:\n- {string.Join("\n- ", _stateObject.ReviewerHints)}");
                    Console.ResetColor();
                }

                if (enableAutoTest)
                {
                    Console.WriteLine($"AUTOTEST MODE ENABLED. Step {_stateObject.Step + 1}/{test_prompts_battery.Length}, Turn {_stateObject.Turn}");
                }

                if (_stateObject.RequiresInput)
                {
                    string? userInput = null;
                    if (!enableAutoTest)
                    {
                        Console.WriteLine("\n\nPress CTRL+C to exit or type /clear to clear the chat.");
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write("You: ");
                        userInput = Console.ReadLine();
                        Console.ResetColor();
                        if (string.IsNullOrWhiteSpace(userInput))
                        {
                            continue;
                        }
                        if (string.Equals(userInput, "/clear", StringComparison.OrdinalIgnoreCase))
                        {
                            _stateObject.Reset();
                            revisoreChat.Clear();
                            revisoreChat.Add(ChatMessage.CreateSystemMessage(revisoreSystemPrompt));
                            continue;
                        }
                    }
                    else
                    {
                        if (_stateObject.Step > (test_prompts_battery.Length - 1))
                        {
                            Console.WriteLine("AUTOTEST COMPLETED.");
                            break;
                        }
                        Console.WriteLine("\n\nPress CTRL+C to exit.");
                        userInput = test_prompts_battery[_stateObject.Step];
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"AUTOTEST: {userInput}");
                        Console.ResetColor();
                    }

                    _stateObject.UserRequest = userInput;
                }

                Console.WriteLine("\n\nWaiting for Bot response...\n");

                AIResponseModel coderResponseModel;
                ChatTokenUsage coderUsage;
                var coderChat = await RebuildCoderChat();
                var stopwatch = new System.Diagnostics.Stopwatch();
                stopwatch.Start();
                try
                {
                    var coderChatCompletionResult = await client.CompleteChatAsync(coderChat, new ChatCompletionOptions
                    {
                        Temperature = _configuration.CoderLLMTemperature
                    });
                    stopwatch.Stop();
                    var coderChatCompletion = coderChatCompletionResult.Value;

                    coderUsage = coderChatCompletion.Usage;
                    PrintUsage(coderUsage, stopwatch.Elapsed.TotalSeconds);

                    coderResponseModel = await _chatCompletionParser.Parse(coderChatCompletion);
                }
                catch (Exception ex)
                {
                    PrintError($"\nSYSTEM MESSAGE: An error occurred while communicating with the Bot: {ex.Message}\n");
                    _stateObject.Reset();
                    revisoreChat.Clear();
                    revisoreChat.Add(ChatMessage.CreateSystemMessage(revisoreSystemPrompt));
                    continue;
                }
                finally
                {
                    stopwatch.Stop();
                }

                if (!coderResponseModel.IsCode)
                {
                    PrintError($"\n\nBot did not return code to execute. Message to user: {coderResponseModel.MessageToTheUser}");
                    _stateObject.Reset();
                    revisoreChat.Clear();
                    revisoreChat.Add(ChatMessage.CreateSystemMessage(revisoreSystemPrompt));
                    continue;
                }
                

                if (!string.IsNullOrWhiteSpace(coderResponseModel.Thinking))
                {
                    Console.WriteLine("\n\nBot thinking:");
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine($"{coderResponseModel.Thinking}");
                    Console.ResetColor();
                }


                // code only
                Console.WriteLine("\n\nBot has decided to run some code:");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"{coderResponseModel.CodeToRun}");
                Console.ResetColor();

                PrintAgentAction("Executing code...");

                string? executionResult = null;
                try
                {
                    executionResult = await _jSSandbox.RunCode(_configuration.AgentId, coderResponseModel.CodeToRun);
                    Console.WriteLine($"\n\nCode Execution Result:");
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Console.WriteLine($"{executionResult}");
                    Console.ResetColor();
                }
                // tip: dobbiamo intercettare gli errori della process.Start e trattarli diversamente da exit code != 0
                catch (Exception ex)
                {
                    PrintError($"\n\nError during code execution: {ex.Message}");
                    executionResult = $"Error during code execution: {ex.Message}";
                }

                if (!enableAutoTest)
                {
                    Console.Write("\n\nPress any key to send Code Execution Result for Review...");
                    var keyx = Console.ReadKey();
                }
                Console.WriteLine("\nSending request to Reviewer Agent...");

                var revisoreClient = new ChatClient(
                    model: _configuration.ReviewerModel,
                    credential: new ApiKeyCredential(_configuration.ApiKey),
                    options: new OpenAIClientOptions()
                    {
                        Endpoint = new Uri(_configuration.Endpoint)
                    }
                );

                RevisoreResponseDTO? revisoreResponseModel = null;
                try
                {
                    var messageToReviewer = $"Here is the generated code:\n{coderResponseModel.RawResponse}\n\n{Qwen3SingleTokenSeparator}\nHere is the result of its execution:\n{executionResult}";
                    if (_stateObject.ReviewerHints != null && _stateObject.ReviewerHints.Length > 0)
                    {
                        messageToReviewer += $"\n\n{Qwen3SingleTokenSeparator}\nPrevious hints:\n- {string.Join("\n- ", _stateObject.ReviewerHints)}";
                    }
                    revisoreChat.Add(ChatMessage.CreateUserMessage(messageToReviewer));
                    var revisoreStopwatch = new System.Diagnostics.Stopwatch();
                    revisoreStopwatch.Start();
                    var revisoreResponse = await revisoreClient.CompleteChatAsync(revisoreChat, new ChatCompletionOptions
                    {
                        Temperature = _configuration.ReviewerLLMTemperature
                    });
                    revisoreStopwatch.Stop();
                    var revisoreCompletion = revisoreResponse.Value;
                    var revisoreResponseText = revisoreCompletion.Content[0].Text.Trim();
                    revisoreChat.Add(ChatMessage.CreateAssistantMessage(revisoreResponseText));

                    var revisoreParsed = await _chatCompletionParser.Parse(revisoreCompletion);

                    revisoreResponseModel = System.Text.Json.JsonSerializer.Deserialize<RevisoreResponseDTO>(revisoreParsed.JsonString);
                    if (revisoreResponseModel == null)
                    {
                        throw new Exception("Failed to parse Reviewer Bot response.");
                    }

                    PrintUsage(revisoreCompletion.Usage, revisoreStopwatch.Elapsed.TotalSeconds);
                    PrintReviewerAnalysis(revisoreResponseModel.ToString());
                }
                catch (Exception ex)
                {
                    PrintError($"\nSYSTEM MESSAGE: An error occurred while communicating with the Reviewer Bot: {ex.Message}\n");
                }



                Console.WriteLine($"\n\nAUTOTEST MODE ENABLED");
                Console.Write("Rate the Coder output (+/-): ");
                var coderOk = false;
                if (EnsureBoolChoise() == '+')
                {
                    coderOk = true;
                }
                Console.WriteLine($"\nYou rated the Coder output as: {(coderOk ? "OK" : "NOT OK")}\n");
                Console.Write("Rate the Reviewer analysis (+/-): ");
                var reviewerOk = false;
                if (EnsureBoolChoise() == '+')
                {
                    reviewerOk = true;
                }
                Console.WriteLine($"\nYou rated the Reviewer analysis as: {(reviewerOk ? "OK" : "NOT OK")}\n");

                Console.Write("Provide a comment about this turn or press enter to skip: ");
                var review = Console.ReadLine();
                var humanReview = new UserReviews
                {
                    Step = _stateObject.Step + 1,
                    TurnInStep = _stateObject.Turn,
                    Question = test_prompts_battery[_stateObject.Step],
                    GeneratedCode = coderResponseModel.CodeToRun!,
                    ExecutionResult = executionResult ?? string.Empty,
                    ReviewerAnalysis = revisoreResponseModel?.message ?? string.Empty,
                    HumanReview = $"Coder: {coderOk}. Reviewer: {reviewerOk}. Comments: {review}",
                    Hints = revisoreResponseModel?.hints
                };

                reviewsList.Add(humanReview);
                Console.WriteLine("Review saved.\n");

                Console.Write("Press (-) to try again this turn, (+) to proceed to next step, (x) to exit to summary: ");
                var key = EnsureBoolChoise("-+x");
                if (key == '-')
                {
                    Console.WriteLine("\nProceeding to next turn...");
                    _stateObject.NextTurn(revisoreResponseModel?.hints ?? Array.Empty<string>(), coderResponseModel.RawResponse);
                }
                else if (key == 'x')
                {
                    Console.WriteLine("\nQuitting...");
                    break;
                }
                else
                {
                    Console.WriteLine("\nNext step...");
                    _stateObject.NextStep();
                    revisoreChat.Clear();
                    revisoreChat.Add(ChatMessage.CreateSystemMessage(revisoreSystemPrompt));

                    if (!enableAutoTest)
                    {
                        _stateObject.Reset();
                        revisoreChat.Clear();
                        revisoreChat.Add(ChatMessage.CreateSystemMessage(revisoreSystemPrompt));
                    }
                }
            } // end while


            if (enableAutoTest)
            {
                var reviewsJson = string.Join(Environment.NewLine, reviewsList.Select(r => r.ToString()));
                Console.WriteLine("\n\nAUTOTEST REVIEWS SUMMARY:\n");
                Console.WriteLine(reviewsJson);
                Console.Write("\n\nSave reviews to file? (y/n): ");
                var saveToFileKey = Console.ReadKey().KeyChar;
                if (saveToFileKey == 'y' || saveToFileKey == 'Y')
                {
                    await SaveReviewsToFile(reviewsList);
                }
            }
        }


        void PrintUsage(ChatTokenUsage usage, double? totalElapsed = null)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"\n\n[Usage] Prompt Tokens: {usage.InputTokenCount}, Completion Tokens: {usage.OutputTokenCount}, Total Tokens: {usage.TotalTokenCount}");
            if (totalElapsed.HasValue)
            {
                Console.WriteLine($"[Timing] Total Elapsed Time: {totalElapsed.Value:F2} seconds");
            }
            Console.ResetColor();
        }


        void PrintError(string errorMessage)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(errorMessage);
            Console.ResetColor();
        }


        void PrintAgentAction(string action)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"\n\n[Agent Action] {action}");
            Console.ResetColor();
        }

        void PrintReviewerAnalysis(string action)
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine($"\n\n[Reviewer Analysis]\n{action}\n\n");
            Console.ResetColor();
        }

        void PrintAlignedLabelValue(string label, string? value)
        {
            value ??= string.Empty;
            var paddingWidth = Math.Max(HeaderLabelTotalWidth - label.Length, value.Length);
            Console.WriteLine(label + value.PadLeft(paddingWidth));
        }


        private async Task<string> GenerateCoderPrompt(string[]? hints = null)
        {
            var systemMessageText = await File.ReadAllTextAsync(_configuration.SystemPromptFilePath);

            var toolsFileContent = await LoadProfileFile();

            var completeSystemPrompt = systemMessageText;

            if (hints != null && hints.Length > 0)
            {
                var hintsList = hints.ToList();
                
                hintsList.Insert(0, "Apply every reviewer hint literally before resuming the workflow.");

                completeSystemPrompt = completeSystemPrompt.Replace("<!hints>", "- " + string.Join("\n- ", hintsList));
            }
            else
            {
                completeSystemPrompt = completeSystemPrompt.Replace("<!hints>", "- No hints yet.");
            }

            completeSystemPrompt = completeSystemPrompt.Replace("<!apis_list>", toolsFileContent);
            completeSystemPrompt = completeSystemPrompt.Replace("{current_date}", DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ"));

            return completeSystemPrompt;
        }

        private async Task<string> LoadProfileFile()
        {
            var toolsFilePath = Path.Combine("./Profiles", _configuration.Profile + ".ts");
            if (!File.Exists(toolsFilePath))
            {
                throw new Exception($"Tools file not found: {toolsFilePath}");
            }
            var toolsFileContent = await File.ReadAllTextAsync(toolsFilePath);

            return toolsFileContent;
        }


        private async Task<IEnumerable<ChatMessage>> RebuildCoderChat()
        {
            var reviewerHints = _stateObject.ReviewerHints;
            var userMessage = _stateObject.UserRequest;
            var systemPrompt = await GenerateCoderPrompt();
            var chat = new List<ChatMessage>();
            chat.Add(ChatMessage.CreateSystemMessage(systemPrompt));
            chat.Add(ChatMessage.CreateUserMessage(userMessage));
            if (reviewerHints != null && reviewerHints.Length > 0)
            {
                chat.Add(ChatMessage.CreateUserMessage($"Further hints:\n- {string.Join("\n- ", reviewerHints)}"));
            }

            return chat;
        }


        private char EnsureBoolChoise(string allowedKeys = "+-")
        {
            var ak = allowedKeys.ToHashSet();

            ConsoleKeyInfo c = Console.ReadKey();
            while (!ak.Contains(c.KeyChar))
            {
                Console.Write($"\nPlease Select {allowedKeys}: ");
                c = Console.ReadKey();
            }
            return c.KeyChar;
        }


        private class StateObject
        {
            /// <summary>
            /// Always 1 if autotest disabled
            /// </summary>
            public int Step { get; private set; } = 0;

            public int Turn { get; private set; } = 1;

            public string[] ReviewerHints { get; private set; } = Array.Empty<string>();

            public string? UserRequest { get; set; } = null;

            public bool RequiresInput { get => UserRequest == null; }

            public string? LastGeneratedCode { get; set; }


            public override string ToString()
            {
                return $"Step {Step}, Turn {Turn}";
            }


            public void Reset()
            {
                Step = 0;
                Turn = 1;
                ReviewerHints = Array.Empty<string>();
                UserRequest = null;
                LastGeneratedCode = null;
                Console.WriteLine("State resetted.");
            }


            public void NextStep()
            {
                Step++;
                Turn = 1;
                ReviewerHints = Array.Empty<string>();
                UserRequest = null;
                LastGeneratedCode = null;
            }

            public void NextTurn(string[] hints, string lastGeneratedCode)
            {
                Turn++;
                LastGeneratedCode = lastGeneratedCode;
                ReviewerHints = hints;
            }
        }

        private async Task SaveReviewsToFile(List<UserReviews> reviewsList)
        {
            var run = new RunResultDTO
            {
                Profile = _configuration.Profile,
                InferenceProvider = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "unknown",
                CoderModelName = _configuration.CoderModel,
                CoderModelSystemPrompt = await File.ReadAllTextAsync(_configuration.SystemPromptFilePath),
                CoderModelTemperature = _configuration.CoderLLMTemperature,
                ReviewerModelName = _configuration.ReviewerModel,
                ReviewerModelSystemPrompt = await File.ReadAllTextAsync("reviewer-system-prompt.txt"),
                ReviewerModelTemperature = _configuration.ReviewerLLMTemperature,
                UserReviews = reviewsList

            };

            var reviewsJson = System.Text.Json.JsonSerializer.Serialize(run, new System.Text.Json.JsonSerializerOptions
            {
                WriteIndented = true
            });

            var fileName = $"reviews_{DateTime.UtcNow.ToString("yyyyMMdd_HHmmss")}_{run.Profile}.json";
            await File.WriteAllTextAsync(fileName, reviewsJson);

            Console.WriteLine($"\n\nReviews saved to file: {Path.GetFullPath(fileName)}");
        }


        private class UserReviews
        {
            public int Step { get; set; }
            public int TurnInStep { get; set; }
            public string[]? Hints { get; set; }
            public string Question { get; set; } = string.Empty;
            public string GeneratedCode { get; set; } = string.Empty;
            public string ExecutionResult { get; set; } = string.Empty;
            public string ReviewerAnalysis { get; set; } = string.Empty;
            public string HumanReview { get; set; } = string.Empty;

            public override string ToString()
            {
                return $"Step: {Step}, TurnInStep: {TurnInStep}. HumanReview: {HumanReview}";
            }
        }

        private class RunResultDTO 
        {
            [JsonPropertyName("profile")]
            public string Profile { get; set; } = string.Empty;

            [JsonPropertyName("inference_provider")]
            public string InferenceProvider { get; set; } = string.Empty;

            [JsonPropertyName("coder_model_name")]
            public string CoderModelName { get; set; } = string.Empty;

            [JsonPropertyName("coder_model_system_prompt")]
            public string CoderModelSystemPrompt { get; set; } = string.Empty;

            [JsonPropertyName("coder_model_temperature")]
            public float? CoderModelTemperature { get; set; } = 0;

            [JsonPropertyName("reviewer_model_name")]
            public string ReviewerModelName { get; set; } = string.Empty;

            [JsonPropertyName("reviewer_model_system_prompt")]
            public string ReviewerModelSystemPrompt { get; set; } = string.Empty;

            [JsonPropertyName("reviewer_model_temperature")]
            public float? ReviewerModelTemperature { get; set; } = 0;

            [JsonPropertyName("user_reviews")]
            public IEnumerable<UserReviews> UserReviews { get; set; } = [];
        }


        private class ProfileClassFileContent
        {
            public string className { get; set; } = string.Empty;
            public string fileContent { get; set; } = string.Empty;
        }
    }
}
