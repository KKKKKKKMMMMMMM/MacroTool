using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace WPFHan
{
    public class HexToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is not string hex || string.IsNullOrWhiteSpace(hex))
                return Brushes.Transparent;

            try
            {
                return (Brush)new BrushConverter().ConvertFromString(hex);
            }
            catch
            {
                return Brushes.Transparent;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => Binding.DoNothing;
    }
}
