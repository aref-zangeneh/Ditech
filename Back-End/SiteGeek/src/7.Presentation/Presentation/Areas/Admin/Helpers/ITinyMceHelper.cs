namespace Presentation.Areas.Admin.Helpers;

public partial interface ITinyMceHelper
{
    Task<string> GetTinyMceLanguageAsync();
}
