using Framework.Models;

namespace Presentation.Models.Customer
{
    public partial record CustomerAvatarModel : BaseSiteGeekModel
    {
        public string AvatarUrl { get; set; }
    }
}