using AutoHandel.Presentation.Helpers;
using AutoHandel.Presentation.Resources.Strings;
using AutoHandel.Presentation.ViewModels.Base;

namespace AutoHandel.Presentation.ViewModels;

/// <summary>
/// Example of Binding + Command: the picker writes SelectedTheme (two-way binding), the setter tells the
/// command to re-check CanExecute, and the "Zastosuj" button is enabled only when the choice differs.
/// </summary>
public sealed class SettingsViewModel : ViewModelBase
{
    private readonly IThemeService _themeService;
    private ThemeOption _selectedTheme;

    public SettingsViewModel(IThemeService themeService, IErrorHandler errorHandler)
        : base(errorHandler)
    {
        _themeService = themeService;
        ThemeOptions =
        [
            new(AppTheme.Unspecified, AppResources.ThemeSystem),
            new(AppTheme.Light, AppResources.ThemeLight),
            new(AppTheme.Dark, AppResources.ThemeDark),
        ];
        _selectedTheme = ThemeOptions.First(o => o.Value == themeService.CurrentTheme);
        ApplyThemeCommand = new RelayCommand(ApplyTheme, CanApplyTheme);
    }

    public IReadOnlyList<ThemeOption> ThemeOptions { get; }

    public ThemeOption SelectedTheme
    {
        get => _selectedTheme;
        set
        {
            if (SetProperty(ref _selectedTheme, value))
            {
                ApplyThemeCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public RelayCommand ApplyThemeCommand { get; }

    private bool CanApplyTheme() => SelectedTheme.Value != _themeService.CurrentTheme;

    private void ApplyTheme()
    {
        _themeService.SetTheme(SelectedTheme.Value);
        ApplyThemeCommand.RaiseCanExecuteChanged();
    }
}
