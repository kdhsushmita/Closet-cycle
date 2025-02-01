using ClosetCycle.ViewModels.Seller;

namespace ClosetCycle.Views.Seller;

public partial class SellerStatisticsPage : ContentPage
{
    private readonly OrderReceivedViewModel _viewModel;
    public SellerStatisticsPage(OrderReceivedViewModel viewModel)
	{
		InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadOrders();
    }
    private async void OnMyProductsTapped(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("ViewProduct");
    }

    private async void OnSellProductsTapped(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("SellProduct");
    }

    private async void OnProfileTapped(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("ProfilePage");
    }


}