using Domain.Primitives;

namespace Domain.Entities.ProductRibbons;

/// <summary>
/// Represents an image associated with a product ribbon,
/// used to visually enhance the ribbon on product displays
/// </summary>
public class RibbonPicture : BaseEntity
{
    /// <summary>
    /// Gets or sets the ID of the picture associated with the ribbon
    /// </summary>
    public int PictureId { get; set; }
}