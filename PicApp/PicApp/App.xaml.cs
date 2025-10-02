//-
namespace PicApp;

public partial class App : Application
{
    // The Android emulator runs in a virtualized environment,
    //  ip address 10.0.2.2 allows it to communicate with the host machine
    // The Windows and iOS platforms use the host machine network
    public static string BaseAddress =
        DeviceInfo.Platform == DevicePlatform.Android
        ? "http://10.0.2.2:5000" : "http://localhost:5000";

    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        // return new Window(new AppShell());

        var wins = new Window(new AppShell());

#if WINDOWS
        const int newHeight = 600;
        const int newWidth = 800;

        wins.Height = wins.MinimumHeight = wins.MaximumHeight = newHeight;
        wins.Width = wins.MinimumWidth = wins.MaximumWidth = newWidth;
#endif

        return wins;
    }

    protected override void OnStart()
    {
    }

    protected override void OnSleep()
    {
    }

    protected override void OnResume()
    {
    }
}
