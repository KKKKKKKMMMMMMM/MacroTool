using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WPFHan
{
    public class ComboBoxManager
    {
        private static Brush? _newBrush = null;

        public static Brush GetBackground(DependencyObject obj)
        {
            return (Brush)obj.GetValue(BackgroundProperty);
        }

        public static void SetBackground(DependencyObject obj, Brush value)
        {
            obj.SetValue(BackgroundProperty, value);
        }

        public static readonly DependencyProperty BackgroundProperty =
            DependencyProperty.RegisterAttached("Background", typeof(Brush), typeof(ComboBoxManager), new UIPropertyMetadata(Brushes.Transparent, BackgroundChanged));

        private static void BackgroundChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var combo = d as ComboBox;
            if (combo == null) return;

            if (e.NewValue != e.OldValue)
            {
                _newBrush = (Brush)e.NewValue;

                combo.Loaded -= Combo_Loaded;
                combo.Loaded += Combo_Loaded;
                combo.Unloaded -= Combo_UnLoaded;
                combo.Unloaded += Combo_UnLoaded;
            }
        }

        private static void Combo_Loaded(object sender, RoutedEventArgs e)
        {
            var combo = (ComboBox)sender;
            combo.SetBackground(_newBrush ?? Brushes.Transparent);
        }
        private static void Combo_UnLoaded(object sender, RoutedEventArgs e)
        {
            var combo = (ComboBox)sender;
            combo.Loaded -= Combo_Loaded;
            combo.Unloaded -= Combo_UnLoaded;
            _newBrush = null;
        }
    }
}
