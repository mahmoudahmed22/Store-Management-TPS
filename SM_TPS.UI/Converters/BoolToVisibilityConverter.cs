using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SM_TPS.UI.Converters
{
    /// <summary>
    /// Converts a boolean value to a WPF Visibility enum.
    /// True  → Visible
    /// False → Collapsed
    /// Pass parameter "Inverse" to reverse the logic.
    /// </summary>
    public class BoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool flag = value is bool b && b;
            bool inverse = parameter?.ToString()?.Equals("Inverse", StringComparison.OrdinalIgnoreCase) == true;
            return (flag ^ inverse) ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => value is Visibility v && v == Visibility.Visible;
    }
}
