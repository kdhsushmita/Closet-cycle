using ClosetCycle.ViewModels.Seller;

namespace ClosetCycle.Views.Seller;

public partial class OrderReceivedPage : ContentPage
{
	public OrderReceivedPage(OrderReceivedViewModel orderViewModel)
	{
		InitializeComponent();
        BindingContext = orderViewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is OrderReceivedViewModel viewModel)
        {
            await viewModel.LoadOrders();
        }
    }
}