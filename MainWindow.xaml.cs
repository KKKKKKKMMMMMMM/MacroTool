using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WPFHan
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private MainWindowViewModel viewModel = new MainWindowViewModel();

        public MainWindow()
        {
            InitializeComponent();
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            var version = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;
            this.Title += $"  v{version.Major}.{version.Minor}.{version.Build}";

            DataContext = viewModel;
            viewModel.Columns.CollectionChanged += (s, e) =>
            {
                RefreshColumns();
            };
            viewModel.Init();
        }

        /* Title
        #region Title
        private void TitleBar_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
            {
                Max_Click(null, null);
                return;
            }

            if (e.ChangedButton == MouseButton.Left)
                this.DragMove();
        }
        private void Min_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }
        private void Max_Click(object sender, RoutedEventArgs e)
        {
            if (this.WindowState == WindowState.Maximized)
                this.WindowState = WindowState.Normal;
            else
                this.WindowState = WindowState.Maximized;
        }
        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        #endregion
        */
        private void OnSelectExcelClick(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "엑셀 파일 선택",
                Filter = "Excel Files (*.xlsx;*.xls)|*.xlsx;*.xls",
                Multiselect = false
            };

            if (dialog.ShowDialog() == true)
            {
                viewModel.LoadExcel(dialog.FileName);
            }
        }

        private void OpenOptionSetting(object sender, RoutedEventArgs e)
        {
            if (ToggleMacro.IsChecked == true)
            {
                ToggleMacro.IsChecked = false;
            }

            var win = new OptionSettingWindow(viewModel.settings);
            win.Owner = this;
            if (win.ShowDialog() == true)
            {
                viewModel.ApplyOptionSettings(win.viewModel.Settings);
                viewModel.RefreshDataGrid();
                OptionDataStorage.Save(viewModel.OptionDatas);
                CellStyleRuleStorage.Save(viewModel.CellRules);
                DataStorage.Save(viewModel.SuperKeys, DataType.SuperKey);
                DataStorage.Save(viewModel.PasteKeys, DataType.PasteKey);

                // 여기서 OptionDatas 갱신된 상태
                viewModel.Macro_Refresh();
                viewModel.RefreshField();
            }
        }

        private void RefreshColumns()
        {
            dataGrid.Columns.Clear();
            dataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "No",
                Binding = new Binding(nameof(RowData.num)),
                ElementStyle = new Style(typeof(TextBlock))
                {
                    Setters =
                        {
                            new Setter(TextBlock.TextAlignmentProperty, TextAlignment.Center),
                            new Setter(TextBlock.VerticalAlignmentProperty, VerticalAlignment.Center)
                        }
                }
            });

            foreach (var col in viewModel.Columns)
            {
                var column = new DataGridTextColumn
                {
                    Header = col,
                    Binding = new Binding($"{nameof(RowData.Cells)}[{col}]"),
                };
                TextAlignment textAlign = col.Contains("주문수") ? TextAlignment.Center : TextAlignment.Left;
                column.ElementStyle = new Style(typeof(TextBlock))
                {
                    Setters =
                    {
                        new Setter(TextBlock.TextAlignmentProperty, textAlign),
                        new Setter(TextBlock.VerticalAlignmentProperty, VerticalAlignment.Center),
                        new Setter(TextBlock.TagProperty, col) // TextBlock.Tag 에 컬럼명 저장
                    }
                };
                dataGrid.Columns.Add(column);
            }
        }

    }

    public class FieldInfo
    {
        public string Title { get; set; } = "";
        public string Info { get; set; } = "";
    }

    public class DetailInfo
    {
        public string Name { get; set; }
        public string Value { get; set; }
    }
    public class ItemCheckBox : INotifyPropertyChanged
    {
        public string Text { get; set; }

        private bool _isChecked;
        public bool IsChecked
        {
            get => _isChecked;
            set
            {
                if (_isChecked == value) return;
                _isChecked = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsChecked)));
                IsCheckedChanged?.Invoke(this, value);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        public Action<ItemCheckBox, bool> IsCheckedChanged;
    }
    
    public class ExcelMappingKey : INotifyPropertyChanged
    {
        private string _headerName;
        public string HeaderName   // "주소", "이름", "전화번호"
        {
            get => _headerName;
            set
            {
                _headerName = value;
                OnPropertyChanged();
            }
        }  
        public MappingKeyType Type { get; set; } = MappingKeyType.Default; // Default, Main, Detail

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public enum MappingKeyType
    {
        Default,
        AddressMain,
        AddressDetail,
    }
}
