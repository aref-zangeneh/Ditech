using Microsoft.AspNetCore.Mvc.Rendering;

namespace Presentation.Areas.Admin.Models.Messages;

public class SendSmsPageModel
{
    public int SelectedSmsAccountId { get; set; }
    public string SelectedSenderLineNumber { get; set; } = string.Empty;
    public string SendMode { get; set; } = "simple"; // "simple" | "template"
    public string ReceptorsRaw { get; set; } = string.Empty;
    public int SelectedCustomerRoleId { get; set; }
    public string MessageBody { get; set; } = string.Empty;
    public string TemplateIdOrName { get; set; } = string.Empty;
    public string TemplateParametersRaw { get; set; } = string.Empty;
    public bool QueueOnly { get; set; }

    public string ProvidersJson { get; set; } = "[]";
    public string SchemasJson { get; set; } = "[]";
    public List<SelectListItem> AvailableProviders { get; set; } = new();
    public List<SelectListItem> AvailableCustomerRoles { get; set; } = new();
}

public class SendSmsAjaxRequest
{
    public int SmsAccountId { get; set; }
    public string SenderLineNumber { get; set; } = string.Empty;
    public string SendMode { get; set; } = "simple"; // "simple" | "template"
    public string ReceptorsRaw { get; set; } = string.Empty;
    public int CustomerRoleId { get; set; }
    public string MessageBody { get; set; } = string.Empty;
    public string TemplateIdOrName { get; set; } = string.Empty;
    public string TemplateParametersRaw { get; set; } = string.Empty;
    public bool QueueOnly { get; set; }
}
