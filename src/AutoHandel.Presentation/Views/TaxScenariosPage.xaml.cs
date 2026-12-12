using AutoHandel.Presentation.ViewModels;

namespace AutoHandel.Presentation.Views;

public partial class TaxScenariosPage : ContentPage
{
    // The view model comes from DI (MauiProgram); code-behind only connects it to the view.
    public TaxScenariosPage(TaxScenariosViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
