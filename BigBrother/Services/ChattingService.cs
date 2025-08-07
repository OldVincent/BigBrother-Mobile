using System.Runtime.CompilerServices;
using _Microsoft.Android.Resource.Designer;
using Android.Media;
using OpenAI;
using OpenAI.Chat;

namespace BigBrother.Services;

public class ChattingService : Service<ChattingService>
{
    private const string Key = "";
    
    private ChatEndpoint _client = null!;
    
    private MediaPlayer _invokingSound = null!;
    
    public override Task Initialize()
    {
        _client = new OpenAIClient(new OpenAIAuthentication(Key)).ChatEndpoint;
        _invokingSound = MediaPlayer.Create(
            BigBrotherApplication.Instance, 
            ResourceConstant.Raw.keyboard_sound)!;
        return Task.CompletedTask;
    }

    private void StartInvokingSound()
    {
        if (!_invokingSound.IsPlaying)
            _invokingSound.Start();
    }

    private void StopInvokingSound()
    {
        if (_invokingSound.IsPlaying)
            _invokingSound.Stop();
    }
    
    public override ValueTask DisposeAsync()
    {
        return ValueTask.CompletedTask;
    }
    
    private IAsyncEnumerable<ChatResponse> StreamingSendMessage(
        IEnumerable<Message> history, IEnumerable<Tool> tools, CancellationToken token = default)
    {
        return _client.StreamCompletionEnumerableAsync(
            new ChatRequest(history, model: "gpt-4o",
                tools: tools, toolChoice: "auto"), cancellationToken: token);
    }
    
    public async IAsyncEnumerable<string> StreamingChat(Session session, string message, 
        [EnumeratorCancellation] CancellationToken token = default)
    {
        session.ChatMessages.AddLast(new Message(Role.User, message));

        Log.Info($"User: {message}");
        
        while (token.IsCancellationRequested != true)
        {
            ChatResponse lastResponse = null!;

            await foreach (var partialResponse in StreamingSendMessage(session.ChatMessages, session.ChatFunctions, token))
            {
                lastResponse = partialResponse;
                
                if (token.IsCancellationRequested)
                    break;
                
                foreach (var choice in partialResponse.Choices.Where(choice => choice.Delta?.Content != null))
                {
                    var content = choice.Delta.Content;
                    if (string.IsNullOrEmpty(content))
                        continue;
                    
                    StopInvokingSound();
                    
                    yield return content;
                }
            }
            
            Log.Info($"Reply: {lastResponse.FirstChoice.Message}");
            
            session.ChatMessages.AddLast(lastResponse.FirstChoice.Message);
            
            var finishReason = lastResponse.FirstChoice.FinishReason;

            if (finishReason == "stop")
            {
                yield break;
            }
            
            // tool_calls
            if (finishReason != "tool_calls")
            {
                Log.Error($"Abnormal finish reason: {finishReason}.");
                yield break;
            }
            
            StartInvokingSound();
            
            // There is at least one tool call to handle.
            foreach (var toolCall in lastResponse.FirstChoice.Message.ToolCalls)
            {
                Log.Info($"Tool call: {toolCall.Function.Name} - {toolCall.Function.Parameters}" +
                               $" - {toolCall.Function.Arguments}");
                var functionResult = await toolCall.InvokeFunctionAsync(token);
                session.ChatMessages.AddLast(new Message(toolCall, functionResult));
                Log.Info($"Tool result: {functionResult}");
            }
        }
    }

    public AiVerifier CreateVerifier(string task, string model = "gpt-3.5-turbo-16k")
        => new(_client, task)
        {
            Model = model
        };
}