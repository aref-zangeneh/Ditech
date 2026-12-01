namespace Application.SevenBlades.DTOs
{
    public class AttributeFilterModelDTO
    {
        public AttributeFilterModelDTO()
        {
            AttributeFilterDTOs = new List<AttributeFilterDTO>();
        }

        public int Priority { get; set; }

        public IList<AttributeFilterDTO> AttributeFilterDTOs { get; set; }
    }
}