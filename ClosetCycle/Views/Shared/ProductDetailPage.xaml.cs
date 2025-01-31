using ClosetCycle.Models.ProductModel;
using ClosetCycle.ViewModels.Buyer.HomePage;
using Microsoft.Maui.Controls;

namespace ClosetCycle.Views.Shared
{
    public partial class ProductDetailPage : ContentPage
    {
        private readonly HomePageViewModel _viewModel;

        public ProductDetailPage(HomePageViewModel homePageViewModel)
        {
            InitializeComponent();
            _viewModel = homePageViewModel;
            BindingContext = _viewModel;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            if (_viewModel.SelectedProduct != null)
            {
                BindingContext = _viewModel.SelectedProduct;
            }
        }
    }
}
