using Framework.Models;

namespace Presentation.Areas.Admin.Models.Cms
{
    public partial record RenderWidgetModel : BaseSiteGeekModel
    {
        public string WidgetViewComponentName { get; set; }
        public object WidgetViewComponentArguments { get; set; }
    }
}