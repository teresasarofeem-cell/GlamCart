
using Microsoft.Extensions.Logging;
using FINAL_PROJECT_GLAM.Services;

namespace FINAL_PROJECT_GLAM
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

#if DEBUG
            builder.Logging.AddDebug();
#endif

            // Register SQLite database service
            builder.Services.AddSingleton<DatabaseService>();

            return builder.Build();
        }
    }
}
