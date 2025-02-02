using ClosetCycle.ViewModels.Seller;

namespace ClosetCycle.Views.Seller;

public partial class SingleOrderDetailPage : ContentPage
{
    private readonly OrderReceivedViewModel _ViewModel;
    public SingleOrderDetailPage(OrderReceivedViewModel viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
        _ViewModel = viewModel;
    }
}

