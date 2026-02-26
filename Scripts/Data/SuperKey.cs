using System.ComponentModel;
using System.Windows.Forms;

namespace WPFHan
{
    public class SuperKey
    {
        public Keys Key { get; set; }
        public SuperKeyType Type { get; set; }
        public SuperKey() { }
        public SuperKey(SuperKey other)
        {
            Key = other.Key;
            Type = other.Type;
        }
    }
    public enum SuperKeyType
    {
        [Description("행체크")]
        CheckSelectAndNext,
        [Description("매크로온오프")]
        MacroOnOff,
    }
}
