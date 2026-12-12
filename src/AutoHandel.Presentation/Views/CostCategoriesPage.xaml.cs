using AutoHandel.Presentation.ViewModels;

namespace AutoHandel.Presentation.Views;

public partial class CostCategoriesPage : ContentPage
{
    // The view model comes from DI (MauiProgram); code-behind only connects it to the view.
    public CostCategoriesPage(CostCategoriesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
