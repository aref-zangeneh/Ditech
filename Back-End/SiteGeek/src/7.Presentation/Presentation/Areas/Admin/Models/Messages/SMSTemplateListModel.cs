using Framework.Models;

namespace Presentation.Areas.Admin.Models.Messages
{
    /// <summary>
    /// Represents a message template list model
    /// </summary>
    public partial record SMSTemplateListModel : BasePagedListModel<SMSTemplateModel>
    {
    }
}