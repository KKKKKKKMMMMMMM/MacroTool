using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;

namespace WPFHan
{
    public static class OptionDataStorage
    {
        private static string appDataPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "WPFHan");
        private static string FilePath
        {
            get
            {
                return Path.Combine(appDataPath, "optionData.json");
            }
        }
        static OptionDataStorage()   // static 생성자
        {
            if (Directory.Exists(appDataPath) == false)
            {
                Directory.CreateDirectory(appDataPath);
            }
        }


        public static void Save(IEnumerable<OptionData> options)
        {
            var json = JsonSerializer.Serialize(options, new JsonSerializerOptions
            {
                WriteIndented = true
            });
            try
            {
                File.WriteAllText(FilePath, json);
            }
            catch (Exception e)
            {

            }
        }

        public static ObservableCollection<OptionData> Load()
        {
            try
            {
                var json = File.ReadAllText(FilePath);
                var data = JsonSerializer.Deserialize<ObservableCollection<OptionData>>(json);
                if (data == null)
                {
                    throw new Exception("Deserialized data is null");
                }
                return data;
            }
            catch (Exception e)
            {
                return DefaultOptionData();
            }
        }

        private static OptionData DefaultOption(Keys _mappingKey, params (string header, MappingKeyType key)[] _excelKey)
        {
            return new OptionData
            {
                mappingKey = _mappingKey,
                excelKey = new(_excelKey.Select(x => new ExcelMappingKey { HeaderName = x.header, Type = x.key }))
            };
        }
        private static (string, MappingKeyType) K(string header)
            => (header, MappingKeyType.Default);
        private static (string, MappingKeyType) K(string header, MappingKeyType type)
            => (header, type);

        private static ObservableCollection<OptionData> DefaultOptionData()
        {
            return new ObservableCollection<OptionData>
            {
                DefaultOption(Keys.F, K("수령자명")),
                DefaultOption(Keys.D, K("배송지주소", MappingKeyType.AddressMain)),
                DefaultOption(Keys.S, K("배송지주소", MappingKeyType.AddressDetail), K("수령자휴대폰번호")),
                DefaultOption(Keys.A, K("배송메세지")),
                DefaultOption(Keys.T, K("배송지주소", MappingKeyType.AddressDetail), K("배송메세지")),
                DefaultOption(Keys.R, K("수령자휴대폰번호")),
            };
        }

    }
}
