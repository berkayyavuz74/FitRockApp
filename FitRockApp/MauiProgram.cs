using FitRockApp.Pages;
using FitRockApp.Services;
using Microsoft.Extensions.Logging;

namespace FitRockApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // 🔽 İŞTE BURASI
        builder.Services.AddSingleton<AppDb>();
        builder.Services.AddTransient<DashboardPage>();
        builder.Services.AddTransient<HistoryPage>();
        builder.Services.AddSingleton<AppShell>();
        builder.Services.AddTransient<StopwatchPage>();
        builder.Services.AddTransient<BmiCaloriesPage>();



#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
