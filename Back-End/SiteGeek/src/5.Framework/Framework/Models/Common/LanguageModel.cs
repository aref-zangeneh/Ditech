namespace Framework.Models.Common;

public partial record LanguageModel : BaseSiteGeekEntityModel
{
    public string Name { get; set; }

    public string FlagImageFileName { get; set; }
}