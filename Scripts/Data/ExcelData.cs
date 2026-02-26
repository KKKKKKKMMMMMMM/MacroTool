using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace WPFHan
{
    public class ExcelData
    {
        public Dictionary<string, int> header { get; set; } = new Dictionary<string, int>();
        public List<RowData> datas { get; set; } = new List<RowData>();
    }

    public class RowData : INotifyPropertyChanged
    {
        public int num { get; set; }
        public Dictionary<string, string> Cells { get; set; } = new Dictionary<string, string>();

        public string this[string key] =>
            Cells.TryGetValue(key, out var v) ? v : "";

        private bool _isChecked;
        public bool IsChecked
        {
            get => _isChecked;
            set
            {
                if (_isChecked == value) return;
                _isChecked = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
