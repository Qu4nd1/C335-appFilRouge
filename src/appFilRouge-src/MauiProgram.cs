using Microsoft.Extensions.Logging;
using appFilRouge.Services;
using appFilRouge.Models;

namespace appFilRouge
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

            builder.Services.AddSingleton<IDataService, JsonDataService>();

            // Main ingredient page
            builder.Services.AddTransient<MainPage>();
            // New ingredient form
            builder.Services.AddTransient<NewIngredient>();
            // Main meal page
            builder.Services.AddTransient<Meals>();
            // New meal form
            builder.Services.AddTransient<NewMeal>();

            System.Diagnostics.Debug.WriteLine("BOUM" + FileSystem.AppDataDirectory);
#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
