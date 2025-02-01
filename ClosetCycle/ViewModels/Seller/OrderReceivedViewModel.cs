using ClosetCycle.Models.OrderModel;
using ClosetCycle.Models.ProductModel;
using ClosetCycle.Repository.Implementations.OrderImplementation;
using ClosetCycle.Repository.Implementations.ProductImplementation;
using ClosetCycle.Repository.Interfaces.Authentication;
using ClosetCycle.Repository.Interfaces.OrderInterface;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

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

        public OrderReceivedViewModel(IOrderRepository orderRepository, IUserRepository userRepository,IProductRepository productRepository)
        {
            _OrderRepository = orderRepository;
            _UserRepository = userRepository;
            _ProductRepository = productRepository;

            CurrentDate = DateTime.Now.ToString("d MMMM yyyy");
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

                if (fetchedOrders == null || !fetchedOrders.Any())
                {
                    await Application.Current.MainPage.DisplayAlert("Orders", "No orders found.", "OK");
                    return;
                }

                Orders.Clear();
                foreach (var order in fetchedOrders)
                {
                    Orders.Add(order);
                }

                string orderDetails = string.Join("\n\n", fetchedOrders.Select(o =>
                    $"Order ID: {o.OrderId}\n" +
                    $"Date: {o.OrderDate:dd MMM yyyy}\n" 
                ));

              //  await Application.Current.MainPage.DisplayAlert("Your Orders", orderDetails, "OK");
            }
        }

    }
}
