using Framework.Models;
using Presentation.Models.Common;

namespace Presentation.Models.PrivateMessages
{
    public partial record PrivateMessageListModel : BaseSiteGeekModel
    {
        public IList<PrivateMessageModel> Messages { get; set; }
        public PagerModel PagerModel { get; set; }
    }
}