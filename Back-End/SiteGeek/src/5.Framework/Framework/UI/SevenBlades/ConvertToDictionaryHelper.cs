using Framework.UI.SevenBlades.Interfaces;
using System.Reflection;

namespace Framework.UI.SevenBlades;

public class ConvertToDictionaryHelper : IConvertToDictionaryHelper
{
    public Dictionary<string, object> ConvertToDictionary(object obj)
    {
        var dict = new Dictionary<string, object>();
        if (obj == null) return dict;
        foreach (PropertyInfo property in obj.GetType().GetProperties())
        {
            dict[property.Name] = property.GetValue(obj, null);
        }
        return dict;
    }
}
