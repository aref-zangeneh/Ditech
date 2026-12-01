using Domain.Entities.Catalog.Enums;
using Framework.Models;

namespace Presentation.Models.Vendors
{
    public partial record VendorAttributeModel : BaseSiteGeekEntityModel
    {
        public VendorAttributeModel()
        {
            Values = new List<VendorAttributeValueModel>();
        }

        public string Name { get; set; }

        public bool IsRequired { get; set; }

        /// <summary>
        /// Default value for textboxes
        /// </summary>
        public string DefaultValue { get; set; }

        public AttributeControlType AttributeControlType { get; set; }

        public IList<VendorAttributeValueModel> Values { get; set; }

    }

    public partial record VendorAttributeValueModel : BaseSiteGeekEntityModel
    {
        public string Name { get; set; }

        public bool IsPreSelected { get; set; }
    }
}