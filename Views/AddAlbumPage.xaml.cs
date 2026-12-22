using Spinlog.ViewModels;

namespace Spinlog.Views;

public partial class AddAlbumPage : ContentPage
{
    public AddAlbumPage(AddAlbumViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
