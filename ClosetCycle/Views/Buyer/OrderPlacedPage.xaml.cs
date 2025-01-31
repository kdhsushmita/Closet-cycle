using ClosetCycle.ViewModels.Seller;
using Microsoft.Maui.Controls;

namespace ClosetCycle.Views.Buyer
{
    public partial class OrderPlacedPage : ContentPage
    {
        private readonly OrderReceivedViewModel _viewModel;

        public OrderPlacedPage(OrderReceivedViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = _viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.LoadOrders();
        }
    }
}
