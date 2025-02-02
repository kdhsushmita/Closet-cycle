using ClosetCycle.ViewModels.Seller;

namespace ClosetCycle.Views.Seller;

public partial class SellerStatisticsPage : ContentPage
{
    private readonly OrderReceivedViewModel _orderReceivedViewModel;
    private readonly MyProductViewModel _myProductViewModel;
    public SellerStatisticsPage(OrderReceivedViewModel orderReceivedViewModel, MyProductViewModel myProductViewModel)
    {
		InitializeComponent();
        _orderReceivedViewModel = orderReceivedViewModel;
        _myProductViewModel = myProductViewModel;

        BindingContext = this;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _orderReceivedViewModel.LoadOrders();
        await _myProductViewModel.LoadMyProductsAsync();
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
}