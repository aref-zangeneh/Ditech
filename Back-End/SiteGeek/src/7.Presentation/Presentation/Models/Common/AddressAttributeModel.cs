using Domain.Entities.Catalog.Enums;
using Framework.Models;

namespace Presentation.Models.Common
{
    public partial record AddressAttributeModel : BaseSiteGeekEntityModel
    {
        public AddressAttributeModel()
        {
            Values = new List<AddressAttributeValueModel>();
        }

        public string Name { get; set; }

        public bool IsRequired { get; set; }

        /// <summary>
        /// Default value for textboxes
        /// </summary>
        public string DefaultValue { get; set; }

        public AttributeControlType AttributeControlType { get; set; }

        public IList<AddressAttributeValueModel> Values { get; set; }
    }

    public partial record AddressAttributeValueModel : BaseSiteGeekEntityModel
    {
        public string Name { get; set; }

        public bool IsPreSelected { get; set; }
    }
}