using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media;

namespace WPFHan
{
    public class RowBackgroundConverter : IMultiValueConverter
    {
        private static readonly SolidColorBrush BlueBrush = new SolidColorBrush(Color.FromRgb(157, 185, 213));

        static RowBackgroundConverter()
        {
            BlueBrush.Freeze();
        }

        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            bool isChecked = values[0] is bool b && b;
            bool isSelected = values[1] is bool s && s;
            if (isChecked)
            {
                return Brushes.Gray;
            }
            if (isSelected)
            {
                return BlueBrush;
            }
            return Brushes.White;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
