using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Forms;

namespace WPFHan
{
    public class OptionData
    {
        public Keys mappingKey { get; set; }
        public ObservableCollection<ExcelMappingKey> excelKey { get; set; }
            = new ObservableCollection<ExcelMappingKey>();

        public OptionData() { }

        public OptionData(OptionData other)
        {
            mappingKey = other.mappingKey;
            excelKey = new ObservableCollection<ExcelMappingKey>(
                other.excelKey.Select(x => new ExcelMappingKey
                {
                    HeaderName = x.HeaderName,
                    Type = x.Type
                }));
        }
    }
}
