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

}