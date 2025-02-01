using ClosetCycle.ViewModels.Buyer.HomePage;

namespace ClosetCycle.Views;

public partial class SingleProductDetailPage : ContentPage
{
    private readonly HomePageViewModel _ViewModel;
    public SingleProductDetailPage(HomePageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
        _ViewModel = viewModel;
    }

}