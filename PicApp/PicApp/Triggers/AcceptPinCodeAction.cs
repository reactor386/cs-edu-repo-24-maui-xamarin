//-
using System;

using PicApp.Services;
using PicApp.Pages;


namespace PicApp.Triggers;

/// <summary>
/// Триггер проверки пин-кода
/// </summary>
internal class AcceptPinCodeAction : TriggerAction<VisualElement>
{
    // To use a class as a TriggerAction in XAML, it must be a top-level,
    //  non-nested class within your C# code
    // It is not possible to define or reference a nested class
    //  directly within XAML for a TriggerAction
    // XAML parsers cannot differentiate a nested class reference (using a dot .)
    //  from an attached property or regular property access,
    //  and names containing the required + sign for reflection are not valid XML element names
    // In other cases when you need to access a nested type from xaml
    //  usual syntax MyClass.MyNestedClass doesn't work
    //  you must use the .Net notation using a +
    //  example local:MyClass+MyNestedClass


    // to be consumed from xaml TriggerAction Property must be public
    public uint MovementDurationSec { get; set; } = 1;


    protected override async void Invoke(VisualElement sender)
    {
        // get the Page itself

        Element p = sender.Parent;

        while (p is not ContentPage)
        {
            p = p.Parent;
        }

        if (p is EntrancePage entrancePage)
        {
            // animate the Label by the Page property
            //  check if it is required

            // System.Diagnostics.Debug.WriteLine($"PinIsStored: [{entrancePage.PinIsStored}]");

            if (entrancePage.PinIsStored)
            {
                uint halfOfDuration = Convert.ToUInt32(MovementDurationSec * 1000 * 0.5);

                // animation
                // https://csharp.webdelphi.ru/animaciya-v-net-maui-osnovy-animacii/
                sender.Opacity = 1;
                _ = sender.ScaleTo(0.9, halfOfDuration); // drop async without await
                await sender.FadeTo(0, halfOfDuration);
                _ = sender.ScaleTo(1, halfOfDuration); // drop async without await
                await sender.FadeTo(1, halfOfDuration);
                // sender.CancelAnimations();
            }

            // call the method is defined in the Page

            // entrancePage.AcceptPinCode();

            /*
            // check if .IsMainThread isn't necessary
            //  BeginInvokeOnMainThread itself tests
            //  if the current code is running on the main thread or not

            if (MainThread.IsMainThread)
                entrancePage.AcceptPinCode();
            else
                // From a background task
                MainThread.BeginInvokeOnMainThread(entrancePage.AcceptPinCode);
            */

            // MainThread.BeginInvokeOnMainThread(() => entrancePage.AcceptPinCode());

            // MainThread.BeginInvokeOnMainThread(entrancePage.AcceptPinCode);

            await MainThread.InvokeOnMainThreadAsync(entrancePage.AcceptPinCode);
        }
    }
}
