namespace AutoHandel.Presentation.Helpers;

/// <summary>Light, dark or system theme, remembered between application runs.</summary>
public interface IThemeService
{
    /// <summary>AppTheme.Unspecified means "follow Windows".</summary>
    AppTheme CurrentTheme { get; }

    void ApplySavedTheme();

    void SetTheme(AppTheme theme);
}
