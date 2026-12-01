using Framework.Models;

namespace Presentation.Models.Common
{
    public partial record CurrencyModel : BaseSiteGeekEntityModel
    {
        public string Name { get; set; }

        public string CurrencySymbol { get; set; }
    }
}