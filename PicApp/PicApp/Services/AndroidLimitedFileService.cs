//-
using System;
using System.IO;


namespace PicApp.Services;

/// <summary>
/// Класс для работы с файлами в системе Android
/// </summary>
public static class AndroidLimitedFileService
{
    public static async Task<bool> GetPermissionAllowed()
    {
        // ask for permissions in runtime

        // regular permissions
        // CheckAndRequestPermission<Permissions.StorageRead>();
        // CheckAndRequestPermission<Permissions.StorageWrite>();

        // custom granular permissions
        // CheckAndRequestPermission<AndroidReadWriteStoragePerms>();

        return await CheckAndRequestPermission<AndroidReadWriteStoragePerms>()
            == PermissionStatus.Granted;
    }


    /// <summary>
    /// Метод-обертка для Directory.GetFiles
    /// По причине того, что запрашиваем полные разрешения,
    ///  Directory.GetFiles вернет наряду с изображениями иконки предпросмотра
    ///  (при обычных разрешениях иконки предпросмотра не возвращаются этим методом)
    /// Дополняем метод фильтром по подпапке с иконками предпросмотра
    ///  в общем случае, это поведение должно зависеть от типа запрашиваемых разрешений
    /// </summary>
    /// <param name="path">
    ///  the same as in base function
    /// </param>
    /// <param name="searchPattern">
    ///  unlike the single pattern in the base function we support the multiple pattern
    ///  example: "*.jpg|*.png"
    /// </param>
    /// <param name="searchOption">
    ///  the same as in base function
    /// </param>
    /// <returns></returns>
    public static string[] GetFiles(
        string path, string searchPattern, SearchOption searchOption)
    {
        // A Maui built in way to access (only reading) external files
        //  is the FilePicker in Maui.
        // No SAF is needed (only Permissions.StorageRead)

        //var customFileType = new FilePickerFileType(
        //                new Dictionary<DevicePlatform, IEnumerable<string>>
        //                {
        //                    //{ DevicePlatform.iOS, new[] { "public.my.comic.extension" } }, // UTType values
        //                    { DevicePlatform.Android, new[] { "text/plain", "image/png", "application/vnd.ms-excel" } }, // MIME type
        //                    //{ DevicePlatform.WinUI, new[] { ".cbr", ".cbz" } }, // file extension
        //                    //{ DevicePlatform.Tizen, new[] { "*/*" } },
        //                    //{ DevicePlatform.macOS, new[] { "cbr", "cbz" } }, // UTType values
        //                });

        //PickOptions options = new()
        //{
        //    PickerTitle = "Please select a file",
        //    FileTypes = customFileType,
        //};

        // var result = await Microsoft.Maui.Storage.FilePicker.Default.PickAsync(options);
        // var result = await Microsoft.Maui.Storage.FilePicker.Default.PickAsync(default);
        // FilePicker.PickMultipleAsync

        // var stream = await result.OpenReadAsync();

        // var destpath = Path.Combine(FileSystem.Current.AppDataDirectory, result.FileName);
        // using (var binaryReader = new BinaryReader(stream))
        // {
        //     var allBytes = binaryReader.ReadBytes((int)stream.Length);
        //     using (var binaryWriter = new BinaryWriter(new FileStream(destpath, FileMode.Create)))
        //     {
        //         binaryWriter.Write(allBytes);
        //     }
        // }


        // if we use MANAGE_EXTERNAL_STORAGE Permission we have thumbnails along files
        // storage/emulated/0/Pictures/IMG_20251008_213800.jpg
        // storage/emulated/0/Pictures/.thumbnails/1000000028.jpg


        // return Directory.GetFiles(path, searchPattern, searchOption)
        //     .Where(x => Path.GetFileName(Path.GetDirectoryName(x)) != ".thumbnails").ToArray();

        // The Directory.GetFiles() method in C# does not support multiple search patterns in a single call
        // The most recommended approach for performance and readability, especially with large directories,
        //  is to use Directory.EnumerateFiles() combined with LINQ's SelectMany method

        // Extensions with wildcard
        string[] searchPatternList = searchPattern.Split('|');
        // Get all files matching any of the extensions
        return searchPatternList.SelectMany(ext =>
            Directory.EnumerateFiles(path, ext, searchOption))
            .Where(x => Path.GetFileName(Path.GetDirectoryName(x)) != ".thumbnails").ToArray();
    }


