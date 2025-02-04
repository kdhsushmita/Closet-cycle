using ClosetCycle.Models.ProductModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClosetCycle.Repository.Implementations.ProductImplementation
{
    public interface IFavoriteRepository
    {
        Task<List<FavoriteModel>> GetFavoriteProductsAsync(int userId);
        Task AddToFavoritesAsync(FavoriteModel favorite);
        Task RemoveFromFavoritesAsync(int productId, int userId);
        Task<bool> IsFavoriteAsync(int productId, int userId);
        Task<Product> GetProductByIdAsync(int productId);
    }
}
