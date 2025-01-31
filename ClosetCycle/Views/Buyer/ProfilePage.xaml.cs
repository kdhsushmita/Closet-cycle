using ClosetCycle.ViewModels.Buyer.HomePage;
using ClosetCycle.Views.Shared;

namespace ClosetCycle.Views.Buyer;

public partial class ProfilePage : ContentPage
{
    private bool _isFaqExpanded = false;
    public ProfilePage(HomePageViewModel homePageViewModel)
    {
        InitializeComponent();
        BindingContext = homePageViewModel;
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        bool confirmLogout = await DisplayAlert("Logout", "Are you sure you want to logout?", "Yes", "No");

        if (confirmLogout)
        {
            await Shell.Current.GoToAsync($"//{nameof(LoginPage)}");
        }
    }

    private void OnFaqTapped(object sender, EventArgs e)
    {
        _isFaqExpanded = !_isFaqExpanded;
        FaqFactsLayout.IsVisible = _isFaqExpanded;

        ArrowIcon.Source = _isFaqExpanded ? "arrow_ups.png" : "down_arrow.png";
    }

    private async void OnOrdersTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(OrderPlacedPage));
    }
}