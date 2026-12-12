using AutoHandel.Presentation.ViewModels;

namespace AutoHandel.Presentation.Views;

public partial class CountriesPage : ContentPage
{
    // The view model comes from DI (MauiProgram); code-behind only connects it to the view.
    public CountriesPage(CountriesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
