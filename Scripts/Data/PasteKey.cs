using System.Windows.Forms;

namespace WPFHan
{
    public class PasteKey
    {
        public Keys Key { get; set; }
        public string Message { get; set; }
        public PasteKey() { }
        public PasteKey(PasteKey other)
        {
            Key = other.Key;
            Message = other.Message;
        }
    }
}
