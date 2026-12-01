namespace Domain.Defaults;
/// <summary>
/// Represents default values related to payment services
/// </summary>
public static partial class SiteGeekPaymentDefaults
{
    /// <summary>
    /// Gets a setting name to store countries in which a payment method is now allowed
    /// </summary>
    /// <remarks>
    /// {0} : payment method name
    /// </remarks>
    public static string RestrictedCountriesSettingName => "PaymentMethodRestrictions.{0}";
}