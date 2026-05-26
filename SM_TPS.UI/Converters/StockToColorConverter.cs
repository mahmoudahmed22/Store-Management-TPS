using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace SM_TPS.UI.Converters
{
    /// <summary>
    /// Converts a stock quantity integer to a SolidColorBrush for visual alerting:
    ///   0        → Red   (Out of Stock)
    ///   1–5      → Amber (Low Stock)
    ///   6+       → Green (Healthy Stock)
    /// Used in the Inventory DataGrid to give at-a-glance stock status.
    /// </summary>
    public class StockToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int stock)
            {
                return stock switch
                {
                    0        => new SolidColorBrush(Color.FromRgb(0xEF, 0x44, 0x44)), // Red-500
                    <= 5     => new SolidColorBrush(Color.FromRgb(0xF5, 0x9E, 0x0B)), // Amber-500
                    _        => new SolidColorBrush(Color.FromRgb(0x22, 0xC5, 0x5E)), // Green-500
                };
            }
            return Brushes.Gray;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
