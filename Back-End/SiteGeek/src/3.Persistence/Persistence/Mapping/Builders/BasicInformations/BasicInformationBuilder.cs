using Domain.Entities.BasicInfo;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.BasicInformations;

/// <summary>
/// Represents a basic information entity builder
/// </summary>
public partial class BasicInformationBuilder : EntityBuilder<BasicInformation>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(BasicInformation.Title)).AsString(500).NotNullable()
            .WithColumn(nameof(BasicInformation.Description)).AsString(int.MaxValue).NotNullable();
    }

    #endregion
}