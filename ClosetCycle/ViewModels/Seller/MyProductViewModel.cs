using ClosetCycle.Models.ProductModel;
using ClosetCycle.Repository.Interfaces.ProductInterface;
using ClosetCycle.Repository.Interfaces.Authentication;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using ClosetCycle.Repository.Implementations.ProductImplementation;

namespace ClosetCycle.ViewModels.Seller
{
    public partial class MyProductViewModel : ObservableObject
    {
        private readonly IProductRepository _ProductRepository;
        private readonly IUserRepository _UserRepository;

        [ObservableProperty]
        private ObservableCollection<Product> products = new ObservableCollection<Product>();

        public MyProductViewModel(IProductRepository productRepository, IUserRepository userRepository)
        {
            _ProductRepository = productRepository;
            _UserRepository = userRepository;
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
                }
            }
        }
    }
}
