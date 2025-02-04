using ClosetCycle.Models.OrderModel;
using ClosetCycle.Models.ProductModel;
using ClosetCycle.Repository.Implementations.OrderImplementation;
using ClosetCycle.Repository.Implementations.ProductImplementation;
using ClosetCycle.Repository.Interfaces.Authentication;
using ClosetCycle.Views;
using ClosetCycle.Views.Buyer;
using ClosetCycle.Views.Shared;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Nest;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ClosetCycle.ViewModels.Buyer.HomePage
{
    public partial class HomePageViewModel : ObservableObject
    {

        private readonly IProductRepository _ProductRepository;
        private readonly IOrderRepository _OrderRepository;
        private readonly IUserRepository _UserRepository;

        public ObservableCollection<Product> Products { get; set; } = new ObservableCollection<Product>();
        public ObservableCollection<Order> Orders { get; } = new ObservableCollection<Order>();
        public ObservableCollection<CategoryModel> Categories { get; set; } = new ObservableCollection<CategoryModel>();
        public ObservableCollection<Product> LeastExpensiveProducts { get; set; } = new ObservableCollection<Product>();
        
        private readonly Dictionary<string, string> _categoryImages = new Dictionary<string, string>
        {
            { "Activewear", "product1.svg" },
            { "Skirts", "skirts.jfif" },
            { "Bags", "product1.svg" },
            { "Accessories", "product1.svg" },
            { "Dresses", "dress.PNG" },
            { "Tops", "top.PNG" },
            { "Jeans", "product1.svg" },
            { "Shorts", "shorts" },
            { "Jackets", "product1.svg" },
            { "Sweaters", "cardigan" }
        };

        [ObservableProperty]
        private string name;

        [ObservableProperty]
        private string username;

        [ObservableProperty]
        private string _productCondition;

        [ObservableProperty]
        private Product _SelectedProduct;

        //[ObservableProperty]
        //private ObservableCollection<Product> productsByCategory;
        public ObservableCollection<Product> ProductsByCategory { get; set; } = new ObservableCollection<Product>();
        public IAsyncRelayCommand<string> GetProductsByCategoryCommand { get; }

        public ObservableCollection<Product> FilteredProducts { get; set; } = new ObservableCollection<Product>();
        public ICommand GetProductByIdCommand { get; }

        public HomePageViewModel(IOrderRepository orderRepository, IProductRepository productRepository, IUserRepository userRepository)
        {
            _OrderRepository = orderRepository;
            _ProductRepository = productRepository;
            _UserRepository = userRepository;
            ProductCondition = "New";
            GetProductByIdCommand = new Command<int>(async (ProductId) => await GetProductByIdAsync(ProductId));
            GetProductsByCategoryCommand = new AsyncRelayCommand<string>(GetProductsByCategoryAsync);

            LoadUserData();
        }

        private async Task GetProductByIdAsync(int ProductId)
        {
            try
            {
                var result = await _ProductRepository.GetProductByIdAsync(ProductId);
                if (result != null)
                {
                    _SelectedProduct = result;

                    var navParam = new Dictionary<string, object>
                    {
                        { "ProductDetail", result }
                    };

                    await AppShell.Current.GoToAsync(nameof(SingleProductDetailPage), navParam);
                }
                else
                {
                    await Shell.Current.DisplayAlert("Error", "Product not found.", "OK");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Failed to fetch product details: {ex.Message}", "OK");
            }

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

                var cheapproducts = await _ProductRepository.GetThreeLeastExpensiveProductsAsync();
                LeastExpensiveProducts.Clear();
                foreach (var product in cheapproducts)
                {
                    LeastExpensiveProducts.Add(product);
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading products: {ex.Message}");
            }
        }

        public async Task LoadUserData()
        {
            try
            {
                var user = await _UserRepository.GetLoggedInUserAsync();
                if (user != null)
                {
                    Username = $"Hi {user.Username}";
                    Name = user.Name;

                }
                else
                {
                    Name = "Hi Guest";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading user data: {ex.Message}");
                Name = "Hi Guest";
            }
        }

        public async Task FetchFilteredProductsAsync()
        {
            var allProducts = await _ProductRepository.GetAllProductsAsync();
            var filteredProducts = allProducts.Where(p => p.Condition == ProductCondition).ToList();

            FilteredProducts.Clear();

            foreach (var product in filteredProducts)
            {
                FilteredProducts.Add(product);  // Update the collection
            }
        }
        
        public async Task LoadCategoriesAsync()
        {
            try
            {
                var productsFromDb = await _ProductRepository.GetAllProductsAsync();

                var uniqueCategories = productsFromDb
                    .Select(p => p.Category)
                    .Distinct()
                    .Where(c => !string.IsNullOrEmpty(c));

                Categories.Clear();

                foreach (var category in uniqueCategories)
                {
                    Categories.Add(new CategoryModel
                    {
                        CategoryName = category,
                        CategoryImagePath = _categoryImages.ContainsKey(category) ? _categoryImages[category] : "product2.svg"
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading categories: {ex.Message}");
            }
        }

        private async Task GetProductsByCategoryAsync(string category)
        {
            try
            {
                var result = await _ProductRepository.GetProductsByCategoryAsync(category);

                if (result != null && result.Count > 0)
                {
                    ProductsByCategory = new ObservableCollection<Product>(result);

                    await AppShell.Current.GoToAsync(nameof(CategoryWiseProductPage));
                }
                else
                {
                    await Shell.Current.DisplayAlert("No Products", $"No products found for {category}", "OK");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Failed to fetch product details: {ex.Message}", "OK");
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
                    Name = selectedProduct.Name,
                    Price = selectedProduct.Price,
                    ImagePath = selectedProduct.ImagePath,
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


