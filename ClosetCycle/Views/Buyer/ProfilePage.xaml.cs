using ClosetCycle.Views.Shared;

namespace ClosetCycle.Views.Buyer;

public partial class ProfilePage : ContentPage
{
	public ProfilePage()
	{
		InitializeComponent();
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