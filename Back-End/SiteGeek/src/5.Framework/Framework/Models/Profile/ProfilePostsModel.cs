using Framework.Models.Common;

namespace Framework.Models.Profile;

public partial record ProfilePostsModel : BaseSiteGeekModel
{
    public IList<PostsModel> Posts { get; set; }
    public PagerModel PagerModel { get; set; }
}