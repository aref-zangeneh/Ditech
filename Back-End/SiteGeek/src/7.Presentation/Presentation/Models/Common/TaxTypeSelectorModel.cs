using Framework.Models;
using SharedKernel.Enums;

namespace Presentation.Models.Common
{
    public partial record TaxTypeSelectorModel : BaseSiteGeekModel
    {
        public TaxDisplayType CurrentTaxType { get; set; }
    }
}