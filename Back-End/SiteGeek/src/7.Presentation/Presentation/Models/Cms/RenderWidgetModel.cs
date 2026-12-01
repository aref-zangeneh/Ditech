using Framework.Models;

namespace Presentation.Models.Cms
{
    public partial record RenderWidgetModel : BaseSiteGeekModel
    {
        public string WidgetViewComponentName { get; set; }
        public object WidgetViewComponentArguments { get; set; }
    }
}