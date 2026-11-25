using Microsoft.Extensions.Logging;
using ProjectFramework.App.Services;
using ProjectFramework.App.Utils;

namespace ProjectFramework.App
{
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

            // Register services
            builder.Services.AddSingleton<AppSettingsService>();
            builder.Services.AddSingleton<AppApiService>();
            builder.Services.AddSingleton<AppAuthService>();
            builder.Services.AddSingleton<AppSettingsManager>();

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
