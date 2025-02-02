using ClosetCycle.ViewModels.Seller;
using ClosetCycle.Views.Shared;

namespace ClosetCycle.Views.Seller;

public partial class SellProduct : ContentPage
{
	public SellProduct(SellProductViewModel sellProductViewModel)
	{
		InitializeComponent();
        BindingContext = sellProductViewModel;
    }

    private async void OnChooseImageClicked(object sender, EventArgs e)
    {
        try
        {
            var result = await MediaPicker.PickPhotoAsync(new MediaPickerOptions
            {
                Title = "Select an image"
            });

            if (result != null)
            {
                SelectedImage.Source = ImageSource.FromFile(result.FullPath);
                if (BindingContext is SellProductViewModel viewModel)
                {
                    viewModel.ImagePath = result.FullPath;
                }
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", "Failed to select an image: " + ex.Message, "OK");
        }
    }
}