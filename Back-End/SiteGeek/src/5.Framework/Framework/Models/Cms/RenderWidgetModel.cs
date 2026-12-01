namespace Framework.Models.Cms;

public partial record RenderWidgetModel : BaseSiteGeekModel
{
    public string WidgetViewComponent { get; set; }
    public object WidgetViewComponentArguments { get; set; }
}