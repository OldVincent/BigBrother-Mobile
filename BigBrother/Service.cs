using Android.Content;
using Android.Util;

namespace BigBrother;

public abstract class Service : IAsyncDisposable
{
    public abstract ValueTask DisposeAsync();
}

public abstract class Service<TService> : Service where TService: class, new()
{
    private static TService? SingletonInstance = null!;

    public static TService Instance
    {
        get
        {
            if (SingletonInstance != null)
                return SingletonInstance;
            SingletonInstance = new TService();
            return SingletonInstance;
        }
    }
    
    protected readonly Logger Log = new(typeof(TService).Name);

    public abstract Task Initialize();
}