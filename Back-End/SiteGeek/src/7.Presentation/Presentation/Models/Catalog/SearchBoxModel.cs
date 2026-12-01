using Framework.Models;

namespace Presentation.Models.Catalog
{
    public partial record SearchBoxModel : BaseSiteGeekModel
    {
        public bool AutoCompleteEnabled { get; set; }
        public bool ShowProductImagesInSearchAutoComplete { get; set; }
        public int SearchTermMinimumLength { get; set; }
        public bool ShowSearchBox { get; set; }
    }
}