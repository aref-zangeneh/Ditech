using Framework.Mvc.ModelBinding;

namespace Presentation.Models.Customer
{
    public partial record CustomerInformationModel
    {
        [SiteGeekResourceDisplayName("Account.Add.Fields.Sheba")]
        public string Sheba { get; set; }

        [SiteGeekResourceDisplayName("Account.Add.Fields.FirstName")]
        public string Firstname { get; set; }

        [SiteGeekResourceDisplayName("Account.Add.Fields.LastName")]
        public string Lastname { get; set; }

        [SiteGeekResourceDisplayName("Account.Add.Fields.NationalCode")]
        public string NationalCode { get; set; }

        [SiteGeekResourceDisplayName("Account.Add.Fields.CitizenCode")]
        public string CitizenCode { get; set; }

        [SiteGeekResourceDisplayName("Account.Add.Fields.Email")]
        public string Email { get; set; }

        [SiteGeekResourceDisplayName("Account.Add.Fields.Job")]
        public string Job { get; set; }

    }
}