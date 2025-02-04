using ClosetCycle.ViewModels.Buyer;
using ClosetCycle.ViewModels.Buyer.HomePage;

namespace ClosetCycle.Views.Buyer;

public partial class FavouriteProductPage : ContentPage
{
    private readonly FavouriteViewModel _favouriteViewModel;
    private readonly HomePageViewModel _homePageViewModel;

    public FavouriteProductPage(FavouriteViewModel favouriteViewModel, HomePageViewModel homePageViewModel)
    {
        InitializeComponent();
        _favouriteViewModel = favouriteViewModel;
        _homePageViewModel = homePageViewModel;

        BindingContext = this;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _favouriteViewModel.LoadFavorites();
    }

    public FavouriteViewModel MyFavourites => _favouriteViewModel;
    public HomePageViewModel MyProductDetails => _homePageViewModel;

}
