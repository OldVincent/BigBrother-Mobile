using _Microsoft.Android.Resource.Designer;
using Android.Content.PM;
using Android.Views;

namespace BigBrother;

[Activity(Label = "@string/app_name", MainLauncher = true)]
public class MainActivity : Activity
{
    public ImageView ImageFace = null!;

    public static MainActivity? Instance { get; private set; }

    protected override async void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        Window!.AddFlags(WindowManagerFlags.Fullscreen |
                         WindowManagerFlags.TurnScreenOn |
                         WindowManagerFlags.KeepScreenOn);

        RequestWindowFeature(WindowFeatures.NoTitle);

        RequestedOrientation = ScreenOrientation.Landscape;

        // Set our view from the "main" layout resource
        SetContentView(ResourceConstant.Layout.activity_main);

        Instance = this;

        ImageFace = FindViewById<ImageView>(ResourceConstant.Id.imageFace)!;
    }
    
    

    protected override void OnStop()
    {
        base.OnStop();
        Instance = null;
    }
}