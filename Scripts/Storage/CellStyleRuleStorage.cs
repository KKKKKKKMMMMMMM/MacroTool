using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media;
using System.Reflection;
using System.Windows;
using System.IO;
using System.Text.Json;

namespace WPFHan
{
    public static class CellStyleRuleStorage
    {
        private static string appDataPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "WPFHan");
        private static string FilePath
        {
            get
            {
                return Path.Combine(appDataPath, "cellRuleData.json");
            }
        }
        static CellStyleRuleStorage()   // static 생성자
        {
            if (Directory.Exists(appDataPath) == false)
            {
                Directory.CreateDirectory(appDataPath);
            }
        }


        public static void Save(IEnumerable<CellStyleRule> cellStyleRules)
        {
            try
            {
                var json = JsonSerializer.Serialize(cellStyleRules, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                File.WriteAllText(FilePath, json);
            }
            catch (Exception e)
            {
                MessageBox.Show($"Save OptionData Error : {e}");
            }
        }

        public static ObservableCollection<CellStyleRule> Load()
        {
            try
            {
                if (!File.Exists(FilePath))
                {
                    var defaultData = DefaultCellStyleRule();
                    Save(defaultData);
                    return defaultData;
                }
                var json = File.ReadAllText(FilePath);
                return JsonSerializer.Deserialize<ObservableCollection<CellStyleRule>>(json);
            }
            catch (Exception e)
            {
                MessageBox.Show($"Load OptionData Error : {e}");
                return DefaultCellStyleRule();
            }
        }

        private static CellStyleRule DefaultCellStyle(string foregroundHex, LogicalType type, params CellCondition[] conditions)
        {
            return new CellStyleRule
            {
                Conditions = new ObservableCollection<CellCondition>(conditions),
                Logical = type,
                ForegroundHex = foregroundHex,
            };
        }
        private static ObservableCollection<CellStyleRule> DefaultCellStyleRule()
        {
            return new ObservableCollection<CellStyleRule>
            {
                DefaultCellStyle($"#ec1c24" , LogicalType.And, new CellCondition{
                    ColumnName = "주문수",
                    CompareValue ="1",
                    Operator = CellOperator.GreaterThan}),
            };
        }
    }
}
