using Framework.Models;

namespace Presentation.Models.Common
{
    public partial record LogoModel : BaseSiteGeekModel
    {
        public string StoreName { get; set; }

        public string LogoPath { get; set; }
    }
}