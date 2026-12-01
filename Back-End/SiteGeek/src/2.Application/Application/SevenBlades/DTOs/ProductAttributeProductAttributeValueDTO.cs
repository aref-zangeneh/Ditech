using Domain.Entities.Catalog;

namespace Application.SevenBlades.DTOs
{
    public class ProductAttributeProductAttributeValueDTO
    {
        public ProductAttributeProductAttributeValueDTO()
        {
            ProductAttributeValue = new ProductAttributeValue();
        }

        public ProductAttributeValue ProductAttributeValue { get; set; }

        public int ProductAttributeId { get; set; }

        public string LocalizedName { get; set; }
    }
}