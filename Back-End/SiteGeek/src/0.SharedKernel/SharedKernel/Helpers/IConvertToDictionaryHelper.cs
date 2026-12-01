namespace SharedKernel.Helpers;

/// <summary>
/// Defines methods for converting semicolon-separated key-value string pairs into dictionaries
/// </summary>
public interface IConvertToDictionaryHelper
{
    /// <summary>
    /// Creates a dictionary from a list of semicolon-separated key-value pairs 
    /// and returns the result sorted by the values
    /// </summary>
    /// <typeparam name="TKey">The type of the dictionary key</typeparam>
    /// <typeparam name="TValue">The type of the dictionary value</typeparam>
    /// <param name="semicolonPairValues">A list of strings in the format "key:value"</param>
    /// <returns>A dictionary sorted by value</returns>
    IDictionary<TKey, TValue> CreateDictionaryFromSemicolonSeparatedPairsSortedByValue<TKey, TValue>(IList<string> semicolonPairValues);

    /// <summary>
    /// Creates a dictionary from a list of semicolon-separated key-value pairs
    /// </summary>
    /// <typeparam name="TKey">The type of the dictionary key</typeparam>
    /// <typeparam name="TValue">The type of the dictionary value</typeparam>
    /// <param name="semicolonPairValues">A list of strings in the format "key:value"</param>
    /// <returns>A dictionary containing the parsed key-value pairs</returns>
    IDictionary<TKey, TValue> CreateDictionaryFromSemicolonSeparatedPairs<TKey, TValue>(IList<string> semicolonPairValues);
}