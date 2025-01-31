using ClosetCycle.Repository.Implementations.OrderImplementation;
using ClosetCycle.Repository.Implementations.ProductImplementation;
using ClosetCycle.Repository.Interfaces.Authentication;
using ClosetCycle.ViewModels.Buyer.HomePage;

namespace ClosetCycle.Views
{
    [QueryProperty("ProductId", "ProductId")] 
    public partial class ProductDetailPage : ContentPage
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IProductRepository _productRepository;
        private readonly IUserRepository _userRepository;

        public int ProductId { get; set; }

        public ProductDetailPage(IOrderRepository orderRepository, IProductRepository productRepository, IUserRepository userRepository)
        {
            InitializeComponent();
            _orderRepository = orderRepository;
            _productRepository = productRepository;
            _userRepository = userRepository;

            BindingContext = new HomePageViewModel(orderRepository, productRepository, userRepository);
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            var product = await _productRepository.GetProductByIdAsync(ProductId);

            if (product != null)
            {
                if (BindingContext is HomePageViewModel viewModel)
                {
                    viewModel.SelectedProduct = product;
                }

                string productDetails = $"Product ID: {product.ProductId}\n" +
                                $"Name: {product.Name}\n" +
                                $"Category: {product.Category}\n" +
                                $"Condition: {product.Condition}\n" +
                                $"Brand: {product.Brand}\n" +
                                $"Price: {product.Price:C}\n" +
                                $"Description: {product.Description}\n" +
                                $"Target Audience: {product.TargetAudience}";

                await DisplayAlert("Product Details", productDetails, "OK");
            }
            else
            {
                await DisplayAlert("Error", "Product not found.", "OK");
            }
        }
    }
}
