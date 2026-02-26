using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows.Media;

namespace WPFHan
{
    public class CellStyleRule : INotifyPropertyChanged
    {
        public ObservableCollection<CellCondition> Conditions { get; set; }
            = new ObservableCollection<CellCondition>();

        public LogicalType Logical { get; set; }  // And / Or


        private readonly SolidColorBrush _foregroundBrush = new SolidColorBrush(Colors.Red);
        [JsonIgnore]
        public SolidColorBrush ForegroundBrush => _foregroundBrush;
        private string _foregroundHex { get; set; } = "#FF0000"; // 초기값

        public string ForegroundHex
        {
            get => _foregroundHex;
            set
            {
                if (_foregroundHex == value) return;
                _foregroundHex = value;
                _foregroundBrush.Color = ColorConverter.ConvertFromString(_foregroundHex) is Color c ? c : Colors.Black;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ForegroundBrush));
            }
        }

        public CellStyleRule() { }
        public CellStyleRule(CellStyleRule other)
        {
            Conditions = new ObservableCollection<CellCondition>(
                other.Conditions.Select(x => new CellCondition
                {
                    ColumnName = x.ColumnName,
                    Operator = x.Operator,
                    CompareValue = x.CompareValue,
                }));
            Logical = other.Logical;
            ForegroundHex = other.ForegroundHex;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
    public class CellCondition
    {
        public string ColumnName { get; set; }
        public CellOperator Operator { get; set; }
        public string CompareValue { get; set; }
    }
    public enum CellOperator
    {
        [Description("크다")]
        GreaterThan,
        [Description("작다")]
        LessThan,
        [Description("같다")]
        Equal,
        [Description("다르다")]
        NotEqual,
        [Description("시작하는")]
        StartsWith,
        [Description("포함")]
        Contains,
        [Description("끝나는")]
        EndsWith,
    }
    public enum LogicalType
    {
        [Description("그리고")]
        And,
        [Description("또는")]
        Or,
    }
}
