using Domain.Entities.OneTimePassword;
using FluentMigrator.Builders.Create.Table;

namespace Persistence.Mapping.Builders.OneTimePassword;

/// <summary>
/// Represents an OTP code entity builder
/// </summary>
public partial class OtpCodeBuilder : EntityBuilder<OtpCode>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(OtpCode.VerificationCode)).AsString(5).NotNullable()
            .WithColumn(nameof(OtpCode.PhoneNumber)).AsString(64).NotNullable()
            .WithColumn(nameof(OtpCode.CustomerId)).AsInt32().Nullable()
            .WithColumn(nameof(OtpCode.Timeout)).AsInt32().NotNullable();
    }

    #endregion
}
