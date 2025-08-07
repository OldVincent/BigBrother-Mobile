using Android.Util;
using Microsoft.CognitiveServices.Speech;
using Microsoft.CognitiveServices.Speech.Audio;

namespace BigBrother.Services;

public class SpeakingService : Service<SpeakingService>
{
    private const string SpeechKey = "";
    private const string SpeechRegion = "japaneast";
    // fr-FR-RemyMultilingualNeural
    private const string SpeechVoice = "en-US-DavisNeural";

    private SpeechSynthesizer _speechSynthesizer;

    private class SpeakingSession
    {
        public DateTime StartingTime = DateTime.Now;

        private TaskCompletionSource _completion = new();

        public Task SpeakingTask => _completion.Task;

        public void Complete()
        {
            if (!_completion.Task.IsCompleted)
                _completion.SetResult();
        }

        public void Interrupt()
        {
            if (!_completion.Task.IsCompleted)
                _completion.SetCanceled();
        }
    }

    private SpeakingSession _session = new();

    public Task CurrentSpeaking => _session.SpeakingTask;
    
    public override Task Initialize()
    {
        const string ttsEndpoint = $"wss://{SpeechRegion}.tts.speech.microsoft.com/cognitiveservices/websocket/v2";
        var speechConfig = SpeechConfig.FromEndpoint(
            new Uri(ttsEndpoint),
            SpeechKey);
        speechConfig.SetSpeechSynthesisOutputFormat(SpeechSynthesisOutputFormat.Raw24Khz16BitMonoPcm);
        // set a voice name
        speechConfig.SetProperty(PropertyId.SpeechServiceConnection_SynthVoice, SpeechVoice);

        // set timeout value to bigger ones to avoid sdk cancel the request when GPT latency too high
        speechConfig.SetProperty("SpeechSynthesis_FrameTimeoutInterval", "10000");
        speechConfig.SetProperty("SpeechSynthesis_RtfTimeoutThreshold", "10");
        
        var audioConfig = AudioConfig.FromDefaultSpeakerOutput();
        _speechSynthesizer = new SpeechSynthesizer(speechConfig, audioConfig);
        
        // This event will be triggered when synthesis is done, rather than the audio playing is done.
        _speechSynthesizer.SynthesisCompleted += async (sender, args) =>
        {
            var elapsedDuration = DateTime.Now - _session.StartingTime;
            var audioDuration = args.Result.AudioDuration;
            if (elapsedDuration < audioDuration)
            {
                await Task.Delay(audioDuration - elapsedDuration);
            }
            Log.Info("Mark speaking session as finished.");
            _session.Complete();
            Log.Info("Speech synthesis complete.");
        };
        return Task.CompletedTask;
    }

    public Task StopSpeaking()
    {
        Log.Info("Mark speaking session as interrupted.");
        _session.Interrupt();
        return _speechSynthesizer.StopSpeakingAsync();
    }

    public async Task<SpeechSynthesisRequestInputStream> StartSpeaking()
    {
        if (!CurrentSpeaking.IsCompleted)
        {
            Log.Info("Try to interrupt previous speaking session due to new speaking request.");
            _session.Interrupt();
        }
        _session = new SpeakingSession();
        
        Log.Info("Starting speaking.");
        
        var request = new SpeechSynthesisRequest(SpeechSynthesisRequestInputType.TextStream);
        await _speechSynthesizer.StartSpeakingAsync(request);
        
        return request.InputStream;
    }

    public override ValueTask DisposeAsync()
    {
        _speechSynthesizer.Dispose();

        return ValueTask.CompletedTask;
    }
}