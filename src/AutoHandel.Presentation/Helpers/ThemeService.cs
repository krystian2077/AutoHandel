namespace AutoHandel.Presentation.Helpers;

/// <summary>
/// Changes Application.UserAppTheme; every AppThemeBinding in Styles.xaml then switches colours by itself.
/// The choice is stored in Preferences (per Windows user), not in the database.
/// </summary>
public sealed class ThemeService(IPreferences preferences) : IThemeService
{
    private const string PreferenceKey = "AppTheme";

    public AppTheme CurrentTheme => (AppTheme)preferences.Get(PreferenceKey, (int)AppTheme.Unspecified);

    public void ApplySavedTheme() => Apply(CurrentTheme);

    public void SetTheme(AppTheme theme)
    {
        preferences.Set(PreferenceKey, (int)theme);
        Apply(theme);
    }

    private static void Apply(AppTheme theme)
    {
        // Full name: "Application" alone would mean the AutoHandel.Application namespace.
        if (Microsoft.Maui.Controls.Application.Current is { } app)
        {
            app.UserAppTheme = theme;
        }
    }
}
