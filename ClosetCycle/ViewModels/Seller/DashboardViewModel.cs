using ClosetCycle.Models.ProductModel;
using ClosetCycle.Repository.Implementations.ProductImplementation;
using ClosetCycle.Repository.Interfaces.Authentication;
using ClosetCycle.Views.Seller;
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
        private readonly IUserRepository _UserRepository;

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

        [ObservableProperty]
        private string category;

        [ObservableProperty]
        private string targetAudience;

        [ObservableProperty]
        private string warranty;

        [ObservableProperty]
        private bool returnPolicyYes;

        [ObservableProperty]
        private bool returnPolicyNo;

        [ObservableProperty]
        private string imagePath;

        [ObservableProperty]
        private string brand;

        public DashboardViewModel(IProductRepository productRepository, IUserRepository userRepository)
        {
            _ProductRepository = productRepository;
            _UserRepository = userRepository;
        }

        [RelayCommand]
        private async Task AddProduct()
        {
            if (string.IsNullOrEmpty(Name) || Price <= 0)
            {
                return;
            }

            try
            {
                var loggedInUser = await _UserRepository.GetLoggedInUserAsync();

                var newProduct = new Product
                {
                    Name = Name,
                    Condition = Condition,
                    Brand = Brand,
                    Price = Price,
                    Description = Description,
                    Category = Category,            
                    TargetAudience = TargetAudience, 
                    //Warranty = Warranty,            
                    ReturnPolicyYes = ReturnPolicyYes,  
                    ReturnPolicyNo = ReturnPolicyNo,   
                    ImagePath = ImagePath,          
                    SellerId = loggedInUser.Id       
                };

                int result = await _ProductRepository.AddProduct(newProduct);

                if (result > 0)
                {
                    Products.Add(newProduct);

                    await Application.Current.MainPage.DisplayAlert("Success", "Product added for sale", "OK");

                    Name = string.Empty;
                    brand = string.Empty;
                    Condition = string.Empty;
                    Price = 0;
                    Description = string.Empty;
                    Category = string.Empty;
                    TargetAudience = string.Empty;
                   // Warranty = string.Empty;
                    ReturnPolicyYes = false;
                    ReturnPolicyNo = false;
                    ImagePath = string.Empty;  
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


        [RelayCommand]
        private async void ViewOrders()
        {
            try
            {
                await Shell.Current.GoToAsync(nameof(OrderReceivedPage));
            }
            catch (Exception ex)
            {
                await App.Current.MainPage.DisplayAlert("Error", $"Failed to navigate to orders: {ex.Message}", "OK");
            }
        }
    }
}
