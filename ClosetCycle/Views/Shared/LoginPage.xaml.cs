using ClosetCycle.ViewModels.Authentication;

namespace ClosetCycle.Views.Shared;

public partial class LoginPage : ContentPage
{
	public LoginPage(LoginViewModel loginViewModel)
	{
		InitializeComponent();
        BindingContext = loginViewModel;
    }
}