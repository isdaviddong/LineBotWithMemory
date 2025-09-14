using System.ComponentModel;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;

public class ChatGPT
{
    const string OpenAIModel = "👉gpt-4o"; // Model
    const string OpenAIapiKey = "👉sk-proj-U1_________"; //OpenAI API Key

    public string getResponseFromGPT(isRock.LineBot.Event LineEvent, ChatHistory history)
    {
        // Create a new kernel builder
        var builder = Kernel.CreateBuilder().AddOpenAIChatCompletion(OpenAIModel, OpenAIapiKey);
        Kernel kernel = builder.Build();

        // Create chat history 物件，並且加入
        var SysPrompt = @"你是一個 AI助理，可以回答使用者的問題";
        history.AddSystemMessage(SysPrompt);
        history.AddUserMessage(LineEvent.message.text);

        // Enable auto function calling
        OpenAIPromptExecutionSettings openAIPromptExecutionSettings = new()
        {
            ToolCallBehavior = ToolCallBehavior.AutoInvokeKernelFunctions,
        };

        // Get the response from the AI
        var chatCompletionService = kernel.GetRequiredService<IChatCompletionService>();
        var result = chatCompletionService.GetChatMessageContentAsync(
            history,
            executionSettings: openAIPromptExecutionSettings,
            kernel: kernel
        );

        // Return the AI's response
        return result.Result.Content;
    }
}
