using Application.Cms;

namespace Application.Widgets
{
    public class GoogleAnalyticsWidget : IWidget
    {
        public bool HideFromAdminList => false;

        public IEnumerable<string> Zones => new[] { "head_html_tag" };

        public string GetViewComponentName(string widgetZone)
        {
            return "GoogleAnalytics";
        }
    }
}