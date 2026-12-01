using SharedKernel.Enums;

namespace Framework.Models.Common;

public partial record TaxTypeSelectorModel : BaseSiteGeekModel
{
    public TaxDisplayType CurrentTaxType { get; set; }
}