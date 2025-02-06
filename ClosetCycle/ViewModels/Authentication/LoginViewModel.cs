using ClosetCycle.Models.Authentication;
using ClosetCycle.Repository.Interfaces.Authentication;
using ClosetCycle.Views.Shared;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ClosetCycle.ViewModels.Authentication
{
    public partial class LoginViewModel : ObservableObject
    {
        private readonly IUserRepository _UserRepository;

        [ObservableProperty]
        private string _Username;

        [ObservableProperty]
        private string _Password;

        [ObservableProperty]
        private string _LoggedInUserName;

        [ObservableProperty]
        private string _LoggedInUserRole;

        public Command LoginCommand { get; }
        public ICommand NavigateToRegisterCommand { get; }

        public LoginViewModel(IUserRepository userRepository)
        {
            _UserRepository = userRepository;
            LoginCommand = new Command(async () => await LoginAsync());
            NavigateToRegisterCommand = new Command(async () => await NavigateToRegisterAsync());
        }

        private async Task LoginAsync()
        {
            var user = await _UserRepository.GetUserAsync(Username);

            if (user != null && user.Password == Password)
            {
                //checking if there is any loggedin user
                var loggedInUser = await _UserRepository.GetLoggedInUserAsync();

                if (loggedInUser != null)  //if yes log him out
                {
                    loggedInUser.IsLoggedIn = false;
                    await _UserRepository.UpdateUserAsync(loggedInUser);  //update user's loggedin status
                }

                user.IsLoggedIn = true;
                await _UserRepository.UpdateUserAsync(user);

                LoggedInUserName = user.Name;
                LoggedInUserRole = user.Role;

                if (user.Role == "Buyer")
                {
                    await Shell.Current.GoToAsync("//HomePage");
                    Username = string.Empty;
                    Password = string.Empty;
                }
                else if (user.Role == "Seller")
                {
                    await Shell.Current.GoToAsync("//SellerStatisticsPage");
                    Username = string.Empty;
                    Password = string.Empty;
                }
            }
            else
            {
                await Shell.Current.DisplayAlert("Error", "Invalid credentials.", "OK");
            }
        }

        private async Task NavigateToRegisterAsync()
        {
            await Shell.Current.GoToAsync($"///{nameof(RegisterPage)}");
        }

        [RelayCommand]
        public async Task Logout()
        {
            bool confirmLogout = await App.Current.MainPage.DisplayAlert("Logout", "Are you sure you want to logout?", "Yes", "No");

            if (confirmLogout)
            {
                var loggedInUser = await _UserRepository.GetLoggedInUserAsync();
                if (loggedInUser != null)
                {
                    loggedInUser.IsLoggedIn = false;
                    await _UserRepository.UpdateUserAsync(loggedInUser);
                }

                await Shell.Current.GoToAsync($"//{nameof(LoginPage)}");
            }
        }
    }
}












