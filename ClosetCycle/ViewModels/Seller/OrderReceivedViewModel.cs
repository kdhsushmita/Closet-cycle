using ClosetCycle.Models.OrderModel;
using ClosetCycle.Models.ProductModel;
using ClosetCycle.Repository.Implementations.OrderImplementation;
using ClosetCycle.Repository.Implementations.ProductImplementation;
using ClosetCycle.Repository.Interfaces.Authentication;
using ClosetCycle.Repository.Interfaces.OrderInterface;
using ClosetCycle.Views.Seller;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ClosetCycle.ViewModels.Seller
{
    public partial class OrderReceivedViewModel : ObservableObject
    {
        private readonly IOrderRepository _OrderRepository;
        private readonly IUserRepository _UserRepository;
        private readonly IProductRepository _ProductRepository;

        [ObservableProperty]
        private ObservableCollection<Order> orders = new ObservableCollection<Order>();

        [ObservableProperty]
        private string _CurrentDate;

        [ObservableProperty]
        private int orderCount;

        public ICommand NavigateToAddProductPageCommand { get; }

        public ICommand GetOrderByIdCommand { get; }

        [ObservableProperty]
        private Order _SelectedOrder;

        public OrderReceivedViewModel(IOrderRepository orderRepository, IUserRepository userRepository,IProductRepository productRepository)
        {
            _OrderRepository = orderRepository;
            _UserRepository = userRepository;
            _ProductRepository = productRepository;

            CurrentDate = DateTime.Now.ToString("d MMMM yyyy");

            NavigateToAddProductPageCommand = new Command(async () =>
            {
                await Shell.Current.GoToAsync("SellProduct");
            });

            GetOrderByIdCommand = new Command<int>(async (OrderId) => await GetOrderByIdAsync(OrderId));
        }

        public async Task LoadOrders()
        {
            var loggedInUser = await _UserRepository.GetLoggedInUserAsync();

            if (loggedInUser == null)
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Failed to fetch user data", "OK");
            }
            else
            {
                var fetchedOrders = await _OrderRepository.GetOrdersByUserIdAsync(loggedInUser.Id);

                Orders.Clear();
                foreach (var order in fetchedOrders)
                {
                    Orders.Add(order);
                }
                OrderCount = Orders.Count;
            }
        }

        private async Task GetOrderByIdAsync(int OrderId)
        {
            try
            {
                var result = await _OrderRepository.GetOrderByIdAsync(OrderId);
                if (result != null)
                {
                    _SelectedOrder = result;

                    var navParam = new Dictionary<string, object>
                    {
                        { "OrderDetail", result }
                    };

                    await AppShell.Current.GoToAsync(nameof(SingleOrderDetailPage), navParam);
                }
                else
                {
                    await Shell.Current.DisplayAlert("Error", "Order not found.", "OK");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Failed to fetch order details: {ex.Message}", "OK");
            }

        }

    }
}
