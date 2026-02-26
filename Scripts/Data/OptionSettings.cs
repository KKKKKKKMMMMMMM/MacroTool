using System.Collections.ObjectModel;

namespace WPFHan
{
    public class OptionSettings
    {
        public ObservableCollection<OptionData> OptionDatas { get; set; } = new ObservableCollection<OptionData>();
        public ObservableCollection<CellStyleRule> CellRules { get; set; } = new ObservableCollection<CellStyleRule>();
        public ObservableCollection<SuperKey> SuperKeys { get; set; } = new ObservableCollection<SuperKey>();
        public ObservableCollection<PasteKey> PasteKeys { get; set; } = new ObservableCollection<PasteKey>();
    }

    public enum DataType
    {
        SuperKey,
        PasteKey,
    }
}
