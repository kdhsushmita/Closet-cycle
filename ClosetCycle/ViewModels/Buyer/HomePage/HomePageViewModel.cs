using ClosetCycle.Models.OrderModel;
using ClosetCycle.Models.ProductModel;
using ClosetCycle.Repository.Implementations.OrderImplementation;
using ClosetCycle.Repository.Implementations.ProductImplementation;
using ClosetCycle.Repository.Interfaces.Authentication;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClosetCycle.ViewModels.Buyer.HomePage
{
    public partial class HomePageViewModel : ObservableObject
    {
        private readonly IProductRepository _ProductRepository;
        private readonly IOrderRepository _OrderRepository;
        private readonly IUserRepository _UserRepository;

        public ObservableCollection<Product> Products { get; set; } = new ObservableCollection<Product>();
        public ObservableCollection<Order> Orders { get; } = new ObservableCollection<Order>();

        public HomePageViewModel(IOrderRepository orderRepository, IProductRepository productRepository, IUserRepository userRepository)
        {
            _OrderRepository = orderRepository;
            _ProductRepository = productRepository;
            _UserRepository = userRepository;
        }

        public async Task LoadProductsAsync()
        {
            try
            {
                var productsFromDb = await _ProductRepository.GetAllProductsAsync(); 
                
                Products.Clear();

                foreach (var product in productsFromDb)
                {
                    Products.Add(product); 
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading products: {ex.Message}");
            }
        }

        [RelayCommand]
        async Task PlaceOrder(object tappedList)
        {
            try
            {

                var selectedProduct = tappedList as Product;
                if (selectedProduct == null)
                {
                    await App.Current.MainPage.DisplayAlert("Error", "Invalid product selection.", "OK");
                    return;
                }

                var buyer = await _UserRepository.GetLoggedInUserAsync();
                if (buyer == null)
                {
                    await App.Current.MainPage.DisplayAlert("Error", "no buyer", "OK");
                    return;
                }

                var seller = await _UserRepository.GetUserByIdAsync(selectedProduct.SellerId);

                if (seller == null)
                {
                    await App.Current.MainPage.DisplayAlert("Error", "no seller", "OK");
                    return;
                }

                var order = new Order
                {
                    ProductId = selectedProduct.ProductId,
                    SellerId = seller.Id,
                    SellerName = seller.Name,
                    SellerEmail = seller.Email,
                    SellerPhone = seller.Phone,
                    SellerUsername = seller.Username,
                    BuyerId = buyer.Id,
                    BuyerName = buyer.Name,
                    BuyerEmail = buyer.Email,
                    BuyerPhone = buyer.Phone,
                    BuyerUsername = buyer.Username,
                    OrderDate = DateTime.UtcNow,
                };

                var orderDetails = $"Order placed successfully! \n\n" +
                       $"Product: {selectedProduct.Name} \n" +
                       $"Seller: {seller.Name} \n" +
                       $"Buyer: {buyer.Username} \n" +
                       $"Order Date: {order.OrderDate:yyyy-MM-dd HH:mm:ss}";


                await _OrderRepository.AddOrderAsync(order);

                await App.Current.MainPage.DisplayAlert("Success, Order Summary", orderDetails, "OK");

            }
            catch (Exception ex)
            {
                await App.Current.MainPage.DisplayAlert("Error", $"Failed to place order: {ex.Message}", "OK");
            }
        }
    }
}
