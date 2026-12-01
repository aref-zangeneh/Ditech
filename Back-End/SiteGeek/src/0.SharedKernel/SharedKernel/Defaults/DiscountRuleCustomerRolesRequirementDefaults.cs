namespace SharedKernel.Defaults;

/// <summary>
/// Represents constants for the discount requirement rule
/// </summary>
public static class DiscountRuleCustomerRolesRequirementDefaults
{
    /// <summary>
    /// The system name of the discount requirement rule
    /// </summary>
    public const string SystemName = "DiscountRequirement.MustBeAssignedToCustomerRole";

    /// <summary>
    /// The key of the settings to save restricted customer roles
    /// </summary>
    public const string SettingsKey = "DiscountRequirement.MustBeAssignedToCustomerRole-{0}";

    /// <summary>
    /// The HTML field prefix for discount requirements
    /// </summary>
    public const string HtmlFieldPrefix = "DiscountRulesCustomerRoles{0}";
}