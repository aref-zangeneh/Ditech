namespace Application.SevenBlades.DTOs
{
    public class AttributeFilterDTO
    {
        public IList<int> SelectedProductVariantIds;

        public AttributeFilterDTO()
        {
            SelectedProductVariantIds = new List<int>();
            AllProductVariantIds = new List<int>();
        }

        public int Id { get; set; }

        public bool IsMain { get; set; }

        public IList<int> AllProductVariantIds { get; set; }
    }
}