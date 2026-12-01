using Domain.Entities.Seo;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Seo;

/// <summary>
/// Represents a URL redirect entity builder
/// </summary>
public partial class UrlRedirectBuilder : EntityBuilder<UrlRedirect>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(UrlRedirect.OldUrl)).AsString(1000).NotNullable()
            .WithColumn(nameof(UrlRedirect.NewUrl)).AsString(1000).NotNullable();
    }

    #endregion
}