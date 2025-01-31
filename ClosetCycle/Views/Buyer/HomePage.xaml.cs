using ClosetCycle.Models.ProductModel;
using ClosetCycle.ViewModels.Buyer.HomePage;
using ClosetCycle.Views.Shared;

namespace ClosetCycle.Views.Buyer;

public partial class HomePage : ContentPage
{
	public HomePage(HomePageViewModel homePageViewModel)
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
            await viewModel.LoadCategoriesAsync();
            await viewModel.FetchFilteredProductsAsync();
        }
    }

}
