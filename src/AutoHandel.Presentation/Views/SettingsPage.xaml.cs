using AutoHandel.Presentation.ViewModels;

namespace AutoHandel.Presentation.Views;

public partial class SettingsPage : ContentPage
{
    // The view model comes from DI (MauiProgram); code-behind only connects it to the view.
    public SettingsPage(SettingsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
