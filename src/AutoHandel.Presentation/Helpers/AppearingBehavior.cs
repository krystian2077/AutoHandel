using System.Windows.Input;

namespace AutoHandel.Presentation.Helpers;

/// <summary>
/// Runs a command each time the page appears (first open and every return to the tab), so a list loads
/// fresh data without code in the code-behind. Hand-written equivalent of EventToCommandBehavior.
/// Usage in XAML: &lt;helpers:AppearingBehavior Command="{Binding LoadCommand}" /&gt;
/// </summary>
public sealed class AppearingBehavior : Behavior<Page>
{
    public static readonly BindableProperty CommandProperty =
        BindableProperty.Create(nameof(Command), typeof(ICommand), typeof(AppearingBehavior));

    private Page? _page;

    public ICommand? Command
    {
        get => (ICommand?)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    protected override void OnAttachedTo(Page bindable)
    {
        base.OnAttachedTo(bindable);
        _page = bindable;

        // A behavior does not inherit the page's BindingContext, so {Binding LoadCommand} would find nothing.
        // It takes the view model from the page now and whenever the page gets a new one.
        BindingContext = bindable.BindingContext;
        bindable.BindingContextChanged += OnPageBindingContextChanged;
        bindable.Appearing += OnPageAppearing;
    }

    protected override void OnDetachingFrom(Page bindable)
    {
        bindable.BindingContextChanged -= OnPageBindingContextChanged;
        bindable.Appearing -= OnPageAppearing;
        _page = null;
        base.OnDetachingFrom(bindable);
    }

    private void OnPageBindingContextChanged(object? sender, EventArgs e) => BindingContext = _page?.BindingContext;

    private void OnPageAppearing(object? sender, EventArgs e)
    {
        if (Command?.CanExecute(null) == true)
        {
            Command.Execute(null);
        }
    }
}
