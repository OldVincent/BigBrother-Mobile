using Microsoft.CognitiveServices.Speech;
using Microsoft.CognitiveServices.Speech.Audio;
using Microsoft.CognitiveServices.Speech.Transcription;

namespace BigBrother.Services;

public class ListeningService : Service<ListeningService>
{
    private const string AzureSpeechKey = "";
    private const string AzureSpeechRegion = "japaneast";
    
    private ConversationTranscriber? _conversationTranscriber;
    
    public event Action<string, string>? Recognized;
        
    public override async Task Initialize()
    {
        var audioConfig = AudioConfig.FromDefaultMicrophoneInput();
        var speechConfig = SpeechConfig.FromSubscription(AzureSpeechKey, AzureSpeechRegion);
        
        // Conversation transcriber doesn't support language settings.
        _conversationTranscriber = new ConversationTranscriber(speechConfig, audioConfig);

        _conversationTranscriber.Transcribed += (sender, args) =>
        {
            var speaker = args.Result.SpeakerId;
            var content = args.Result.Text;

            if (string.IsNullOrEmpty(content))
                return;
            if (speaker == "Unknown")
                return;
            Log.Info($"{speaker}: {content}");
            Task.Run(() =>
            {
                Recognized?.Invoke(speaker, content);
            });
        };
    }

    public bool IsRecognizing { get; private set; }
    
    public Task StartRecognize()
    {
        if (IsRecognizing)
            return Task.CompletedTask;
        IsRecognizing = true;
        Log.Info("Starting recognition ...");
        return _conversationTranscriber!.StartTranscribingAsync();
    }

    public Task StopRecognize()
    {
        if (!IsRecognizing)
            return Task.CompletedTask;
        IsRecognizing = false;
        Log.Info("Stopping recognition ...");
        return _conversationTranscriber!.StopTranscribingAsync();
    }
    
    public override ValueTask DisposeAsync()
    {
        _conversationTranscriber?.Dispose();

        return ValueTask.CompletedTask;
    }
}