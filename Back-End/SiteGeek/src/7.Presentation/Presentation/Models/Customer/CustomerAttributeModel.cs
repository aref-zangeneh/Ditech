using Domain.Entities.Catalog.Enums;
using Framework.Models;

namespace Presentation.Models.Customer
{
    public partial record CustomerAttributeModel : BaseSiteGeekEntityModel
    {
        public CustomerAttributeModel()
        {
            Values = new List<CustomerAttributeValueModel>();
        }

        public string Name { get; set; }

        public bool IsRequired { get; set; }

        /// <summary>
        /// Default value for textboxes
        /// </summary>
        public string DefaultValue { get; set; }

        public AttributeControlType AttributeControlType { get; set; }

        public IList<CustomerAttributeValueModel> Values { get; set; }

    }

    public partial record CustomerAttributeValueModel : BaseSiteGeekEntityModel
    {
        public string Name { get; set; }

        public bool IsPreSelected { get; set; }
    }
}