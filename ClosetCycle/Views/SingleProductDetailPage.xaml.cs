using ClosetCycle.ViewModels.Buyer;
using ClosetCycle.ViewModels.Buyer.HomePage;

namespace ClosetCycle.Views;

public partial class SingleProductDetailPage : ContentPage
{
    private readonly HomePageViewModel _homeViewModel;
    private readonly FavouriteViewModel _favouriteViewModel;

    public SingleProductDetailPage(HomePageViewModel homeViewModel, FavouriteViewModel favouriteViewModel)
    {
        InitializeComponent();
        _homeViewModel = homeViewModel;
        _favouriteViewModel = favouriteViewModel;

        BindingContext = this;
    }

    protected override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);

        Shell.SetTabBarIsVisible(this, false);
    }

    protected override void OnNavigatedFrom(NavigatedFromEventArgs args)
    {
        base.OnNavigatedFrom(args);

        Shell.SetTabBarIsVisible(this, true);
    }
    
    public HomePageViewModel MyProducts => _homeViewModel;
    public FavouriteViewModel MyFavourites => _favouriteViewModel;

}