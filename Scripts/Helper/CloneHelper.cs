using System.Text.Json;

namespace WPFHan
{
    public static class CloneHelper
    {
        public static T DeepCopy<T>(T obj)
        {
            var json = JsonSerializer.Serialize(obj);
            return JsonSerializer.Deserialize<T>(json);
        }
    }
}
