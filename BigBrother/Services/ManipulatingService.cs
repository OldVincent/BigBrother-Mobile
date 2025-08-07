using Android.Content;
using Android.Util;
using Java.Net;
using MyCobotSharp;
using Xamarin.Essentials;

namespace BigBrother.Services;

public class ManipulatingService : Service<ManipulatingService>
{
    private MyCobot? _cobot;

    public bool Connected => _cobot != null;

    public override async Task Initialize()
    {
        var address = LoadStoredAddress();

        if (!string.IsNullOrEmpty(address) && await Task.Run(() => InetAddress.GetByName(address).IsReachable(300)))
        {
            Log.Info($"Stored address is found. Try to connect to {address}.");
            // Test whether this address is reachable or not.
            Connect(address);
        }
    }

    public double[] Angles => _cobot?.Angles ?? throw new Exception("Robot arm has not been connected.");

    public int Speed = 30;

    public string LoadStoredAddress()
    {
        var settings = BigBrotherApplication.Instance!
            .GetSharedPreferences("Settings", FileCreationMode.Private)!;
        return settings.GetString("Address", "")!;
    }

    public void SaveStoredAddress(string address)
    {
        var settings = BigBrotherApplication.Instance!
            .GetSharedPreferences("Settings", FileCreationMode.Private)!;
        var editor = settings.Edit();
        editor!.PutString("Address", address);
        editor.Apply();
    }
    
    public async Task PushAngles()
    {
        if (_cobot == null)
            throw new Exception("Robot arm has not been connected.");
        Log.Info("Pushing angles.");
        await _cobot!.PushAngles((byte)Speed);
    }

    public async Task PullAngles()
    {
        if (_cobot == null)
            throw new Exception("Robot arm has not been connected.");
        Log.Info("Pulling angles.");
        await _cobot!.PullAngles();
    }

    public async Task ShowDialogToConnect()
    {
        var completion = new TaskCompletionSource<string>();

        await MainThread.InvokeOnMainThreadAsync(
            () =>
            {
                var builder = new AlertDialog.Builder(MainActivity.Instance);
                builder.SetTitle("Input MyCobot Address");
                var editAddress = new EditText(MainActivity.Instance);
                editAddress.Text = LoadStoredAddress();
                builder.SetView(editAddress);
                builder.SetPositiveButton("Connect", (sender, args) =>
                {
                    completion.SetResult(editAddress.Text);
                    ((AlertDialog)sender).Dismiss();
                });
                var dialog = builder.Create()!;
                dialog.Show();
            });

        var ip = await completion.Task;
        Connect(ip);
    }

    public void Connect(string address)
    {
        Log.Info($"Connecting to MyCobot at {address}.");
        _cobot = MyCobotSocketConnector.Connect(address);
        SaveStoredAddress(address);
        Log.Info($"Connected to MyCobot at {address}.");
    }

    public override ValueTask DisposeAsync()
    {
        _cobot?.DisposeAsync();

        return ValueTask.CompletedTask;
    }
}