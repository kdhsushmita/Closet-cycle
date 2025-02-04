using ClosetCycle.Data;
using ClosetCycle.Models.ProductModel;
using ClosetCycle.Repository.Implementations.ProductImplementation;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClosetCycle.Repository.Interfaces.ProductInterface
{
    public class FavouriteRepository : IFavoriteRepository
    {
        private readonly SQLiteAsyncConnection _Connection;

        public FavouriteRepository(DbConfig dbConfig)
        {
            _Connection = dbConfig.GetConnection();
        }

        public async Task<List<FavoriteModel>> GetFavoriteProductsAsync(int userId)
        {
            var favorites = await _Connection.Table<FavoriteModel>()
                                       .Where(f => f.UserId == userId)
                                       .ToListAsync();
            return favorites;
        }

        public async Task AddToFavoritesAsync(FavoriteModel favorite)
        {
            await _Connection.InsertAsync(favorite);
        }

        public async Task RemoveFromFavoritesAsync(int productId, int userId)
        {
            var favorite = await _Connection.Table<FavoriteModel>()
                                            .FirstOrDefaultAsync(f => f.ProductId == productId && f.UserId == userId);
            if (favorite != null)
            {
                await _Connection.DeleteAsync(favorite);
            }
        }

        // Checking if a product is already in favorites
        public async Task<bool> IsFavoriteAsync(int productId, int userId)
        {
            var favorite = await _Connection.Table<FavoriteModel>()
                                            .FirstOrDefaultAsync(f => f.ProductId == productId && f.UserId == userId);
            return favorite != null;
        }

        public async Task<Product> GetProductByIdAsync(int productId)
        {
            var product = await _Connection.Table<Product>().FirstOrDefaultAsync(p => p.ProductId == productId);
            return product;
        }
    }
}
