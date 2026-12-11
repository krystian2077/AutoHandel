namespace AutoHandel.Presentation.Navigation;

/// <summary>
/// Navigation for view models. It wraps Shell, so a view model does not know the Shell class
/// and can be tested without the UI. Routes are constants in <see cref="Routes"/>.
/// </summary>
public interface INavigationService
{
    Task GoToAsync(string route, IDictionary<string, object>? parameters = null);

    Task GoBackAsync();
}
