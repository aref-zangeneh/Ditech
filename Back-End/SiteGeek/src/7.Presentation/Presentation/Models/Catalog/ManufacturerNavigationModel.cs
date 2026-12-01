using Framework.Models;

namespace Presentation.Models.Catalog
{
    public partial record ManufacturerNavigationModel : BaseSiteGeekModel
    {
        public ManufacturerNavigationModel()
        {
            Manufacturers = new List<ManufacturerBriefInfoModel>();
        }

        public IList<ManufacturerBriefInfoModel> Manufacturers { get; set; }

        public int TotalManufacturers { get; set; }
    }

    public partial record ManufacturerBriefInfoModel : BaseSiteGeekEntityModel
    {
        public string Name { get; set; }

        public string SeName { get; set; }

        public bool IsActive { get; set; }
        public string PictureUrl { get; set; }
        public string LandingPictureUrl { get; set; }

    }
}