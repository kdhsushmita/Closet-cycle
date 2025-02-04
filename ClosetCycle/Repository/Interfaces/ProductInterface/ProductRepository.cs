using ClosetCycle.Repository.Implementations.ProductImplementation;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClosetCycle.Data;
using System.Collections.ObjectModel;
using ClosetCycle.Models.ProductModel;

namespace ClosetCycle.Repository.Interfaces.ProductInterface
{
    public class ProductRepository : IProductRepository
    {
        private readonly SQLiteAsyncConnection _Connection;

        public ProductRepository(DbConfig dbConfig)
        {
            _Connection = dbConfig.GetConnection();
        }

        public async Task<int> AddProduct(Product product)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            try
            {
                product.FavoriteImagePath = "heart.png";
                return await _Connection.InsertAsync(product);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add the product to the database.", ex);
            }
        }

        public async Task<ObservableCollection<Product>> GetAllProductsAsync()
        {
            var products = await _Connection.Table<Product>().ToListAsync();
            return new ObservableCollection<Product>(products);
        }

        public async Task<Product> GetProductByIdAsync(int productId)
        {
            var product = await _Connection.Table<Product>().FirstOrDefaultAsync(p => p.ProductId == productId);
            return product;
        }

        public async Task<ObservableCollection<string>> GetAllCategoriesAsync()
        {
            var products = await _Connection.Table<Product>().ToListAsync(); 
            var categories = products.Select(p => p.Category).Distinct().ToList(); // LINQ on in-memory list
            return new ObservableCollection<string>(categories);
        }

        public async Task<ObservableCollection<Product>> GetProductsByCategoryAsync(string category)
        {
            var products = await _Connection.Table<Product>()
                                            .Where(p => p.Category == category)
                                            .ToListAsync();
            return new ObservableCollection<Product>(products);
        }

        public async Task<ObservableCollection<Product>> GetThreeLeastExpensiveProductsAsync()
        {
                var products = await _Connection.Table<Product>()
                                                .OrderBy(p => p.Price)
                                                .Take(3)
                                                .ToListAsync();
                return new ObservableCollection<Product>(products);
        }

        public async Task<List<Product>> GetProductsBySellerIdAsync(int userId)
        {
            return await _Connection.Table<Product>().Where(p => p.SellerId == userId).ToListAsync();
        }
       
        public async Task<int> DeleteProductAsync(int productId)
        {
            var product = await _Connection.Table<Product>().FirstOrDefaultAsync(p => p.ProductId == productId);
            if (product != null)
            {
                return await _Connection.DeleteAsync(product);
            }
            return 0; 
        }

        public async Task<int> UpdateProductAsync(Product product)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            try
            {
                return await _Connection.UpdateAsync(product);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update the product in the database.", ex);
            }
        }

    }
}
