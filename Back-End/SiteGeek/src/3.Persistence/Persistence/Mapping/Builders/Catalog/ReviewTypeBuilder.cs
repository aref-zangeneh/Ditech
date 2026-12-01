using Domain.Entities.Catalog;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Catalog;

/// <summary>
/// Represents a review type entity builder
/// </summary>
public partial class ReviewTypeBuilder : EntityBuilder<ReviewType>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(ReviewType.Name)).AsString(400).NotNullable()
            .WithColumn(nameof(ReviewType.Description)).AsString(400).NotNullable()
            .WithColumn(nameof(ReviewType.DisplayOrder)).AsInt32().NotNullable()
            .WithColumn(nameof(ReviewType.VisibleToAllCustomers)).AsBoolean().NotNullable()
            .WithColumn(nameof(ReviewType.IsRequired)).AsBoolean().NotNullable();
    }

    #endregion
}