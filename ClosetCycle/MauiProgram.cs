using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;
using ClosetCycle.Data;
using ClosetCycle.Repository.Implementations.Authentication;
using ClosetCycle.Repository.Interfaces.Authentication;
using ClosetCycle.ViewModels.Authentication;
using ClosetCycle.Views.Shared;
using ClosetCycle.Views.Seller;
using ClosetCycle.Views.Buyer;
using ClosetCycle.ViewModels.Seller;
using ClosetCycle.Repository.Implementations.ProductImplementation;
using ClosetCycle.Repository.Interfaces.ProductInterface;
using ClosetCycle.ViewModels.Buyer.HomePage;
using ClosetCycle.Repository.Implementations.OrderImplementation;
using ClosetCycle.Repository.Interfaces.OrderInterface;
using ClosetCycle.Views;
using ClosetCycle.ViewModels.Buyer;
using ClosetCycle.ViewModels.Shared;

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

            builder.ConfigureFonts(fonts =>
            {
                fonts.AddFont("PlayfairDisplay-Regular.ttf", "Pl");
            });

#if DEBUG
            builder.Logging.AddDebug();
#endif
            builder.Services.AddSingleton<DbConfig>();

            builder.Services.AddSingleton<IUserRepository, UserRepository>();
            builder.Services.AddSingleton<IProductRepository, ProductRepository>();
            builder.Services.AddSingleton<IOrderRepository, OrderRepository>();
            builder.Services.AddSingleton<IFavoriteRepository, FavouriteRepository>();

            //view model
            builder.Services.AddSingleton<RegisterViewModel>();
            builder.Services.AddSingleton<LoginViewModel>();
            builder.Services.AddSingleton<SellProductViewModel>();
            builder.Services.AddSingleton<HomePageViewModel>();
            builder.Services.AddSingleton<OrderReceivedViewModel>();
            builder.Services.AddSingleton<MyProductViewModel>();
            builder.Services.AddSingleton<SellerStatisticsViewModel>();
            builder.Services.AddSingleton<FavouriteViewModel>();

            //views
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<RegisterPage>();
            builder.Services.AddTransient<SellProduct>();
            builder.Services.AddTransient<HomePage>();
            builder.Services.AddTransient<ProfilePage>();
            builder.Services.AddTransient<OrderPlacedPage>();
            builder.Services.AddTransient<SellerStatisticsPage>();
            builder.Services.AddTransient<ViewProduct>();
            builder.Services.AddTransient<SingleProductDetailPage>();
            builder.Services.AddTransient<SingleOrderDetailPage>();
            builder.Services.AddTransient<AllProductsPage>();
            builder.Services.AddTransient<FavouriteProductPage>();
            builder.Services.AddTransient<CategoryWiseProductPage>();

            return builder.Build();
        }
    }
}