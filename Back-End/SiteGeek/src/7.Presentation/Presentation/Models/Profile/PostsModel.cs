using Framework.Models;

namespace Presentation.Models.Profile
{
    public partial record PostsModel : BaseSiteGeekModel
    {
        public int ForumTopicId { get; set; }
        public string ForumTopicTitle { get; set; }
        public string ForumTopicSlug { get; set; }
        public string ForumPostText { get; set; }
        public string Posted { get; set; }
    }
}