using ClosetCycle.Views;
using ClosetCycle.Views.Buyer;
using ClosetCycle.Views.Seller;
using ClosetCycle.Views.Shared;

namespace ClosetCycle
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            //Routing.RegisterRoute(nameof(FirstSplashScreen), typeof(FirstSplashScreen));
            Routing.RegisterRoute(nameof(LoginPage), typeof(LoginPage));
            Routing.RegisterRoute(nameof(RegisterPage), typeof(RegisterPage));
            Routing.RegisterRoute(nameof(OrderPlacedPage), typeof(OrderPlacedPage));
            Routing.RegisterRoute(nameof(SellProduct), typeof(SellProduct));
            Routing.RegisterRoute(nameof(ProfilePage), typeof(ProfilePage));
            Routing.RegisterRoute(nameof(ViewProduct), typeof(ViewProduct));
            Routing.RegisterRoute(nameof(SingleProductDetailPage), typeof(SingleProductDetailPage));
            Routing.RegisterRoute(nameof(SingleOrderDetailPage), typeof(SingleOrderDetailPage));
            Routing.RegisterRoute(nameof(CategoryWiseProductPage), typeof(CategoryWiseProductPage));
        }
    }
}
