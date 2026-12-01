using Framework.Models;

namespace Presentation.Models.Common
{
    public partial record StoreThemeModel : BaseSiteGeekModel
    {
        public string Name { get; set; }
        public string Title { get; set; }
    }
}