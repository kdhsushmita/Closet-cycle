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
    public partial class SellProductViewModel : ObservableObject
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

        [ObservableProperty]
        private bool isCashOnDeliverySelected;

        [ObservableProperty]
        private bool isCreditCardSelected;

        [ObservableProperty]
        private bool isDebitCardSelected;

        [ObservableProperty]
        private bool isOnlinePaymentSelected;

        [ObservableProperty]
        private int productRating;

        public SellProductViewModel(IProductRepository productRepository, IUserRepository userRepository)
        {
            _ProductRepository = productRepository;
            _UserRepository = userRepository;
        }

        partial void OnReturnPolicyYesChanged(bool value)
        {
            if (value) ReturnPolicyNo = false; 
        }

        partial void OnReturnPolicyNoChanged(bool value)
        {
            if (value) ReturnPolicyYes = false; 
        }

        [RelayCommand]
        private async Task AddProduct()
        {
            if (string.IsNullOrEmpty(Name) ||
                string.IsNullOrEmpty(Condition) ||
                string.IsNullOrEmpty(Brand) ||  
                Price <= 0 ||
                string.IsNullOrEmpty(Description) ||
                string.IsNullOrEmpty(Category) ||
                string.IsNullOrEmpty(TargetAudience) ||
                string.IsNullOrEmpty(ImagePath) ||
                (!ReturnPolicyYes && !ReturnPolicyNo)) // Ensures at least one return policy is selected
                    {
                        await Application.Current.MainPage.DisplayAlert("Validation Error",
                                                                       "Please fill in all required fields.",
                                                                       "OK");
                        return;
                    }

            try
            {
                var loggedInUser = await _UserRepository.GetLoggedInUserAsync();

                var selectedPaymentOptions = new List<string>();

                if (IsCashOnDeliverySelected) selectedPaymentOptions.Add("Cash on Delivery");
                if (IsCreditCardSelected) selectedPaymentOptions.Add("Credit Card");
                if (IsDebitCardSelected) selectedPaymentOptions.Add("Debit Card");
                if (IsOnlinePaymentSelected) selectedPaymentOptions.Add("Online Payment");

                var paymentOptionsString = string.Join(", ", selectedPaymentOptions);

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
                    SellerId = loggedInUser.Id,
                    SellerName = loggedInUser.Name,
                    PaymentOptions = paymentOptionsString,
                    ProductRating = ProductRating
                };

                int result = await _ProductRepository.AddProduct(newProduct);

                if (result > 0)
                {
                    Products.Add(newProduct);

                    await Application.Current.MainPage.DisplayAlert("Success", "Product added for sale", "OK");

                    Name = string.Empty;
                    Brand = string.Empty;
                    Condition = string.Empty;
                    Price = 0;
                    Description = string.Empty;
                    Category = string.Empty;
                    TargetAudience = string.Empty;
                    // Warranty = string.Empty;
                    ReturnPolicyYes = false;
                    ReturnPolicyNo = false;
                    ImagePath = string.Empty;
                    ProductRating = 0;

                    IsCashOnDeliverySelected = false;
                    IsCreditCardSelected = false;
                    IsDebitCardSelected = false;
                    IsOnlinePaymentSelected = false;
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
