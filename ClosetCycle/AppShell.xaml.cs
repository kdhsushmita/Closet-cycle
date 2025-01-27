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
            Routing.RegisterRoute(nameof(HomePage), typeof(HomePage));
            Routing.RegisterRoute(nameof(Dashboard), typeof(Dashboard));
        }
    }
}
