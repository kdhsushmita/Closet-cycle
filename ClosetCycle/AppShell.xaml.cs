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
            Routing.RegisterRoute(nameof(LoginPage), typeof(LoginPage));
            Routing.RegisterRoute(nameof(RegisterPage), typeof(RegisterPage));
            Routing.RegisterRoute(nameof(OrderReceivedPage), typeof(OrderReceivedPage));
            Routing.RegisterRoute(nameof(OrderPlacedPage), typeof(OrderPlacedPage));
            Routing.RegisterRoute(nameof(ProductDetailPage), typeof(ProductDetailPage));
            //Routing.RegisterRoute(nameof(SellerStatisticsPage), typeof(SellerStatisticsPage));
            Routing.RegisterRoute(nameof(Dashboard), typeof(Dashboard));
            Routing.RegisterRoute(nameof(ProfilePage), typeof(ProfilePage));

        }
    }
}
