using ClosetCycle.Repository.Interfaces.Authentication;
using ClosetCycle.ViewModels.Authentication;
using ClosetCycle.Views.Shared;
using System;

namespace ClosetCycle.Views.Buyer;

public partial class ProfilePage : ContentPage
{
    private bool _isFaqExpanded = false;

    public ProfilePage(LoginViewModel loginViewModel)
    {
        InitializeComponent();
        BindingContext = loginViewModel;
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

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is LoginViewModel viewModel)
        {
            // Checking if role is available before accessing it
            if (!string.IsNullOrEmpty(viewModel.LoggedInUserRole) && viewModel.LoggedInUserRole == "Seller")
            {
                MyOrdersSection.IsVisible = false;
                MyOrdersSectionSeperator.IsVisible = false;
            }
        }
    }
}
