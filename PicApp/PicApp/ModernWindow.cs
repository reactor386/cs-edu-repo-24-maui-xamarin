//-
using System;


namespace PicApp;

/// <summary>
/// Пользовательский переопределенный класс Window
///  для возможности расширенной обработки событий приложения
/// </summary>
public class ModernWindow : Window
{
    public ModernWindow() : base() { }

    public ModernWindow(Page page) : base(page) { }

    // cross-platform events
    // You can also override other lifecycle events here,
    //  e.g., OnCreated, OnActivated, OnStopped, OnResumed, OnDestroying
    protected override void OnCreated()
    {
        base.OnCreated();
        // System.Diagnostics.Debug.WriteLine("App Created!");
    }

    protected override void OnDestroying()
    {
        base.OnDestroying();
        // System.Diagnostics.Debug.WriteLine("App Destroing!");

        // вызываем метод объекта App, добавленный в него
        if (App.Current is App app)
            app.OnStop();
    }

    protected override void OnActivated()
    {
        base.OnActivated();
        // System.Diagnostics.Debug.WriteLine("App Activated!");
    }

    protected override void OnDeactivated()
    {
        base.OnDeactivated();
        // System.Diagnostics.Debug.WriteLine("App Deactivated!");
    }

    protected override void OnResumed()
    {
        base.OnResumed();
        // System.Diagnostics.Debug.WriteLine("App Resumed!");
    }

    protected override void OnStopped()
    {
        // or App.OnSleep()
        base.OnStopped();
        // System.Diagnostics.Debug.WriteLine("App Stopped!");
    }
}
