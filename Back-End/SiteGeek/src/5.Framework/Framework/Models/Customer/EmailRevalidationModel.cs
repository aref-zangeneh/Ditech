namespace Framework.Models.Customer;

public partial record EmailRevalidationModel : BaseSiteGeekModel
{
    public string Result { get; set; }

    public string ReturnUrl { get; set; }
}