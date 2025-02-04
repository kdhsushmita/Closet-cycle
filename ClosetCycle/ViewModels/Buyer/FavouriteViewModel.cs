using ClosetCycle.Models.ProductModel;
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

namespace ClosetCycle.ViewModels.Buyer
{
    public partial class FavouriteViewModel : ObservableObject
    {
        private readonly IFavoriteRepository _FavouriteRepository;
        private readonly IUserRepository _UserRepository;
        private readonly IProductRepository _ProductRepository;

        //[ObservableProperty]
        //private string _favoriteImageSource = "heart2.png";  // Default image

        public ObservableCollection<FavoriteModel> FavoriteProducts { get; set; } = new ObservableCollection<FavoriteModel>();

        public IAsyncRelayCommand<Product> ToggleFavoriteCommand { get; }

        public FavouriteViewModel(IFavoriteRepository favouriteRepository, IUserRepository userRepository, IProductRepository productRepository)
        {
            _FavouriteRepository = favouriteRepository;
            _UserRepository = userRepository;
            _ProductRepository = productRepository;
            ToggleFavoriteCommand = new AsyncRelayCommand<Product>(ToggleFavorite);
        }

        public async Task LoadFavorites()
        {
            var loggedInUser = await _UserRepository.GetLoggedInUserAsync();
            
            if (loggedInUser == null)
            {
                await Application.Current.MainPage.DisplayAlert("Error", "No user is logged in.", "OK");
                return;
            }
            else
            {
                var favorites = await _FavouriteRepository.GetFavoriteProductsAsync(loggedInUser.Id);
                FavoriteProducts.Clear();
                foreach (var fav in favorites)
                {
                    FavoriteProducts.Add(fav);
                }
            }
        }

        private async Task ToggleFavorite(Product product)
        {
            if (product == null) return;

            var loggedInUser = await _UserRepository.GetLoggedInUserAsync();

            bool isFavorite = await _FavouriteRepository.IsFavoriteAsync(product.ProductId, loggedInUser.Id);

            if (isFavorite)
            {
                await _FavouriteRepository.RemoveFromFavoritesAsync(product.ProductId, loggedInUser.Id);
                var itemToRemove = FavoriteProducts.FirstOrDefault(f => f.ProductId == product.ProductId);
                if (itemToRemove != null)
                {
                    FavoriteProducts.Remove(itemToRemove);
                }
                product.FavoriteImagePath = "heart.png";
                await _ProductRepository.UpdateProductAsync(product);

                await Application.Current.MainPage.DisplayAlert(
                     "Product Removed",
                     $"{product.Name} has been removed from your favorites!",
                     "OK"
                 );
            }
            else
            {
                var newFavorite = new FavoriteModel
                {
                    ProductId = product.ProductId,
                    ProductName = product.Name,
                    ImagePath = product.ImagePath,
                    Price = product.Price,
                    UserId = loggedInUser.Id,
                };

                await _FavouriteRepository.AddToFavoritesAsync(newFavorite);
                FavoriteProducts.Add(newFavorite);

                product.FavoriteImagePath = "heart2.png";
                await _ProductRepository.UpdateProductAsync(product);

                await Application.Current.MainPage.DisplayAlert(
                    "Product Added",
                    $"{product.Name} has been added to your favorites!",
                    "OK"
                );
            }
        }

    }

}

