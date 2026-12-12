using AutoHandel.Presentation.ViewModels;

namespace AutoHandel.Presentation.Views;

public partial class CompanySettingsPage : ContentPage
{
    // The view model comes from DI (MauiProgram); code-behind only connects it to the view.
    public CompanySettingsPage(CompanySettingsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
