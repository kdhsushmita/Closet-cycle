using ClosetCycle.ViewModels.Buyer.HomePage;

namespace ClosetCycle.Views.Buyer;

public partial class CategoryWiseProductPage : ContentPage
{
    private readonly HomePageViewModel _homeViewModel;

    public CategoryWiseProductPage(HomePageViewModel homeViewModel)
	{
		InitializeComponent();
        _homeViewModel = homeViewModel;

        BindingContext = _homeViewModel;
    }
}