///ETML
///Author      : Kentin Fankhauser
///Date        : 04.11.2026
///Description : Entry point of the MAUI application: fonts, services and pages
///              registered for dependency injection

using Microsoft.Extensions.Logging;
using appFilRouge.Services;
using appFilRouge.Models;

namespace appFilRouge
{
    /// <summary>
    /// Builds the MAUI application and registers its services and pages
    /// </summary>
    public static class MauiProgram
    {
        /// <summary>
        /// Configures the application (fonts, dependency injection, logging) and builds it
        /// </summary>
        /// <returns>The configured MAUI application</returns>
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

            //Single storage service shared by every page (same JSON file and same cache)
            builder.Services.AddSingleton<IDataService, JsonDataService>();

            //Pages are Transient: a new page is created at each navigation, so a form
            //always opens empty. Registering them lets the container pass IDataService
            //to their constructor.
            // Main ingredient page
            builder.Services.AddTransient<MainPage>();
            // New ingredient form
            builder.Services.AddTransient<NewIngredient>();
            // Main meal page
            builder.Services.AddTransient<Meals>();
            // New meal form
            builder.Services.AddTransient<NewMeal>();
            // Detail meal page
            builder.Services.AddTransient<DetailMeal>();
            System.Diagnostics.Debug.WriteLine("BOUM" + FileSystem.AppDataDirectory);
#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}