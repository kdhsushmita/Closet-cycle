using ClosetCycle.Models.Authentication;
using ClosetCycle.Repository.Implementations.Authentication;
using ClosetCycle.Repository.Interfaces.Authentication;
using ClosetCycle.Views.Shared;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClosetCycle.ViewModels.Authentication
{
    public partial class RegisterViewModel : ObservableObject
    {
        private readonly IUserRepository _UserRepository;

        [ObservableProperty]
        private int _Id;

        [ObservableProperty]
        private string _Name;

        [ObservableProperty]
        private string _Email;

        [ObservableProperty]
        private string _Phone;

        [ObservableProperty]
        private string _Username;

        [ObservableProperty]
        private string _Password;

        [ObservableProperty]
        private string _Role;

        public Command RegisterCommand { get; }

        public Command NavigateToLoginCommand { get; }

        public RegisterViewModel(IUserRepository userRepository)
        {
            _UserRepository = userRepository;
            RegisterCommand = new Command(async () => await RegisterAsync());
            NavigateToLoginCommand = new Command(async () => await NavigateToLoginAsync());
        }
        private async Task NavigateToLoginAsync()
        {
            await Shell.Current.GoToAsync($"///{nameof(LoginPage)}");
        }

        private async Task RegisterAsync()
        {
            // Checking if any field is empty
            if (string.IsNullOrWhiteSpace(Name) ||
                string.IsNullOrWhiteSpace(Email) ||
                string.IsNullOrWhiteSpace(Phone) ||
                string.IsNullOrWhiteSpace(Username) ||
                string.IsNullOrWhiteSpace(Password) ||
                string.IsNullOrWhiteSpace(Role))
            {
                await Shell.Current.DisplayAlert("Validation Error", "All fields are required.", "OK");
                return;
            }

            // Checking if Email format is valid
            if (!Email.Contains("@") || !Email.Contains("."))
            {
                await Shell.Current.DisplayAlert("Validation Error", "Invalid email format.", "OK");
                return;
            }

            // Checking if Phone Number is valid (10 digits and numeric)
            if (!Phone.All(char.IsDigit) || Phone.Length != 10)
            {
                await Shell.Current.DisplayAlert("Validation Error", "Phone number must be 10 digits.", "OK");
                return;
            }

            // Checking if Password meets requirements (e.g., at least 6 characters)
            if (Password.Length < 6)
            {
                await Shell.Current.DisplayAlert("Validation Error", "Password must be at least 6 characters long.", "OK");
                return;
            }

            // Checking if Username already exists
            var existingUser = await _UserRepository.GetUserAsync(Username);
            if (existingUser != null)
            {
                await Shell.Current.DisplayAlert("Error", "Username already exists.", "OK");
                return;
            }

            var newUser = new User
            {
                Id = Id,
                Name = Name,
                Email = Email,
                Phone = Phone,
                Username = Username,
                Password = Password,
                Role = Role
            };

            var success = await _UserRepository.AddUserAsync(newUser);
            if (success)
            {
                await Shell.Current.DisplayAlert("Success", "User registered successfully!", "OK");

                Name = string.Empty;
                Email = string.Empty;
                Phone = string.Empty;
                Username = string.Empty;
                Password = string.Empty;
                Role = string.Empty;

                await Shell.Current.GoToAsync($"///{nameof(LoginPage)}");
            }
            else
            {
                await Shell.Current.DisplayAlert("Error", "Registration failed.", "OK");
            }
        }

    }
}
