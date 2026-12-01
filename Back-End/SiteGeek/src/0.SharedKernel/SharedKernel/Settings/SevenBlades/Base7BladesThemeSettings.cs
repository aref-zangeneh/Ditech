using SharedKernel.Configuration;

namespace SharedKernel.Settings.SevenBlades;
public class Base7BladesThemeSettings : ISettings
{
    public bool ShowCartQuantityMarker { get; set; }

    public bool RemoveCopyright { get; set; }

    public bool RemoveDesignedBy { get; set; }

    public int LogoImageId { get; set; }

    public string PinterestUrl { get; set; }

    public string VimeoUrl { get; set; }

    public string InstagramUrl { get; set; }

    public string CustomHeadStyles { get; set; }

    public bool LazyLoadImages { get; set; }

    public decimal ProductImageProportion { get; set; }

    public decimal CategoryImageProportion { get; set; }
}
