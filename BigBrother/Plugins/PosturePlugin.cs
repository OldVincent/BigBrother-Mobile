using Android.Util;
using BigBrother.Services;
using OpenAI;

namespace BigBrother.Plugins;

public static class PosturePlugin
{
    public enum Posture
    {
        CalmPosture,
        AngryPosture
    }

    private static Posture _posture = Posture.CalmPosture;
    
    /// <summary>
    /// Default posture is calm.
    /// </summary>
    /// <returns>Returns current posture.</returns>
    [Function]
    public static Posture GetPosture()
    {
        Log.Info(nameof(PosturePlugin), $"Posture queried {_posture}.");
        
        return _posture;
    }

    [Function]
    public static async Task ResetAngles()
    {
        for (var index = 0; index < ManipulatingService.Instance.Angles.Length; ++index)
        {
            ManipulatingService.Instance.Angles[index] = 0;
        }

        await ManipulatingService.Instance.PushAngles();
    }

    private static bool _confused;

    [Function("Check if the agent is confused now.")]
    public static bool GetIsConfused()
    {
        return _confused;
    }

    [Function("Set the agent to be confused or not. This status can be used together with other emotions.")]
    public static async Task SetIsConfused(bool confused)
    {
        if (confused)
        {
            ManipulatingService.Instance.Angles[4] = 35;
            ManipulatingService.Instance.PushAngles().Wait();
        }
        else
        {
            ManipulatingService.Instance.Angles[4] = 0;
            ManipulatingService.Instance.PushAngles().Wait();
        }

        _confused = confused;
    }

    [Function("Show a dialog window for user to connect to a robot body." +
              " Usually a robot arm is already connected, " +
              "but sometimes the automatic connecting procedure may fail, " +
              "at that case, use this function to connect to a robot body.")]
    public static async Task<string> ShowConnectWindow()
    {
        await ManipulatingService.Instance.ShowDialogToConnect();
        return "Robot connected.";
    }
    
    [Function("Connect to a robot body with a specific IP address. The argument is an IP address, " +
              "and due to the error of speech recognition, for example, " +
              "'192.168.132.30' may be recognized as '192.168 dot 132.30', " +
              "in this case you need to correct the recognized IP address before invoking this function. " +
              "Usually a robot arm is already connected, " +
              "but sometimes the automatic connecting procedure may fail, " +
              "at that case, use this function to connect to a robot body.")]
    public static void ConnectToRobot(string address)
    {
        ManipulatingService.Instance.Connect(address);
    }


    [Function("Check if a robot body is already connected.")]
    public static bool IsRobotBodyConnected()
    {
        return ManipulatingService.Instance.Connected;
    }
    
    [Function("Get the orientation angle of the agent's head.")]
    public static async Task<double> GetCurrentOrientation()
    {
        await ManipulatingService.Instance.PullAngles();
        return ManipulatingService.Instance.Angles[0];
    }
    
    [Function("Set the orientation angle of the agent's head. " +
              "The valid range of angle is from -90 to 90.")]
    public static async Task SetCurrentOrientation(double angle)
    {
        ManipulatingService.Instance.Angles[0] = angle;
        await ManipulatingService.Instance.PushAngles();
    }

    [Function("Reset the orientation of the agent's head.")]
    public static async Task ResetOrientation()
    {
        var angles = ManipulatingService.Instance.Angles;
        angles[0] = 0;
        angles[4] = 0;
        angles[5] = 170;
        ManipulatingService.Instance.Speed = 30;
        await ManipulatingService.Instance.PushAngles();
    }
    
    [Function]
    public static async Task EnterCalmPosture()
    {
        var angles = ManipulatingService.Instance.Angles;
        angles[1] = 60;
        angles[2] = -100;
        angles[3] = -45;
        ManipulatingService.Instance.Speed = 30;
        await ManipulatingService.Instance.PushAngles();

        _posture = Posture.CalmPosture;
        Log.Info(nameof(PosturePlugin), "Enter calm posture.");
    }
    
    [Function]
    public static async Task EnterAngryPosture()
    {
        var angles = ManipulatingService.Instance.Angles;
        angles[1] = 30;
        angles[2] = -60;
        angles[3] = -55;
        ManipulatingService.Instance.Speed = 80;
        await ManipulatingService.Instance.PushAngles();
        
        _posture = Posture.AngryPosture;
        Log.Info(nameof(PosturePlugin), "Enter angry posture.");
    }
}