using Android.Util;

namespace BigBrother;

public class Logger(string tag)
{
    public void Info(string text)
        => Log.Info(tag, text);

    public void Warn(string text)
        => Log.Warn(tag, text);

    public void Debug(string text)
        => Log.Debug(tag, text);

    public void Error(string text)
        => Log.Error(tag, text);
}