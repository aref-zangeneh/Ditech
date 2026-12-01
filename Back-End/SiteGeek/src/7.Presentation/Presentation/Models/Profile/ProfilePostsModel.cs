using Framework.Models;
using Presentation.Models.Common;

namespace Presentation.Models.Profile
{
    public partial record ProfilePostsModel : BaseSiteGeekModel
    {
        public IList<PostsModel> Posts { get; set; }
        public PagerModel PagerModel { get; set; }
    }
}