using ClosetCycle.Models.ProductModel;
using ClosetCycle.Repository.Interfaces.ProductInterface;
using ClosetCycle.Repository.Interfaces.Authentication;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using ClosetCycle.Repository.Implementations.ProductImplementation;
using System.Windows.Input;

namespace ClosetCycle.ViewModels.Seller
{
    public partial class MyProductViewModel : ObservableObject
    {
        private readonly IProductRepository _ProductRepository;
        private readonly IUserRepository _UserRepository;

        [ObservableProperty]
        private ObservableCollection<Product> products = new ObservableCollection<Product>();

        public ICommand DeleteProductByIdCommand { get; }

        [ObservableProperty]
        private int productCount;

        public ICommand NavigateToViewProductPageCommand { get; }

        public MyProductViewModel(IProductRepository productRepository, IUserRepository userRepository)
        {
            _ProductRepository = productRepository;
            _UserRepository = userRepository;

            DeleteProductByIdCommand = new Command<int>(async (productId) => await DeleteProductByIdAsync(productId));

            NavigateToViewProductPageCommand = new Command(async () =>
            {
                await Shell.Current.GoToAsync("ViewProduct");
            });
        }

        public async Task LoadMyProductsAsync()
        {
            var loggedInUser = await _UserRepository.GetLoggedInUserAsync();
            if (loggedInUser != null)
            {
                var myProducts = await _ProductRepository.GetProductsBySellerIdAsync(loggedInUser.Id);

                if (myProducts != null)
                {
                    Products.Clear();
                    foreach (var product in myProducts)
                    {
                        Products.Add(product);
                    }

                    ProductCount = Products.Count;
                }
            }
        }

        private async Task DeleteProductByIdAsync(int productId)
        {
            bool confirm = await App.Current.MainPage.DisplayAlert("Confirm", "Do you want to delete this product?", "Yes", "No");
            if (confirm)
            {
                int rowsAffected = await _ProductRepository.DeleteProductAsync(productId);
                if (rowsAffected > 0)
                {
                    var productToRemove = Products.FirstOrDefault(p => p.ProductId == productId);
                    if (productToRemove != null)
                    {
                        Products.Remove(productToRemove);
                    }
                }
                else
                {
                    await App.Current.MainPage.DisplayAlert("Error", "Failed to delete the product. Try again.", "OK");
                }
            }
        }
    }
}
