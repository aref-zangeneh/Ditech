using Framework.Models;

namespace Presentation.Models.Common
{
    public partial record SocialModel : BaseSiteGeekModel
    {
        public string FacebookLink { get; set; }
        public string TwitterLink { get; set; }
        public string YoutubeLink { get; set; }
        public int WorkingLanguageId { get; set; }
        public bool NewsEnabled { get; set; }
    }
}