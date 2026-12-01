namespace SharedKernel.Defaults;
public partial class SiteGeekSettingsDefaults
{
    #region Entity Settings

    public const string ContextName = "sitegeek_entity_settings_object_context";

    public const string EntitySettingsCachePattern = "sitegeek.pres.entitysettings.";

    public const string EntitySettingTableName = "ES_EntitySetting";

    #endregion

    #region Conditions

    public const string ControllersNamespace = "SiteGeek.Conditions.Controllers";

    public const string ViewAdminConditionCreate = "Create";

    public const string ViewAdminConditionEdit = "Edit";

    public const string ViewAdminConditionsList = "List";

    // Todo: Fix this
    public const string ViewAdminConditionCreateOrUpdate = "~/Plugins/SevenSpikes.Core/Areas/Admin/Views/Components/ConditionsAdmin/_CreateOrUpdate.cshtml";

    // Todo: Fix this
    public const string ViewAdminCondition = "~/Plugins/SevenSpikes.Core/Areas/Admin/Views/Components/ConditionsAdmin/Condition.cshtml";

    public const string ViewAdminProductOverrides = "ProductOverrides";

    public const string ViewAdminProductOverridesPopup = "ProductOverridesPopup";

    public const string ViewAdminCustomerOverrides = "CustomerOverrides";

    public const string ViewAdminCustomerOverridesPopup = "CustomerOverridesPopup";

    public const string EntityTypeConditionsPatternCacheKey = "SiteGeek.Conditions.Entity.Type.Conditions";

    public const string ConditionTableName = "C_Condition";

    public const string ConditionGroupTableName = "C_ConditionGroup";

    public const string ConditionStatementTableName = "C_ConditionStatement";

    public const string EntityConditionTableName = "C_EntityCondition";

    public const string ProductOverrideTableName = "C_ProductOverride";

    public const string CustomerOverrideTableName = "C_CustomerOverride";

    #endregion
}
