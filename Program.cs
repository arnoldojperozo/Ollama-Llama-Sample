﻿using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Configuration;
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
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appSetting.json", optional: false, reloadOnChange: false)
            .Build();

        var resourceUrl = new Uri(configuration["OllamaHost"] ?? throw new InvalidOperationException("Missing 'OllamaHost' in appSetting.json."));
        var modelName = configuration["OllamaModelName"] ?? throw new InvalidOperationException("Missing 'OllamaModelName' in appSetting.json.");

        //1.- Initialize the Ollama client with the model name and the path to the model endpoint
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