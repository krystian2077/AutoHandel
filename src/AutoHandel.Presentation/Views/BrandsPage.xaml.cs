using AutoHandel.Presentation.ViewModels;

namespace AutoHandel.Presentation.Views;

public partial class BrandsPage : ContentPage
{
    // The view model comes from DI (MauiProgram); code-behind only connects it to the view.
    public BrandsPage(BrandsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
