namespace SharedKernel.Settings.Catalog;

/// <summary>
/// Catalog settings
/// </summary>
public class ManualDiscountRequirementSettings
{
    /// <summary>
    /// The system name of the discount requirement rule
    /// </summary>
    public const string CustomerClubLevelSystemName = "DiscountRequirement.CustomerClubLevel";

    /// <summary>
    /// The key of the settings to save restricted customer roles
    /// </summary>
    public const string CustomerClubLevelSettingKey = "DiscountRequirement.CustomerClubLevel-{0}";

    /// <summary>
    /// The HTML field prefix for discount requirements
    /// </summary>
    public const string CustomerClubLevelHtmlFieldPrefix = "DiscountRulesCustomerClubLevel{0}";
}