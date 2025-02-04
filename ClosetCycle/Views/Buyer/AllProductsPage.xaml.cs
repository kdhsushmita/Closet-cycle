using ClosetCycle.ViewModels.Buyer.HomePage;

namespace ClosetCycle.Views.Buyer;

public partial class AllProductsPage : ContentPage
{
	public AllProductsPage(HomePageViewModel homePageViewModel)
	{
		InitializeComponent();
        BindingContext = homePageViewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is HomePageViewModel viewModel)
        {
            await viewModel.LoadProductsAsync();
        }
    }
}