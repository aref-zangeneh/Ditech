using Application.Cms;

namespace Application.Widgets
{
    public class NivoSliderWidget : IWidget
    {
        public bool HideFromAdminList => false;

        public IEnumerable<string> Zones => new[] { "home_page_top" };

        public string GetViewComponentName(string widgetZone)
        {
            return "NivoSlider";
        }
    }
}