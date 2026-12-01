using Domain.Primitives;

namespace Domain.Entities.BasicInfo;

/// <summary>
/// Represents a basic information
/// </summary>
public class BasicInformation : BaseEntity
{
    /// <summary>
    /// Gets or sets the title
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the description
    /// </summary>
    public string Description { get; set; } = string.Empty;
}