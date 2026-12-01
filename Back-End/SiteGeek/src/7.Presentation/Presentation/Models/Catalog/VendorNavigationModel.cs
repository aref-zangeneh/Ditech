using Framework.Models;

namespace Presentation.Models.Catalog
{
    public partial record VendorNavigationModel : BaseSiteGeekModel
    {
        public VendorNavigationModel()
        {
            Vendors = new List<VendorBriefInfoModel>();
        }

        public IList<VendorBriefInfoModel> Vendors { get; set; }

        public int TotalVendors { get; set; }
    }

    public partial record VendorBriefInfoModel : BaseSiteGeekEntityModel
    {
        public string Name { get; set; }

        public string SeName { get; set; }
    }
}