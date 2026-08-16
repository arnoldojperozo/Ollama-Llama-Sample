using System.Diagnostics.CodeAnalysis;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.Ollama;
using OllamaSharp;


public static class OllamaSemanticKernelDemo
{
    /// Experimental feature warning code in the Microsoft Semantic Kernel SDK for .NET.
    /// It flags preview AI connectors or APIs that may change
    [Experimental("SKEXP0070")]
    public static async Task Main(string[] args)
    {
        //1.- Initialize the Ollama client with the model name and the path to the model endpoint
        var resourceUrl = new Uri("http://deb-homeserver:11434");
        var modelName = "llama3.2:3b";
        using var ollamaClient = new OllamaApiClient(resourceUrl, modelName);
        
        //2.- Create a Chat service from Ollama client
        var chatService = ollamaClient.AsChatCompletionService();

        //3.- Define AI's Role/Behaviour via system message
        var chatHistory = new ChatHistory("You are a helpful assistant expert in Comic Books.");

        //4.- Initialize the conversation with a user message
        chatHistory.AddUserMessage("Can you tell me about the amazing spiderman comic book series?");
        OutputLastMessage(chatHistory);

        //5.- Get the AI's response
        var response = await chatService.GetChatMessageContentAsync(chatHistory);
        chatHistory.Add(response);
        OutputLastMessage(chatHistory);

        //Folow Up question
        chatHistory.AddUserMessage("Can you tell me more about fantastic four arc enemies?");
        OutputLastMessage(chatHistory);

        response = await chatService.GetChatMessageContentAsync(chatHistory);
        chatHistory.Add(response);
        OutputLastMessage(chatHistory);
    }

    private static void OutputLastMessage(ChatHistory chatHistory)
    {
        var lastMessage = chatHistory.Last();
        if (lastMessage is not null)
        {
            Console.WriteLine($"[{lastMessage.Role}] {lastMessage.Content}");
        }
    }
}