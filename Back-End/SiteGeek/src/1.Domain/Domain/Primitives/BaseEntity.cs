namespace Domain.Primitives;

/// <summary>
/// Represents the base class for entities
/// </summary>
public abstract partial class BaseEntity
{
    /// <summary>
    /// Gets or sets the entity identifier
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    ///  Gets or sets the date and time of instance creation
    /// </summary>
    public DateTime CreatedOnUtc { get; set; } = DateTime.UtcNow;

    /// <summary>
    ///  Gets or sets the date and time of instance modification
    /// </summary>
    public DateTime? UpdatedOnUtc { get; set; }
}