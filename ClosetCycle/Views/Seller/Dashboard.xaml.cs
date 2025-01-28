using ClosetCycle.ViewModels.Seller;

namespace ClosetCycle.Views.Seller;

public partial class Dashboard : ContentPage
{
	public Dashboard(DashboardViewModel dashboardViewModel)
	{
		InitializeComponent();
        BindingContext = dashboardViewModel;
    }
}