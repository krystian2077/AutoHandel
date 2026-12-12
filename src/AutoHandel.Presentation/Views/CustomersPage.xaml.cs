using AutoHandel.Presentation.ViewModels;

namespace AutoHandel.Presentation.Views;

public partial class CustomersPage : ContentPage
{
    // The view model comes from DI (MauiProgram); code-behind only connects it to the view.
    public CustomersPage(CustomersViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
