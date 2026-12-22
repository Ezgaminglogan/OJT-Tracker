using System.Globalization;
using Microsoft.Extensions.Logging;
using OjtTracker.Core.Data;
using OjtTracker.Services;

namespace OjtTracker;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        // The app is in English with Gregorian dates, whatever the phone is set to.
        CultureInfo.CurrentCulture = CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;

        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        builder.Services.AddMauiBlazorWebView();
        builder.Services.AddTransient<MainPage>();
        builder.Services.AddSingleton<FormPrinter>();
        builder.Services.AddSingleton(new OjtDatabase(Path.Combine(FileSystem.AppDataDirectory, "ojt.db3")));

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
