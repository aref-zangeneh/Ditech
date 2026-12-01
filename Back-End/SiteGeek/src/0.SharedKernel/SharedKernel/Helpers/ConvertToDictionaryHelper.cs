namespace SharedKernel.Helpers;

/// <summary>
/// Provides helper methods to convert semicolon-separated key-value string pairs into dictionaries
/// </summary>
public class ConvertToDictionaryHelper : IConvertToDictionaryHelper
{
    /// <summary>
    /// Creates a dictionary from a list of semicolon-separated key-value pairs 
    /// and returns the result sorted by the values
    /// </summary>
    /// <typeparam name="TKey">The type of the dictionary key</typeparam>
    /// <typeparam name="TValue">The type of the dictionary value</typeparam>
    /// <param name="semicolonPairValues">A list of strings in the format "key:value"</param>
    /// <returns>A dictionary sorted by value</returns>
    public IDictionary<TKey, TValue> CreateDictionaryFromSemicolonSeparatedPairsSortedByValue<TKey, TValue>(
        IList<string> semicolonPairValues)
    {
        return (from x in CreateDictionaryFromSemicolonSeparatedPairs<TKey, TValue>(semicolonPairValues)
                orderby x.Value
                select x).ToDictionary(x => x.Key, x => x.Value);
    }

    /// <summary>
    /// Creates a dictionary from a list of semicolon-separated key-value pairs
    /// </summary>
    /// <typeparam name="TKey">The type of the dictionary key</typeparam>
    /// <typeparam name="TValue">The type of the dictionary value</typeparam>
    /// <param name="semicolonPairValues">A list of strings in the format "key:value"</param>
    /// <returns>A dictionary containing the parsed key-value pairs</returns>
    public IDictionary<TKey, TValue> CreateDictionaryFromSemicolonSeparatedPairs<TKey, TValue>(
        IList<string> semicolonPairValues)
    {
        IDictionary<TKey, TValue> dictionary = new Dictionary<TKey, TValue>();
        foreach (var semicolonPairValue in semicolonPairValues)
        {
            var array = semicolonPairValue.Split(new[] { ':' }, StringSplitOptions.RemoveEmptyEntries);
            if (array.Length != 2) continue;
            var value = array[0].Trim();
            var value2 = array[1].Trim();
            var key = CommonHelper.To<TKey>(value);
            var value3 = CommonHelper.To<TValue>(value2);
            dictionary.Add(key, value3);
        }

        return dictionary;
    }
}
