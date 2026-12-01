using Framework.Models;

namespace Presentation.Areas.Admin.Models.Common
{
    public partial record SystemWarningModel : BaseSiteGeekModel
    {
        public SystemWarningLevel Level { get; set; }

        public string Text { get; set; }

        public bool DontEncode { get; set; }
    }
}