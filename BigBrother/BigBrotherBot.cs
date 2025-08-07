using _Microsoft.Android.Resource.Designer;
using Android.Media;
using BigBrother.Services;
using Emgu.CV;
using OpenAI;
using OpenAI.Chat;

namespace BigBrother;

public class BigBrotherBot : IAsyncDisposable
{
    private static readonly Lazy<BigBrotherBot> SingletonInstance = new(() => new BigBrotherBot(),
        LazyThreadSafetyMode.ExecutionAndPublication);

    public static BigBrotherBot Instance => SingletonInstance.Value;

    protected readonly Logger Log = new(nameof(BigBrotherBot));

    private BigBrotherBot()
    {
    }

    private bool _initialized;

    private AiVerifier _joiningVerifier = null!;

    public async Task Initialize()
    {
        if (_initialized)
            return;
        _initialized = true;

        Log.Info("Initializing ...");

        await Task.WhenAll(
            ChattingService.Instance.Initialize(),
            ManipulatingService.Instance.Initialize(),
            ListeningService.Instance.Initialize(),
            SpeakingService.Instance.Initialize()
        );

        _startingSound = MediaPlayer.Create(BigBrotherApplication.Instance, ResourceConstant.Raw.start)!;
        _stoppingSound = MediaPlayer.Create(BigBrotherApplication.Instance, ResourceConstant.Raw.stop)!;

        Log.Info("Initialized.");

        ListeningService.Instance.Recognized += Respond;

        _joiningVerifier = ChattingService.Instance.CreateVerifier(
            """
            Check whether the user is talking the bot. Name of the bot is 'Big Brother'.
            Only  output 'true' or 'false'.
            """
            );

        await ListeningService.Instance.StartRecognize();
    }

    public bool IsRunning { get; private set; }

    private MediaPlayer _startingSound = null!;

    private MediaPlayer _stoppingSound = null!;

    private void PlayStartingSound()
    {
        if (!_startingSound.IsPlaying)
            _startingSound.Start();
    }

    private void PlayStoppingSound()
    {
        if (!_stoppingSound.IsPlaying)
            _stoppingSound.Start();
    }

    public async ValueTask DisposeAsync()
    {
        if (!IsRunning)
            return;
        IsRunning = false;

        await ListeningService.Instance.StopRecognize();

        await Task.WhenAll([
            ChattingService.Instance.DisposeAsync().AsTask(),
            ManipulatingService.Instance.DisposeAsync().AsTask(),
            ListeningService.Instance.DisposeAsync().AsTask(),
            SpeakingService.Instance.DisposeAsync().AsTask()
        ]);
    }

    private Session? _currentSession;

    private Session NewSession(string speaker)
    {
        var session = new Session(speaker);

        session.ChatFunctions.AddLast(Tool.FromFunc("EndConversation", () =>
        {
            _currentSession = null;

            PlayStoppingSound();

            return "Conversation ended.";
        }, "Invoke this function when user want to stop or end this conversation."));

        session.ChatMessages.AddFirst(new Message(Role.System, "Answer in no more than 2 sentences."));
        
        Log.Info($"New session: {speaker}.");

        PlayStartingSound();

        return session;
    }

    private async void Respond(string speaker, string text)
    {
        if (_currentSession == null)
        {
            // Check the intention of starting the conversation.
            var joining = await _joiningVerifier.Verify(text);
            Log.Info($"Joining intention verify: {joining}");
            if (!joining)
                return;
            // Currently only support one speaker.
            _currentSession = NewSession(speaker);
        }
        else if (_currentSession.SpeakerId != speaker)
            return;

        var outputStream = await SpeakingService.Instance.StartSpeaking();
        var speakingTask = SpeakingService.Instance.CurrentSpeaking;
        await foreach (var partialResponse in ChattingService.Instance.StreamingChat(_currentSession, text))
        {
            if (speakingTask.IsCanceled)
            {
                Log.Info("Reply interrupted.");
                outputStream.Close();
                return;
            }

            outputStream.Write(partialResponse);
        }

        Log.Info("Reply finish.");
        outputStream.Close();
    }
}