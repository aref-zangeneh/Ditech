namespace Domain.Entities.MegaMenu.Enums;

/// <summary>
/// Represents the display template used for rendering catalog items in the Mega Menu
/// </summary>
public enum CatalogTemplate
{
    /// <summary>
    /// A simple layout without images or advanced formatting
    /// </summary>
    Simple = 0,

    /// <summary>
    /// A layout that includes pictures or thumbnails for catalog items
    /// </summary>
    WithPictures = 5,

    /// <summary>
    /// A list-style layout for displaying catalog items in a vertical list
    /// </summary>
    List = 10
}