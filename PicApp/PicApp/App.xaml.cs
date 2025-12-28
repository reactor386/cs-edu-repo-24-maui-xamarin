//-
using System;
using System.IO;
using System.Linq;
using System.Collections.ObjectModel;
using AutoMapper;

using PicApp.Models;
using PicApp.Data;
using PicApp.Services;
using PicApp.Pages;


namespace PicApp;

public partial class App : Application
{
    // server
    // The Android emulator runs in a virtualized environment,
    //  ip address 10.0.2.2 allows it to communicate with the host machine
    // The Windows and iOS platforms use the host machine network
    public static string BaseAddress =
        DeviceInfo.Platform == DevicePlatform.Android
        ? "http://10.0.2.2:5000" : "http://localhost:5000";

    // database
    // инициализация репозитория
    public static PictureRepository<PictureEntity> PicRepo = new(
        Path.Combine(Environment.GetFolderPath(
        Environment.SpecialFolder.LocalApplicationData), $"pictures.db"));

    // Preferences and Secure Storage
    // используем структуру, чтобы иметь универсальный пример работы
    //  с объектами в Microsoft.Maui.Storage.Preferences
    //  и Microsoft.Maui.Storage.SecureStorage
    // можно использовать как структуры, так и классы
    internal struct UserPrefObject
    {
        // public string TextPin = null!; // will be ignored by System.Text.Json
        public string TextPin { get; set; } = null!; // will be processed by System.Text.Json
        public UserPrefObject() { TextPin = string.Empty; }
    }
    internal static UserPrefObject PrefObject = new();

    // маппер
    public static IMapper Mapper { get; set; } = null!;

    // коллекция изображений, связанная с ListView
    public ObservableCollection<PicItem> PicCollection
    { get; set; } = [];

    // lifecycle: Stopped - Deactivated - Resumed - Activated
    // Window event -> App event

    // for WinUI the Resumed event raised
    //  not only after Window.OnStopped/App.OnSleep event
    //  but just when the focus jumps
    //  between WinUI app and another window
    //  with OnDeactivated but without OnStopped/OnSleep
    // for Android the Resumed event raised correctly
    //  after OnStopped/OnSleep only
    // WinUI Resumed event behavior is misleading fot the project
    //  because the UpdateList method is called in OnResumed
    //  every time when the Window is activated
    //  but the UpdateData method is called in OnStopped/OnSleep only
    // the flag prevents this behavior
    public bool _isStoppedHandled = false;


    public App()
    {
        Mapper = CreateMapper();

        InitializeComponent();
    }


    protected override Window CreateWindow(IActivationState? activationState)
    {
        // return new Window(new AppShell());

        var wins = new ModernWindow(new AppShell());

#if WINDOWS
        const int newHeight = 600;
        const int newWidth = 800;

        wins.Height = wins.MinimumHeight = wins.MaximumHeight = newHeight;
        wins.Width = wins.MinimumWidth = wins.MaximumWidth = newWidth;
#endif

        return wins;
    }


    protected async override void OnStart()
    {
        base.OnStart();

        await PicRepo.InitDatabase();

        // чтение данных об изображениях
        await PicCollectionService.UpdateList(PicCollection);
    }


    protected async override void OnSleep()
    {
        // or Window.OnStopped()
        base.OnSleep();

        // set the flag when the app goes to sleep
        _isStoppedHandled = true;

        // System.Diagnostics.Debug.WriteLine("App Stopped!");

        // запись данных об изображениях
        await PicCollectionService.UpdateData(PicCollection);
    }


    protected async override void OnResume()
    {
        base.OnResume();

        // a flag to prevent duplicate actions
        if (_isStoppedHandled)
        {
            // control behavior for WinUI
            _isStoppedHandled = false;

            // System.Diagnostics.Debug.WriteLine("App Resumed!");

            // чтение данных об изображениях
            await PicCollectionService.UpdateList(PicCollection);
        }
    }


    // у Application нет собственного метода,
    //  вызываемого при остановке приложения
    // добавляем отсутствующий метод
    //  и вызываем его из объекта Window
    // метод срабатывает при завершении работы приложения
    protected internal async void OnStop()
    {
        // запись данных об изображениях
        await PicCollectionService.UpdateData(PicCollection);
    }


    /// <summary>
    /// Создание Автомаппера для преобразования сущностей
    /// </summary>
    public static IMapper CreateMapper()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Data.PictureEntity, Models.PicItem>();
            cfg.CreateMap<Models.PicItem, Data.PictureEntity>();
        });

        return config.CreateMapper();
    }
}
