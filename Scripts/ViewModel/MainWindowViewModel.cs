using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;

namespace WPFHan
{
    public class MainWindowViewModel : ViewModelBase
    {
        private ExcelData excel;
        public IEnumerable<string> GetColumns()
            => excel.header.Keys.Where(x => IgnoredColumn.Contains(x) == false);

        private string _linkText = "파일 열기";
        public string LinkText
        {
            get => _linkText;
            set => Set(ref _linkText, value);
        }

        private bool _enabled;
        public bool IsEnabledMacro
        {
            get => _enabled;
            set
            {
                Set(ref _enabled, value);
                if (_enabled)
                {
                    Macro_Refresh();
                    KeyHookManager.Instance.Enable();
                }
                else
                {
                    KeyHookManager.Instance.Disable();
                }
            }
        }
        public OptionSettings settings = new OptionSettings();
        public ObservableCollection<OptionData> OptionDatas => settings.OptionDatas;
        public ObservableCollection<CellStyleRule> CellRules => settings.CellRules;
        public ObservableCollection<SuperKey> SuperKeys => settings.SuperKeys;
        public ObservableCollection<PasteKey> PasteKeys => settings.PasteKeys;

        private HashSet<string> IgnoredColumn = new HashSet<string>();

        public ObservableCollection<FieldInfo> FieldItems { get; } = new ObservableCollection<FieldInfo>();
        public ObservableCollection<ItemCheckBox> CheckBoxItems { get; } = new ObservableCollection<ItemCheckBox>();
        public ObservableCollection<DetailInfo> DetailItems { get; } = new ObservableCollection<DetailInfo>();

        private RowData _selectedRow;
        public RowData SelectedRow
        {
            get => _selectedRow;
            set
            {
                Set(ref _selectedRow, value);
                // 여기서 원하는 로직 수행
                RefreshField();
                RefreshDetail();
            }
        }
        public ObservableCollection<string> Columns { get; } = new();
        public ObservableCollection<RowData> Rows { get; } = new();

        public void Init()
        {
            settings.SuperKeys = new(DataStorage.LoadSuperKey());
            settings.PasteKeys = new(DataStorage.LoadPasteKey());
            settings.OptionDatas = OptionDataStorage.Load();
            settings.CellRules = CellStyleRuleStorage.Load();

            RefreshField();
            Macro_Refresh();
        }

        public void LoadExcel(string path)
        {
            try
            {
                excel = ExcelManager.Instance.LoadExcelData(path);
            }
            catch(Exception e)
            {
                MessageBox.Show($"Excel Load Error : {e}");
            }

            if (excel != null)
            {
                string name = path.Split("\\").Last();
                LinkText = string.IsNullOrEmpty(name) ? "파일 열기" : name;
                RefreshColumn();
                RefreshCheckBox();
                RefreshDataGrid();
            }
        }

        public void ApplyOptionSettings(OptionSettings target)
        {
            settings = CloneHelper.DeepCopy(target);
        }

        public void Macro_Refresh()
        {
            List<MacroInfo> infos = new();

            for (int i = 0; i < OptionDatas.Count; ++i)
            {
                int index = i;
                infos.Add(new MacroInfo(OptionDatas[i].mappingKey, MacroType.PasteText, () =>
                {
                    return GetFieldInfo(index);
                }));
            }

            foreach (var key in SuperKeys)
            {
                switch (key.Type)
                {
                    case SuperKeyType.CheckSelectAndNext:
                        infos.Add(new MacroInfo(key.Key, CheckSelectedAndNext));
                        break;
                    case SuperKeyType.MacroOnOff:
                        infos.Add(new MacroInfo { key = key.Key, onPressKey = () => { IsEnabledMacro = !IsEnabledMacro; }, IgnoreEnabled = true });
                        break;
                }
            }

            foreach (var key in PasteKeys)
            {
                infos.Add(new MacroInfo(key.Key, MacroType.PasteText, () =>
                {
                    return key.Message;
                }));
            }
            KeyHookManager.Instance.RefreshKeySet(infos);
        }

