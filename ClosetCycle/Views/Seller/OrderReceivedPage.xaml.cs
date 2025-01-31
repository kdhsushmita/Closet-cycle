using ClosetCycle.ViewModels.Seller;

namespace ClosetCycle.Views.Seller
{
    [QueryProperty("ViewModel", "viewModel")]
    public partial class OrderReceivedPage : ContentPage
    {
        public OrderReceivedViewModel ViewModel { get; set; }

        public OrderReceivedPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (ViewModel != null)
            {
                await ViewModel.LoadOrders();
            }
            else
            {
                await App.Current.MainPage.DisplayAlert("Error", "BindingContext is not set properly", "OK");
            }
        }
    }
}
