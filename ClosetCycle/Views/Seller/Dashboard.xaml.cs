using ClosetCycle.ViewModels.Seller;
using ClosetCycle.Views.Shared;

namespace ClosetCycle.Views.Seller;

public partial class Dashboard : ContentPage
{
	public Dashboard(DashboardViewModel dashboardViewModel)
	{
		InitializeComponent();
        BindingContext = dashboardViewModel;
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        bool confirmLogout = await DisplayAlert("Logout", "Are you sure you want to logout?", "Yes", "No");

        if (confirmLogout)
        {
            await Shell.Current.GoToAsync($"//{nameof(LoginPage)}");
        }
    }
}