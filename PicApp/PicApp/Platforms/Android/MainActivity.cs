using Android.App;
using Android.Content; // 1***
using Android.Content.PM;
using Android.OS;


namespace PicApp;

[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{

#if true
    // 1***
    // Requesting MANAGE_EXTERNAL_STORAGE Permission at Runtime
    // Allow access to manage all files
    // NOT recomended by Google
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        if (DeviceInfo.Platform == DevicePlatform.Android
                && OperatingSystem.IsAndroidVersionAtLeast(33))
        {
            if (!Android.OS.Environment.IsExternalStorageManager)
            {
                Intent intent = new();
                intent.SetAction(Android.Provider.Settings.ActionManageAppAllFilesAccessPermission);
                Android.Net.Uri uri = Android.Net.Uri.FromParts("package", this.PackageName, null)!;
                intent.SetData(uri);
                StartActivity(intent);
            }
        }

        base.OnCreate(savedInstanceState);
    }
    // 1***
#endif

}
