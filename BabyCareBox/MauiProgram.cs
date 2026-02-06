using Microsoft.Extensions.Logging;
using BabyCareBox.Data;
using System.IO;
using BabyCareBox.Services;
using BabyCareBox.Pages;

namespace BabyCareBox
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

            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "babycarebox.db3");
            builder.Services.AddSingleton(new AppDatabase(dbPath));
            builder.Services.AddSingleton<VaccineSeedService>();
            builder.Services.AddTransient<HomePage>();
            builder.Services.AddTransient<MenuPage>();
            builder.Services.AddTransient<HomePage>();
            builder.Services.AddTransient<MenuPage>();
            builder.Services.AddTransient<CalendarPage>();
            builder.Services.AddTransient<ResourcesPage>();
            builder.Services.AddTransient<TipPage>();
            builder.Services.AddTransient<BabyProfilePage>();
            builder.Services.AddTransient<KitProductsPage>();


            return builder.Build();
        }
    }
}
