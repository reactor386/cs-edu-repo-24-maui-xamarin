//-
using Microsoft.Extensions.Logging;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls.Compatibility.Hosting;


namespace PicApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()

            // enable compatibility features
            .UseMauiCompatibility()

            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                fonts.AddFont("Wolgast Two Normal Cyr.ttf", "WolgastTwoNormalCyrFontAlias");
                fonts.AddFont("Wolgast Two Bold Cyr.ttf", "WolgastTwoBoldCyrFontAlias");
                fonts.AddFont("FiraCode-Regular.ttf", "MonospaceFiraCodeFontAlias");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        // a workaround to fix a fonts bug specific to unpackaged (non MSIX) distributions (windows only)
        // Debug Console: Microsoft.Maui.FontManager: Error: Error loading font 'ms-appx:///{font-name}.ttf'
        // Debug Console: Microsoft.Maui.FontManager: Error: Error loading font 'Assets/Fonts/{font-name}.otf'
#if WINDOWS
        Microsoft.Maui.Handlers.LabelHandler.Mapper.AppendToMapping("FontFamily", (handler, element) =>
        {
            string fontFileName = string.Empty; // font file name in Resources/Fonts
            string fontName = string.Empty; // font name (look inside a font file for it)

            // get font file and font name by font alias
            switch (element.Font.Family)
            {
                case "OpenSansRegular":
                    fontFileName = "OpenSans-Regular.ttf";
                    fontName = "Open Sans";
                    break;
                case "OpenSansSemibold":
                    fontFileName = "OpenSans-Semibold.ttf";
                    fontName = "Open Sans";
                    break;
                case "WolgastTwoNormalCyrFontAlias":
                    fontFileName = "Wolgast Two Normal Cyr.ttf";
                    fontName = "Wolgast Two";
                    break;
                case "WolgastTwoBoldCyrFontAlias":
                    fontFileName = "Wolgast Two Bold Cyr.ttf";
                    fontName = "Wolgast Two";
                    break;
                case "MonospaceFiraCodeFontAlias":
                    fontFileName = "FiraCode-Regular.ttf";
                    fontName = "Fira Code";
                    break;
            }

            if (!string.IsNullOrWhiteSpace(fontFileName))
            {
                handler.PlatformView.FontFamily = new Microsoft.UI.Xaml.Media.FontFamily(
                    $"ms-appx:///{fontFileName}#{fontName}");
            }

            // on Android by setting 'monospace' as the value of the FontFamily property
            //  it can be consumed 'monospace.otf' - the Android monospace system font
            // on Windows that font is not found
        });
#endif

        return builder.Build();
    }
}
