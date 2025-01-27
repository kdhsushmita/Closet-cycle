using ClosetCycle.ViewModels.Authentication;

namespace ClosetCycle.Views.Shared;

public partial class RegisterPage : ContentPage
{
	public RegisterPage(RegisterViewModel registerViewModel)
	{
		InitializeComponent();
        BindingContext = registerViewModel;
    }
}