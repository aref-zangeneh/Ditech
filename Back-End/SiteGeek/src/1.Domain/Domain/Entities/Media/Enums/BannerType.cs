namespace Domain.Entities.Media.Enums;

/// <summary>
/// Specifies the types and positions of banners displayed in the application.
/// </summary>
public enum BannerType
{
    /// <summary>
    /// Applies to all banner locations.
    /// </summary>
    All = 0,

    /// <summary>
    /// Banner displayed at the top-right of the homepage.
    /// </summary>
    HomePageTopRight = 1,

    /// <summary>
    /// Banner displayed at the top-left of the homepage.
    /// </summary>
    HomePageTopLeft = 2,

    /// <summary>
    /// Banner displayed in the middle section of the homepage.
    /// </summary>
    HomePageMiddle = 3,

    /// <summary>
    /// Banner displayed in the bottom bar of the homepage.
    /// </summary>
    HomePageBottomBar = 4,

    /// <summary>
    /// Banner displayed at the bottom of the homepage.
    /// </summary>
    HomePageBottom = 5,

    /// <summary>
    /// Banner displayed on the profile page.
    /// </summary>
    Profile = 6
}