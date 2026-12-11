namespace AutoHandel.Presentation.ViewModels;

/// <summary>One item of the theme picker: the value and its Polish name from AppResources.</summary>
public sealed record ThemeOption(AppTheme Value, string Name);