        private void CheckSelectedAndNext()
        {
            if (SelectedRow is { } row)
            {// 체크상태를 바꿈
                row.IsChecked = !row.IsChecked;

                var rows = Rows;
                if (row.IsChecked && rows.IndexOf(row) is int index && index + 1 < rows.Count)
                {// 줄넘김
                    SelectedRow = rows[index + 1];
                }
            }
        }

        public string GetFieldInfo(int index)
        {
            if (index < 0 || index >= FieldItems.Count)
            {
                return "";
            }
            return FieldItems[index].Info;
        }

        public void RefreshField()
        {
            FieldItems.Clear();

            foreach (OptionData option in OptionDatas)
            {
                string key = option.mappingKey.ToString();
                string value = string.Join("+", option.excelKey.Select(x => (x.Type != MappingKeyType.Default) ?
                (x.Type == MappingKeyType.AddressMain ? "메인주소" : "상세주소") : x.HeaderName));

                List<string> info = new List<string>();

                if (SelectedRow != null)
                {
                    foreach (ExcelMappingKey excelKey in option.excelKey)
                    {
                        string header = excelKey.HeaderName;
                        if (!SelectedRow.Cells.TryGetValue(header, out var data))
                        {
                            continue;
                        }

                        switch (excelKey.Type)
                        {
                            case MappingKeyType.AddressMain:
                                info.Add(SplitAddress(data ?? "").mainAddress);
                                break;
                            case MappingKeyType.AddressDetail:
                                info.Add(SplitAddress(data ?? "").detailAddress);
                                break;

                            default:
                                info.Add(data);
                                break;
                        }
                    }
                }

                FieldItems.Add(new FieldInfo
                {
                    Title = string.Join(" : ", new string[] { key, value }),
                    Info = string.Join(", ", info.Where(x => string.IsNullOrEmpty(x) == false)),
                });
            }
        }
        private void RefreshCheckBox()
        {
            CheckBoxItems.Clear();
            foreach (string key in excel.header.Keys)
            {
                var item = new ItemCheckBox
                {
                    Text = key,
                    IsChecked = !IgnoredColumn.Contains(key)
                };
                item.IsCheckedChanged = OnCheckBoxChanged;
                CheckBoxItems.Add(item);
            }
        }
        private void RefreshDetail()
        {
            DetailItems.Clear();
            if (SelectedRow == null)
            {
                return;
            }
            foreach (string key in SelectedRow.Cells.Keys)
            {
                DetailItems.Add(new DetailInfo
                {
                    Name = key,
                    Value = SelectedRow[key]
                });
            }
        }
        private void OnCheckBoxChanged(ItemCheckBox item, bool isChecked)
        {
            if (isChecked)
            {
                IgnoredColumn.Remove(item.Text);
            }
            else
            {
                IgnoredColumn.Add(item.Text);
            }
            RefreshColumn();
        }
        public void RefreshColumn()
        {
            Columns.Clear();
            foreach (var data in excel.header.Keys)
            {
                if (IgnoredColumn.Contains(data))
                {
                    continue;
                }
                Columns.Add(data);
            }
        }
        public void RefreshDataGrid()
        {
            if (excel is { } e && e.datas is { } datas)
            {
                Rows.Clear();
                foreach (var data in datas)
                {
                    Rows.Add(data);
                }
            }
        }

        public (string mainAddress, string detailAddress) SplitAddress(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
            {
                return ("", "");
            }

            Match match = Regex.Match(address, @"\s(\d+\s*(동|호|층|실).*)$");

            if (match.Success)
            {
                string detail = match.Groups[1].Value.Trim();
                string main = address.Substring(0, match.Index).Trim().TrimEnd(',', ' ');
                return (main, detail);
            }

            return (address.Trim(), "");
        }
    }

}
