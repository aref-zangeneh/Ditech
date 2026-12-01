using Application.Tax.Results;

namespace Application.Events.Tax;
public class TaxRateCalculatedEvent
{
    #region Ctor

    /// <summary>
    /// Ctor
    /// </summary>
    /// <param name="taxRateResult">Tax rate result</param>
    public TaxRateCalculatedEvent(TaxRateResult taxRateResult)
    {
        TaxRateResult = taxRateResult;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the tax rate result
    /// </summary>
    public TaxRateResult TaxRateResult { get; }

    #endregion
}
