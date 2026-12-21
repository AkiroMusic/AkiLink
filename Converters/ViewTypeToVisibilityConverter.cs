using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace AkiLink.Converters;

/// <summary>
/// Converts a string view name to a boolean for visibility.
/// </summary>
public class ViewTypeToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var currentView = value?.ToString() ?? string.Empty;
        var targetView = parameter as string;
        return string.Equals(currentView, targetView, StringComparison.OrdinalIgnoreCase)
            ? Visibility.Visible
            : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
