namespace AutoHandel.Presentation.Navigation;

public sealed class ShellNavigationService : INavigationService
{
    // "//" makes the route absolute, so the side menu selection follows the navigation.
    public Task GoToAsync(string route, IDictionary<string, object>? parameters = null) =>
        parameters is null
            ? Shell.Current.GoToAsync($"//{route}")
            : Shell.Current.GoToAsync($"//{route}", parameters);

    public Task GoBackAsync() => Shell.Current.GoToAsync("..");
}
