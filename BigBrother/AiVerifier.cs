using System.Buffers;
using System.Text.Json;
using Android.Util;
using OpenAI;
using OpenAI.Chat;

namespace BigBrother;

public class AiVerifier
{
    private readonly ChatEndpoint _client;

    private readonly Message _taskMessage;
    
    public string Model { get; set; } = "gpt-3.5-turbo-16k";
    
    public AiVerifier(ChatEndpoint client, string task)
    {
        _client = client;
        _taskMessage = new Message(Role.System, task);
    }

    public async Task<bool> Verify(string text)
    {
        JsonElement result = (await _client.GetCompletionAsync(new ChatRequest([
            _taskMessage,
            new Message(Role.User, text)
        ], Model))).FirstChoice.Message.Content;
        return result.GetString()?.ToLower() == "true";
    }
}