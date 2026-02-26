using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WPFHan
{
    public static class DataStorage
    {
        private static string appDataPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "WPFHan");
        private static string SuperKeyPath
        {
            get
            {
                return Path.Combine(appDataPath, "superKeyData.json");
            }
        }
        private static string PasteKeyPath
        {
            get
            {
                return Path.Combine(appDataPath, "pasteKeyData.json");
            }
        }
        static DataStorage()   // static 생성자
        {
            if (Directory.Exists(appDataPath) == false)
            {
                Directory.CreateDirectory(appDataPath);
            }
        }

        public static void Save<T>(T data, string path)
        {
            var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(path, json);
        }
        public static void Save<T>(T data, DataType type)
        {
            string path = "";
            switch(type)
            {
                case DataType.SuperKey:
                    path = SuperKeyPath;
                    break;
                case DataType.PasteKey:
                    path = PasteKeyPath;
                    break;

                default:
                    return;
            }
            var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(path, json);
        }

        public static T Load<T>(string path)
        {
            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<T>(json);
        }

        public static IEnumerable<SuperKey> LoadSuperKey()
        {
            try
            {
                var super = Load<IEnumerable<SuperKey>>(SuperKeyPath);
                return super;
            }
            catch
            {
                return DefaultSuperKey();
            }
        }

        private static IEnumerable<SuperKey> DefaultSuperKey()
        {
            var superKeys = new SuperKey[]
            {
                new SuperKey{ Key= Keys.Tab, Type = SuperKeyType.CheckSelectAndNext},
                new SuperKey{ Key= Keys.Enter, Type = SuperKeyType.MacroOnOff},
            };
            return superKeys;
        }

        public static IEnumerable<PasteKey> LoadPasteKey()
        {
            try
            {
                var paste = Load<IEnumerable<PasteKey>>(PasteKeyPath);
                return paste;
            }
            catch
            {
                return DefaultPasteKey();
            }
        }
        private static IEnumerable<PasteKey> DefaultPasteKey()
        {
            var pasteKeys = new PasteKey[]
            {
                new PasteKey{ Key= Keys.Z, Message = "Z키 입니다."},
            };
            return pasteKeys;
        }
    }
}
