using AutoHandel.Presentation.ViewModels;

namespace AutoHandel.Presentation.Views;

public partial class BranchesPage : ContentPage
{
    // The view model comes from DI (MauiProgram); code-behind only connects it to the view.
    public BranchesPage(BranchesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