    /// <summary>
    /// Determining whether a permission has been granted,
    ///  and then requesting it if it hasn't
    /// </summary>
    /// <typeparam name="TPermission">
    /// common cross-platform or platform-specific permission type
    ///  Permissions.BasePermission, Permissions.BasePlatformPermission
    /// </typeparam>
    /// <returns></returns>
    private static async Task<PermissionStatus> CheckAndRequestPermission<TPermission>()
        where TPermission : Permissions.BasePermission, new()
    {
        // Android:

        // Permissions must have the matching attributes
        //  set in the Android Manifest file
        // Permission status defaults to Denied

        // The StorageRead and StorageWrite permissions
        //  will always return Granted on Android API 33+
        // This is because the underlying Android permissions
        //  READ_EXTERNAL_STORAGE and WRITE_EXTERNAL_STORAGE
        //  are no longer available from API 33
        // On Android 13 (API level 33) and higher
        // you need to request the following specific permissions:
        // READ_MEDIA_IMAGES: For accessing images and photos
        // READ_MEDIA_VIDEO: For accessing video files
        // READ_MEDIA_AUDIO: For accessing audio files

        // - for the SDK 21 and 22 the permission will be added
        //  automatically after the app installation (from manifest)
        // - starting from the SDK 23 (Android 6.0) you should request
        //  the runtime permissions

        // if the required permission isn't declared
        //  a PermissionException is thrown

        PermissionStatus status = await Permissions.CheckStatusAsync<TPermission>();

        if (status == PermissionStatus.Granted)
            return status;

        if (status == PermissionStatus.Denied
            && DeviceInfo.Platform == DevicePlatform.iOS)
        {
            // Prompt the user to turn on in settings
            // On iOS once a permission has been denied
            //  it may not be requested again from the application
            return status;
        }

        // Android
        if (Permissions.ShouldShowRationale<TPermission>())
        {
            // Prompt the user with additional information
            //  as to why the permission is needed
        }

        status = await Permissions.RequestAsync<TPermission>();

        return status;
    }


    /// <summary>
    /// Implementing READ/WRITE permissions in a specific platform: Android
    /// </summary>
    private class AndroidReadWriteStoragePerms : Permissions.BasePlatformPermission
    {
#if ANDROID

        // MANAGE_EXTERNAL_STORAGE
        // PicApp\PicApp\Platforms\Android\MainActivity.cs

        public override (string androidPermission, bool isRuntime)[] RequiredPermissions
        {
            get
            {
                if (DeviceInfo.Platform == DevicePlatform.Android
                    && OperatingSystem.IsAndroidVersionAtLeast(33))
                {
                    return
                    new List<(string androidPermission, bool isRuntime)>().ToArray();
                    /*
                    // if we use MANAGE_EXTERNAL_STORAGE Permission we don't need media permissions
                    new List<(string androidPermission, bool isRuntime)>
                    {
                        (global::Android.Manifest.Permission.ReadMediaAudio, true),
                        (global::Android.Manifest.Permission.ReadMediaImages, true),
                        (global::Android.Manifest.Permission.ReadMediaVideo, true),
                    }.ToArray();
                    */
                }
                else if (DeviceInfo.Platform == DevicePlatform.Android)
                {
                    return
                    new List<(string androidPermission, bool isRuntime)>
                    {
                        (global::Android.Manifest.Permission.ReadExternalStorage, true),
                        (global::Android.Manifest.Permission.WriteExternalStorage, true),
                    }.ToArray();
                }
                else
                {
                    return
                    new List<(string androidPermission, bool isRuntime)>().ToArray();
                }
            }
        }

#endif
    }
}
