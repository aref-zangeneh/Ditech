using Domain.Entities.MegaMenu.Enums;
using Domain.Primitives;

namespace Domain.Entities.MegaMenu;

/// <summary>
/// Represents an item within a mega menu, which can be a link, category, manufacturer, or custom entity,
/// with support for styling, ordering, layout, access control, and localization
/// </summary>
public class MenuItem : BaseEntity, ILocalizedEntity, IAclSupported
{
    /// <summary>
    /// Gets or sets the type of the menu item (e.g., Category, Manufacturer, Custom URL)
    /// </summary>
    public MenuItemType Type { get; set; }

    /// <summary>
    /// Gets or sets the display title of the menu item
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the URL the menu item points to
    /// </summary>
    public string Url { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether the link should open in a new browser window
    /// </summary>
    public bool OpenInNewWindow { get; set; }

    /// <summary>
    /// Gets or sets the order in which the item is displayed within its group
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// Gets or sets the CSS class applied to this menu item for custom styling
    /// </summary>
    public string CssClass { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the maximum number of entities (e.g., products, categories) to load under this item
    /// </summary>
    public int MaximumNumberOfEntities { get; set; }

    /// <summary>
    /// Gets or sets the number of boxes (columns) to display per row for child entities
    /// </summary>
    public int NumberOfBoxesPerRow { get; set; }

    /// <summary>
    /// Gets or sets the catalog template to be used for rendering this menu item
    /// </summary>
    public CatalogTemplate CatalogTemplate { get; set; }

    /// <summary>
    /// Gets or sets the image size for any icon or thumbnail associated with the item
    /// </summary>
    public int ImageSize { get; set; }

    /// <summary>
    /// Gets or sets the ID of the associated entity (e.g., category ID, manufacturer ID)
    /// </summary>
    public int EntityId { get; set; }

    /// <summary>
    /// Gets or sets the widget zone this menu item belongs to, for flexible placement
    /// </summary>
    public string WidgetZone { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the width of the menu item, typically used for layout customization
    /// </summary>
    public decimal Width { get; set; }

    /// <summary>
    /// Gets or sets the ID of the parent menu item if this is a sub-item
    /// </summary>
    public int ParentMenuItemId { get; set; }

    /// <summary>
    /// Gets or sets the ID of the menu this item belongs to
    /// </summary>
    public int? MenuId { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether this menu item is subject to access control rules (ACL)
    /// </summary>
    public bool SubjectToAcl { get; set; }
}
