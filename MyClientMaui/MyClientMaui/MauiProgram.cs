using CommunityToolkit.Maui;
using MyClientMaui.ViewModels;
using Microsoft.Extensions.Logging;
using MyClientMaui.Services;
using MyClientMaui.ViewModels;
using MyClientMaui.Views;

namespace MyClientMaui
{
    public static class MauiProgram
    {
        public static string GetBaseApiUrl()
        {

            if (DeviceInfo.Platform == DevicePlatform.Android)
            {
                return "http://10.0.2.2:5201/";
            }
            else { return "http://localhost:5201/"; }
        }
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
               .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif
            builder.Services.AddSingleton(new HttpClient { BaseAddress = new Uri(GetBaseApiUrl()) });
            // Register Services
            builder.Services.AddSingleton<TrainerApiService>();
            builder.Services.AddSingleton<SkillApiService>();
            // Register ViewModels
            builder.Services.AddTransient<TrainersViewModel>();
            builder.Services.AddTransient<TrainerDetailViewModel>();
            // Register Views
            builder.Services.AddTransient<TrainersPage>();
            builder.Services.AddTransient<TrainerDetailPage>();
            Routing.RegisterRoute("TrainerDetailsPage", typeof(TrainerDetailPage));
            return builder.Build();
        }
}   }
