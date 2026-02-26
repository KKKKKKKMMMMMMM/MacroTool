using System;
using System.Windows.Markup;

namespace WPFHan
{
    public class EnumValuesExtension : MarkupExtension
    {
        public Type EnumType { get; set; }  // XAML에서 설정할 속성

        public EnumValuesExtension() { }   // 필수: 매개 없는 public 생성자

        public EnumValuesExtension(Type enumType)
        {
            EnumType = enumType;
        }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            if (EnumType == null)
                throw new InvalidOperationException("EnumType must be set");
            return Enum.GetValues(EnumType);
        }
    }
}
