using Framework.Mvc.ModelBinding;

namespace Presentation.Models.Customer
{
    public partial record CustomerLegalInformationModel
    {

        [SiteGeekResourceDisplayName("Account.Add.Fields.Companyname")]
        public string Companyname { get; set; }


        [SiteGeekResourceDisplayName("Account.Add.Fields.NationalId")]
        public string NationalId { get; set; }


        [SiteGeekResourceDisplayName("Account.Add.Fields.RegistrationNumber")]
        public string RegistrationNumber { get; set; }
        [SiteGeekResourceDisplayName("Account.Add.Fields.EconomicCode")]
        public string EconomicCode { get; set; }

    }
}