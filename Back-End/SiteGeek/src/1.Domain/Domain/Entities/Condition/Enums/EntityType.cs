namespace Domain.Entities.Condition.Enums;

/// <summary>
/// Represents the different types of entities that can be targeted or affected by a condition
/// </summary>
public enum EntityType
{
    /// <summary>
    /// An attachment entity, such as a file or document
    /// </summary>
    Attachment = 5,

    /// <summary>
    /// A tab entity, typically used in tabbed interfaces
    /// </summary>
    Tab = 10,

    /// <summary>
    /// A slider component, commonly used for rotating banners or product images
    /// </summary>
    Slider = 0xF, // 15 in decimal

    /// <summary>
    /// SEO-related entity, such as metadata or search keywords
    /// </summary>
    SEO = 20,

    /// <summary>
    /// An HTML widget embedded in a page
    /// </summary>
    HtmlWidget = 25,

    /// <summary>
    /// A visual ribbon or badge displayed on a product
    /// </summary>
    ProductRibbon = 30,

    /// <summary>
    /// A basic carousel component for rotating content
    /// </summary>
    Carousel = 35,

    /// <summary>
    /// An advanced or extended version of a carousel
    /// </summary>
    UltimateCarousel = 37,

    /// <summary>
    /// A sale campaign entity, used for marketing and promotional purposes
    /// </summary>
    SaleCampaign = 40,

    /// <summary>
    /// A special offer for the "Sale of the Day" section
    /// </summary>
    SaleOfTheDayOffer = 45,

    /// <summary>
    /// A group item, possibly part of a bundle or set
    /// </summary>
    GroupItem = 50,

    /// <summary>
    /// A social media feed integration
    /// </summary>
    SocialFeed = 55,

    /// <summary>
    /// A navigation menu or menu item
    /// </summary>
    Menu = 60,

    /// <summary>
    /// A locator component, such as a store or map locator
    /// </summary>
    Locator = 65
}