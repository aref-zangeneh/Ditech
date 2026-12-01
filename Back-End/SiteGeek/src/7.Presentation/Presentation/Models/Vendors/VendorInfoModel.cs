using Framework.Models;
using Framework.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace Presentation.Models.Vendors
{
    public record VendorInfoModel : BaseSiteGeekModel
    {
        public VendorInfoModel()
        {
            VendorAttributes = new List<VendorAttributeModel>();
        }

        [SiteGeekResourceDisplayName("Account.VendorInfo.Name")]
        public string Name { get; set; }

        [DataType(DataType.EmailAddress)]
        [SiteGeekResourceDisplayName("Account.VendorInfo.Email")]
        public string Email { get; set; }

        [SiteGeekResourceDisplayName("Account.VendorInfo.Description")]
        public string Description { get; set; }

        [SiteGeekResourceDisplayName("Account.VendorInfo.Picture")]
        public string PictureUrl { get; set; }

        public IList<VendorAttributeModel> VendorAttributes { get; set; }
    }
}