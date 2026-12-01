namespace Framework.Models.Commonl;

public partial record CurrencyModel : BaseSiteGeekEntityModel
{
    public string Name { get; set; }

    public string CurrencySymbol { get; set; }
}