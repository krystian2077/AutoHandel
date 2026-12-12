using AutoHandel.Presentation.ViewModels;

namespace AutoHandel.Presentation.Views;

public partial class PurchaseSourcesPage : ContentPage
{
    // The view model comes from DI (MauiProgram); code-behind only connects it to the view.
    public PurchaseSourcesPage(PurchaseSourcesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
