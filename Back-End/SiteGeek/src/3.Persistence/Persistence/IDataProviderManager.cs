using Domain.Interfaces.Persistence;

namespace Persistence;

/// <summary>
/// Represents a data provider manager
/// </summary>
public partial interface IDataProviderManager
{
    #region Properties

    /// <summary>
    /// Gets data provider
    /// </summary>
    ISiteGeekDataProvider DataProvider { get; }

    #endregion
}