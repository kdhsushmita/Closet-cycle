using ClosetCycle.ViewModels.Seller;

namespace ClosetCycle.Views.Seller;

public partial class ViewProduct : ContentPage
{
    private readonly MyProductViewModel _viewModel;

    public ViewProduct(MyProductViewModel myProductViewModel)
    {
        InitializeComponent();
        _viewModel = myProductViewModel;
        BindingContext = _viewModel; 
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadMyProductsAsync(); 
    }
}
