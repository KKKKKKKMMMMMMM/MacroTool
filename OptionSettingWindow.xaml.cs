using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Xceed.Wpf.Toolkit;

namespace WPFHan
{
    /// <summary>
    /// OptionSettingWindow.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class OptionSettingWindow : Window
    {
        public OptionSettingViewModel viewModel { get; }

        public OptionSettingWindow(OptionSettings settings)
        {
            InitializeComponent();
            viewModel = new OptionSettingViewModel(settings);
            DataContext = viewModel;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            bool hasInvalid;

            hasInvalid = viewModel.Settings.OptionDatas.Any(data =>
                data.mappingKey == System.Windows.Forms.Keys.None ||
                data.excelKey.Count < 1 ||
                data.excelKey.Any(x => string.IsNullOrWhiteSpace(x.HeaderName)));

            if (hasInvalid)
            {
                System.Windows.MessageBox.Show("매핑 키와 엑셀 키를 모두 설정해주세요.", "옵션 오류", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            hasInvalid = viewModel.Settings.CellRules.Any(data =>
                data.Conditions.Count < 1 ||
                data.Conditions.Any(x => string.IsNullOrWhiteSpace(x.ColumnName) || string.IsNullOrWhiteSpace(x.CompareValue)));
            
            if (hasInvalid)
            {
                System.Windows.MessageBox.Show("셀 조건을 모두 설정해주세요.", "옵션 오류", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            
            hasInvalid = viewModel.Settings.SuperKeys.Any(data => data.Key == System.Windows.Forms.Keys.None);
            if (hasInvalid)
            {
                System.Windows.MessageBox.Show("슈퍼키를 모두 설정해주세요.", "옵션 오류", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            hasInvalid = viewModel.Settings.PasteKeys.Any(data => data.Key == System.Windows.Forms.Keys.None);
            if (hasInvalid)
            {
                System.Windows.MessageBox.Show("커스텀 키를 모두 설정해주세요.", "옵션 오류", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DialogResult = true;
        }

        #region OptionData
        private void KeyCapture(object sender, KeyEventArgs e)
        {
            e.Handled = true;

            if (sender is TextBox tb && tb.DataContext is OptionData data)
            {
                var key = e.Key == Key.ImeProcessed ? e.ImeProcessedKey : e.Key;
                int vk = KeyInterop.VirtualKeyFromKey(key);
                data.mappingKey = (System.Windows.Forms.Keys)vk;
                tb.Text = data.mappingKey.ToString();
            }
        }
        private void AddExcelKey_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var option = button?.DataContext as OptionData;

            if (option == null)
                return;

            option.excelKey.Add(new ExcelMappingKey
            {
                HeaderName = "",
                Type = MappingKeyType.Default
            });
        }
        private void RemoveExcelKey_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var key = btn?.DataContext as ExcelMappingKey;
            if (key == null)
                return;

            // 부모 OptionData 찾기
            var option = FindParentOptionData(btn);
            if (option == null)
                return;

            option.excelKey.Remove(key);
        }
        private OptionData FindParentOptionData(DependencyObject child)
        {
            while (child != null)
            {
                if (child is DataGridRow row)
                {
                    return row.DataContext as OptionData;
                }
                child = VisualTreeHelper.GetParent(child);
            }
            return null;
        }
        private void AddOptionData_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is OptionSettingViewModel vm)
            {
                var newOption = new OptionData
                {
                    excelKey = new ObservableCollection<ExcelMappingKey>
                    {
                        new ExcelMappingKey
                        {
                            HeaderName = "",
                            Type = MappingKeyType.Default
                        }
                    }
                };

                vm.Settings.OptionDatas.Add(newOption);
            }
        }
        private void DeleteOptionData_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is OptionData option && DataContext is OptionSettingViewModel vm)
            {
                vm.Settings.OptionDatas.Remove(option);
            }
        }
        #endregion

        #region CellStyleRule
        private void AddConditions_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var rule = button?.DataContext as CellStyleRule;

            if (rule == null)
                return;

            rule.Conditions.Add(new CellCondition
            {
                ColumnName = "",
                Operator = CellOperator.GreaterThan,
                CompareValue = "",
            });
        }
        private void RemoveConditions_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var key = btn?.DataContext as CellCondition;
            if (key == null)
                return;

            var rule = FindParentCellStyleRule(btn);
            if (rule == null)
                return;

            rule.Conditions.Remove(key);
        }
        private CellStyleRule FindParentCellStyleRule(DependencyObject child)
        {
            while (child != null)
            {
                if (child is DataGridRow row)
                {
                    return row.DataContext as CellStyleRule;
                }
                child = VisualTreeHelper.GetParent(child);
            }
            return null;
        }
        private void AddCellRules_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is OptionSettingViewModel vm)
            {
                var newRule = new CellStyleRule
                {
                    Conditions = new ObservableCollection<CellCondition>
                    {
                        new CellCondition
                        {
                            ColumnName = "",
                            Operator = CellOperator.GreaterThan,
                            CompareValue = "",
                        }
                    },
                    Logical = LogicalType.And,
                    ForegroundHex = Colors.Red.ToString(),
                };

                vm.Settings.CellRules.Add(newRule);
            }
        }
        private void DeleteCellRules_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is CellStyleRule rule && DataContext is OptionSettingViewModel vm)
            {
                vm.Settings.CellRules.Remove(rule);
            }
        }
        #endregion

        #region SuperKey
        private void KeyCapture_SuperKey(object sender, KeyEventArgs e)
        {
            e.Handled = true;

            if (sender is TextBox tb && tb.DataContext is SuperKey data)
            {
                var key = e.Key == Key.ImeProcessed ? e.ImeProcessedKey : e.Key;
                int vk = KeyInterop.VirtualKeyFromKey(key);
                data.Key = (System.Windows.Forms.Keys)vk;
                tb.Text = data.Key.ToString();
            }
        }
        #endregion

        #region PasteKey
        private void KeyCapture_PasteKey(object sender, KeyEventArgs e)
        {
            e.Handled = true;

            if (sender is TextBox tb && tb.DataContext is PasteKey data)
            {
                var key = e.Key == Key.ImeProcessed ? e.ImeProcessedKey : e.Key;
                int vk = KeyInterop.VirtualKeyFromKey(key);
                data.Key = (System.Windows.Forms.Keys)vk;
                tb.Text = data.Key.ToString();
            }
        }
        private void AddPasteKey_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is OptionSettingViewModel vm)
            {
                vm.Settings.PasteKeys.Add(new PasteKey());
            }
        }
        private void DeletePasteKey_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is PasteKey key && DataContext is OptionSettingViewModel vm)
            {
                vm.Settings.PasteKeys.Remove(key);
            }
        }
        #endregion

        private void OpenColorPicker(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border &&
                border.DataContext is CellStyleRule row)
            {
                var win = new Window
                {
                    Width = 300,
                    Height = 420,
                    Title = "색상 선택",
                    WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner,
                    Owner = Window.GetWindow(this)
                };

                var canvas = new ColorCanvas
                {
                    SelectedColor = row.ForegroundBrush.Color,
                    Margin = new Thickness(10)
                };

                var okBtn = new Button
                {
                    Content = "확인",
                    Height = 30,
                    Margin = new Thickness(10),
                };
                okBtn.Click += (_, __) => win.DialogResult = true;

                var panel = new DockPanel();
                DockPanel.SetDock(okBtn, Dock.Bottom);

                panel.Children.Add(okBtn);
                panel.Children.Add(canvas);

                win.Content = panel;

                if (win.ShowDialog() == true && canvas.SelectedColor is { } selectedColor)
                {
                    row.ForegroundHex = selectedColor.ToString();
                }
            }
        }
    }

    public class OptionSettingViewModel : ViewModelBase
    {
        public OptionSettings Settings { get; }

        public OptionSettingViewModel(OptionSettings _settings)
        {
            Settings = new OptionSettings
            {
                OptionDatas = new ObservableCollection<OptionData>(
                   _settings.OptionDatas.Select(x => new OptionData(x))),

                CellRules = new ObservableCollection<CellStyleRule>(
                   _settings.CellRules.Select(x => new CellStyleRule(x))),

                SuperKeys = new ObservableCollection<SuperKey>(
                   _settings.SuperKeys.Select(x => new SuperKey(x))),

                PasteKeys = new ObservableCollection<PasteKey>(
                   _settings.PasteKeys.Select(x => new PasteKey(x)))
            };
        }
    }
}
