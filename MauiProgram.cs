using Microsoft.Extensions.Logging;
using ITC2Wedstrijd.Data;
using ITC2Wedstrijd.ViewModels;
using ITC2Wedstrijd.Views;
using ITC2Wedstrijd.Services;

namespace ITC2Wedstrijd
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
            // Services
            builder.Services.AddSingleton<SportsDbService>();

            // Repositories
            builder.Services.AddSingleton<CategorieRepository>();
            builder.Services.AddSingleton<ClubRepository>();
            builder.Services.AddSingleton<SportRepository>();
            builder.Services.AddSingleton<SpelerRepository>();
            builder.Services.AddSingleton<PloegRepository>();
            builder.Services.AddSingleton<SpelerPloegRepository>();
            builder.Services.AddSingleton<WedstrijdRepository>();
            builder.Services.AddSingleton<PloegenSpelersRepository>();
            builder.Services.AddSingleton<PloegStatsRepository>();

            // Pages
            builder.Services.AddTransient<CategoriePage>();
            builder.Services.AddTransient<ClubPage>();
            builder.Services.AddTransient<SportPage>();
            builder.Services.AddTransient<SpelerPage>();
            builder.Services.AddTransient<PloegPage>();
            builder.Services.AddTransient<ToewijzenPage>();
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<WedstrijdPage>();
            builder.Services.AddTransient<ClubsPloegenPage>();
            builder.Services.AddTransient<PloegStatsPage>();
            builder.Services.AddTransient<TeamsApiPage>();

            // ViewModels
            builder.Services.AddSingleton<CategorieViewModel>();
            builder.Services.AddSingleton<ClubViewModel>();
            builder.Services.AddSingleton<SportViewModel>();
            builder.Services.AddSingleton<SpelerViewModel>();
            builder.Services.AddSingleton<PloegViewModel>();
            builder.Services.AddTransient<ToewijzenViewModel>();
            builder.Services.AddSingleton<WedstrijdViewModel>();
            builder.Services.AddSingleton<ClubsPloegenViewModel>();
            builder.Services.AddSingleton<PloegStatsViewModel>();
            builder.Services.AddSingleton<TeamsApiViewModel>();
            builder.Services.AddTransient<BaseViewModel>();

            return builder.Build();
        }
    }
}