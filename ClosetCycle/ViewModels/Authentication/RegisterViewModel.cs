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
            var existingUser = await _UserRepository.GetUserAsync(Username);
            if (existingUser == null)
            {
                var newUser = new User
                {
                    Id= Id,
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
                    await Shell.Current.GoToAsync($"///{nameof(LoginPage)}");
                }
                else
                {
                    await Shell.Current.DisplayAlert("Error", "Registration failed.", "OK");
                }
            }
            else
            {
                await Shell.Current.DisplayAlert("Error", "Username already exists.", "OK");
            }
        }
    }
}
