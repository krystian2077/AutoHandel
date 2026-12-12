using System.Globalization;

namespace AutoHandel.Presentation.Controls;

/// <summary>Turns a column value into text with the function from the column description (e.g. 1 → "UE").</summary>
public sealed class DisplayConverter(Func<object?, string?> display) : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) => display(value);

    // The list is read-only, so text never goes back to the row.
    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
