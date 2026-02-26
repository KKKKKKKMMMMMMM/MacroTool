using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media;

namespace WPFHan
{
    public class CellRuleConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            var row = values[0] as RowData;
            var columnName = values[1]?.ToString();
            var rules = values[2] as ObservableCollection<CellStyleRule>;

            if (row == null || columnName == null || rules == null)
                return Brushes.Black;

            var cellValue = row.Cells[columnName];

            foreach (var rule in rules)
            {
                // ⭐ 이 컬럼에 해당하는 조건만 추림
                var relatedConds = rule.Conditions
                                       .Where(c => c.ColumnName == columnName)
                                       .ToList();

                // ⭐ 하나도 없으면 이 Rule은 이 셀과 무관 → 무시
                if (relatedConds.Count == 0)
                    continue;

                bool result = rule.Logical == LogicalType.And;

                foreach (var cond in relatedConds)
                {
                    bool match = MatchCellValue(cellValue, cond);

                    if (rule.Logical == LogicalType.And)
                        result &= match;
                    else
                        result |= match;
                }

                if (result)
                    return rule.ForegroundBrush;
            }

            return Brushes.Black;
        }
        private bool MatchCellValue(string cellValue, CellCondition cond)
        {
            switch (cond.Operator)
            {
                case CellOperator.GreaterThan:
                case CellOperator.LessThan:
                    return int.TryParse(cellValue, out var v) &&
                           int.TryParse(cond.CompareValue, out var c) &&
                           (cond.Operator == CellOperator.GreaterThan ? v > c : v < c);

                case CellOperator.Equal:
                    return cellValue == cond.CompareValue;

                case CellOperator.NotEqual:
                    return cellValue != cond.CompareValue;

                case CellOperator.StartsWith:
                    return cellValue.StartsWith(cond.CompareValue);

                case CellOperator.Contains:
                    return cellValue.Contains(cond.CompareValue);

                case CellOperator.EndsWith:
                    return cellValue.EndsWith(cond.CompareValue);

                    // 필요한 것 추가
            }

            return false;
        }
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
