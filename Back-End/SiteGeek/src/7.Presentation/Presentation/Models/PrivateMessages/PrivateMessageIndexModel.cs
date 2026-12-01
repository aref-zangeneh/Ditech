using Framework.Models;

namespace Presentation.Models.PrivateMessages
{
    public partial record PrivateMessageIndexModel : BaseSiteGeekModel
    {
        public int InboxPage { get; set; }
        public int SentItemsPage { get; set; }
        public bool SentItemsTabSelected { get; set; }
    }
}