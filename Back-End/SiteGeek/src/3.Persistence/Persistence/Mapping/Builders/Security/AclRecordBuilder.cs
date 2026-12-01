using Domain.Entities.Customers;
using Domain.Entities.Security;
using FluentMigrator.Builders.Create.Table;
using Persistence.Extensions;

namespace Persistence.Mapping.Builders.Security;

/// <summary>
/// Represents an ACL record entity builder
/// </summary>
public partial class AclRecordBuilder : EntityBuilder<AclRecord>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(AclRecord.EntityId)).AsInt32().NotNullable()
            .WithColumn(nameof(AclRecord.EntityName)).AsString(400).NotNullable()
            .WithColumn(nameof(AclRecord.CustomerRoleId)).AsInt32().ForeignKey<CustomerRole>();
    }

    #endregion
}
