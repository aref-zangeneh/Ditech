using Framework.Models;

namespace Presentation.Models.Common
{
    public partial record HeaderTopicLinksModel : BaseSiteGeekModel
    {
        public string Name { get; set; }
        public string SeName { get; set; }
    }
}