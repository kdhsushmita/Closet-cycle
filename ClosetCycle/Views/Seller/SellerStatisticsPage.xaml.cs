using ClosetCycle.ViewModels.Buyer.HomePage;
using ClosetCycle.ViewModels.Seller;

namespace ClosetCycle.Views.Seller;

public partial class SellerStatisticsPage : ContentPage
{
    private readonly OrderReceivedViewModel _orderReceivedViewModel;
    private readonly MyProductViewModel _myProductViewModel;
    private readonly HomePageViewModel _homePageViewModel;

    public SellerStatisticsPage(OrderReceivedViewModel orderReceivedViewModel, MyProductViewModel myProductViewModel, HomePageViewModel homePageViewModel)
    {
		InitializeComponent();
        _orderReceivedViewModel = orderReceivedViewModel;
        _myProductViewModel = myProductViewModel;
        _homePageViewModel = homePageViewModel;

        BindingContext = this;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _orderReceivedViewModel.LoadOrders();
        await _myProductViewModel.LoadMyProductsAsync();
        await _homePageViewModel.LoadUserData();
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

    public MyProductViewModel MyProducts => _myProductViewModel;
    public OrderReceivedViewModel MyOrders => _orderReceivedViewModel;
    public HomePageViewModel MyUserDetails => _homePageViewModel;
}