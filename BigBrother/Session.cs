using OpenAI;
using OpenAI.Chat;

namespace BigBrother;

public class Session
{
    public string SpeakerId;

    public readonly LinkedList<Message> ChatMessages = new();

    public readonly LinkedList<Tool> ChatFunctions = new();

    public Session(string speakerId)
    {
        SpeakerId = speakerId;
        // Register all static tools.
        foreach (var tool in Tool.GetAllAvailableTools(includeDefaults: false))
            ChatFunctions.AddLast(tool);
    }
}