namespace Application.SevenBlades.DTOs
{
    public class SpecificationFilterModelDTO
    {
        public SpecificationFilterModelDTO()
        {
            SpecificationFilterDTOs = new List<SpecificationFilterDTO>();
        }

        public int Priority { get; set; }

        public IList<SpecificationFilterDTO> SpecificationFilterDTOs { get; set; }
    }
}