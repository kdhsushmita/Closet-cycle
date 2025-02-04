using ClosetCycle.Models.ProductModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClosetCycle.Repository.Implementations.ProductImplementation
{
    public interface IProductRepository
    {
        Task<int> AddProduct(Product product);
        Task<ObservableCollection<Product>> GetAllProductsAsync();
        Task<Product> GetProductByIdAsync(int productId);
        Task<ObservableCollection<string>> GetAllCategoriesAsync();
        Task<ObservableCollection<Product>> GetProductsByCategoryAsync(string category);
        Task<ObservableCollection<Product>> GetThreeLeastExpensiveProductsAsync();
        Task<List<Product>> GetProductsBySellerIdAsync(int userId);
        Task<int> DeleteProductAsync(int productId);
        Task<int> UpdateProductAsync(Product product);
    }
}
