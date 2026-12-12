using AutoHandel.Presentation.ViewModels;

namespace AutoHandel.Presentation.Views;

public partial class ServiceProvidersPage : ContentPage
{
    // The view model comes from DI (MauiProgram); code-behind only connects it to the view.
    public ServiceProvidersPage(ServiceProvidersViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
