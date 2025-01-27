using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;
using ClosetCycle.Data;
using ClosetCycle.Repository.Implementations.Authentication;
using ClosetCycle.Repository.Interfaces.Authentication;
using ClosetCycle.ViewModels.Authentication;
using ClosetCycle.Views.Shared;
using ClosetCycle.Views.Seller;
using ClosetCycle.Views.Buyer;

namespace ClosetCycle
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder.UseMauiApp<App>().ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            }).UseMauiCommunityToolkit();
#if DEBUG
            builder.Logging.AddDebug();
#endif
            builder.Services.AddSingleton<DbConfig>();

            builder.Services.AddSingleton<IUserRepository, UserRepository>();

            builder.Services.AddSingleton<RegisterViewModel>();
            builder.Services.AddSingleton<LoginViewModel>();

            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<RegisterPage>();

            builder.Services.AddTransient<Dashboard>();
            builder.Services.AddTransient<HomePage>();

            return builder.Build();
        }
    }
}