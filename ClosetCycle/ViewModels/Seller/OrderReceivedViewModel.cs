using ClosetCycle.Models.OrderModel;
using ClosetCycle.Repository.Implementations.OrderImplementation;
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

        [ObservableProperty]
        private ObservableCollection<Order> orders = new ObservableCollection<Order>();

        public OrderReceivedViewModel(IOrderRepository orderRepository, IUserRepository userRepository)
        {
            _OrderRepository = orderRepository;
            _UserRepository = userRepository;
        }

        public async Task LoadOrders()
        {
            var loggedInUser = await _UserRepository.GetLoggedInUserAsync(); 

            if(loggedInUser == null)
            {
                await Application.Current.MainPage.DisplayAlert("Error", "failed", "OK");
            }
           else
           {
                var fetchedOrders = await _OrderRepository.GetOrdersByUserIdAsync(loggedInUser.Id);

                Orders.Clear();
                foreach (var order in fetchedOrders)
                {
                    Orders.Add(order);
                }
           }
        }
    }
}
