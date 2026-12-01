using Domain.Entities.Orders;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Orders;

/// <summary>
/// Represents a return request reason entity builder
/// </summary>
public partial class ReturnRequestReasonBuilder : EntityBuilder<ReturnRequestReason>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(ReturnRequestReason.Name)).AsString(400).NotNullable()
            .WithColumn(nameof(ReturnRequestReason.DisplayOrder)).AsInt32().NotNullable();
    }

    #endregion
}
