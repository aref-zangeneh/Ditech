using Domain.Entities.Gdpr;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Gdpr;

/// <summary>
/// Represents a GDPR consent entity builder
/// </summary>
public partial class GdprConsentBuilder : EntityBuilder<GdprConsent>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(GdprConsent.Message)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(GdprConsent.RequiredMessage)).AsString(int.MaxValue).NotNullable()
            .WithColumn(nameof(GdprConsent.IsRequired)).AsBoolean().NotNullable()
            .WithColumn(nameof(GdprConsent.DisplayDuringRegistration)).AsBoolean().NotNullable()
            .WithColumn(nameof(GdprConsent.DisplayOnCustomerInfoPage)).AsBoolean().NotNullable()
            .WithColumn(nameof(GdprConsent.DisplayOrder)).AsInt32().NotNullable();
    }

    #endregion
}
