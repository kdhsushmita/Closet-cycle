using ClosetCycle.Models.ProductModel;
using ClosetCycle.Repository.Implementations.ProductImplementation;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClosetCycle.ViewModels.Seller
{
    public partial class DashboardViewModel : ObservableObject
    {
        private readonly IProductRepository _ProductRepository;

        [ObservableProperty]
        private ObservableCollection<Product> products = new ObservableCollection<Product>();

        [ObservableProperty]
        private string name;

        [ObservableProperty]
        private string condition;

        [ObservableProperty]
        private decimal price;

        [ObservableProperty]
        private string description;

        public DashboardViewModel(IProductRepository productRepository)
        {
            _ProductRepository = productRepository;
        }

        [RelayCommand]
        private async Task AddProduct()
        {
            if (string.IsNullOrEmpty(Name) || Price <= 0)
            {
                return;
            }

            var newProduct = new Product
            {
                Name = Name,
                Condition = Condition,
                Price = Price,
                Description = Description,
            };

            try
            {
                int result = await _ProductRepository.AddProduct(newProduct);

                if (result > 0)
                {
                    Products.Add(newProduct);

                    await Application.Current.MainPage.DisplayAlert("Success", "Product added for sale", "OK");

                    Name = string.Empty;
                    Condition = string.Empty;
                    Price = 0;
                    Description = string.Empty;

                }
                else
                {
                    await Application.Current.MainPage.DisplayAlert("Error", "Failed to add product", "OK");
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Error", "An error occurred while adding the product", "OK");
                Console.WriteLine($"Error adding product: {ex.Message}");
            }
        }
    }
}
