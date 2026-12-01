namespace Domain.Entities.MegaMenu.Enums;

/// <summary>
/// Represents the different types of menu items that can be displayed in a Mega Menu
/// </summary>
public enum MenuItemType
{
    /// <summary>
    /// A link to a list of categories
    /// </summary>
    Categories = 0,

    /// <summary>
    /// A link to a list of manufacturers
    /// </summary>
    Manufacturers = 20,

    /// <summary>
    /// A link to a list of vendors
    /// </summary>
    Vendors = 30,

    /// <summary>
    /// A link to a specific product
    /// </summary>
    Product = 40,

    /// <summary>
    /// A link to CMS topics or custom content pages
    /// </summary>
    Topics = 50,

    /// <summary>
    /// A link to forums
    /// </summary>
    Forums = 70,

    /// <summary>
    /// A link to a list of product tags
    /// </summary>
    ProductTags = 85,

    /// <summary>
    /// A layout component for defining multiple columns
    /// </summary>
    ColumnsLayout = 150,

    /// <summary>
    /// A layout component for defining multiple rows
    /// </summary>
    RowsLayout = 151,

    /// <summary>
    /// A single column container within a layout
    /// </summary>
    Column = 155,

    /// <summary>
    /// A single row container within a layout
    /// </summary>
    Row = 156,

    /// <summary>
    /// A static or decorative image used in the menu
    /// </summary>
    Picture = 160,

    /// <summary>
    /// A custom URL link
    /// </summary>
    CustomLink = 200,

    /// <summary>
    /// A link to the homepage
    /// </summary>
    HomePage = 300,

    /// <summary>
    /// A link to the customer account information page
    /// </summary>
    CustomerInfo = 305,

    /// <summary>
    /// A link to the contact us page
    /// </summary>
    ContactUs = 310,

    /// <summary>
    /// A link to the new products page
    /// </summary>
    NewProducts = 315,

    /// <summary>
    /// A link to a list of all manufacturers
    /// </summary>
    ManufacturerList = 335,

    /// <summary>
    /// A link to a list of all vendors
    /// </summary>
    VendorList = 340,

    /// <summary>
    /// A link to view all product tags
    /// </summary>
    ProductTagsAll = 345,

    /// <summary>
    /// A link to the product search page
    /// </summary>
    ProductSearch = 350,

    /// <summary>
    /// A link to the shopping cart
    /// </summary>
    ShoppingCart = 355,

    /// <summary>
    /// A link to the wishlist
    /// </summary>
    Wishlist = 360,

    /// <summary>
    /// A link to the product comparison page
    /// </summary>
    CompareProducts = 365,

    /// <summary>
    /// A link to the checkout page
    /// </summary>
    Checkout = 370,

    /// <summary>
    /// A link to the login page
    /// </summary>
    Login = 375,

    /// <summary>
    /// A link to the registration page
    /// </summary>
    Register = 380,

    /// <summary>
    /// A link to the site map
    /// </summary>
    Sitemap = 385,

    /// <summary>
    /// A link to the recently viewed products page
    /// </summary>
    RecentlyViewedProducts = 390
}
