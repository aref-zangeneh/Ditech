using Domain.Entities.Catalog;
using SharedKernel;

namespace Application.SevenBlades.DTOs
{
    public class ProductsResultDataDTO
    {
        public IPagedList<Product> ProductsPagedList { get; set; }

        public IList<int> SpecificationOptionIds { get; set; }

        public IList<int> ProductVariantIds { get; set; }

        public IList<int> ManufacturerIds { get; set; }

        public IList<int> VendorIds { get; set; }

        public bool HasProductsOnSale { get; set; }

        public bool HasProductsInStock { get; set; }
    }
}