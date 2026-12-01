using AutoMapper;

namespace SharedKernel.Infrastructure.Mapper;

/// <summary>
/// Mapper profile registrar interface
/// </summary>
public interface IOrderedMapperProfile
{

    /// <summary>
    /// Gets order of this configuration implementation
    /// </summary>
    int Order { get; }

    /// <summary>
    /// Configures custom AutoMapper rules for this profile.
    /// </summary>
    /// <param name="cfg">The AutoMapper configuration expression.</param>
    void ConfigureAutoMapperRules(IMapperConfigurationExpression cfg);
}