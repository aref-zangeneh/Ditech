using Domain.Entities.Orders;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.Orders;

/// <summary>
/// Represents a return request action entity builder
/// </summary>
public partial class ReturnRequestActionBuilder : EntityBuilder<ReturnRequestAction>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(ReturnRequestAction.Name)).AsString(400).NotNullable()
            .WithColumn(nameof(ReturnRequestAction.DisplayOrder)).AsInt32().NotNullable();
    }

    #endregion
}