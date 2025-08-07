using Android.Runtime;


namespace BigBrother;

[Application(Name="edu.jsk.bigbrother.BigBrotherApplication")]
public class BigBrotherApplication : Application
{
    public BigBrotherApplication(IntPtr handle, JniHandleOwnership ownership) : base(handle, ownership)
    {}
    
    public static BigBrotherApplication? Instance { get; private set; }
    
    public override async void OnCreate()
    {
        base.OnCreate();

        Instance = this;
        
        await BigBrotherBot.Instance.Initialize();
    }

    public override async void OnTerminate()
    {
        base.OnTerminate();

        Instance = null;
        
        await BigBrotherBot.Instance.DisposeAsync();
    }
}