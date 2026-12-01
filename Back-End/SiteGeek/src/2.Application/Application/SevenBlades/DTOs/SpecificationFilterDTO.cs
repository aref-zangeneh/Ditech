namespace Application.SevenBlades.DTOs
{
    public class SpecificationFilterDTO
    {
        public SpecificationFilterDTO()
        {
            SelectedFilterIds = new List<int>();
        }

        public int Id { get; set; }

        public bool IsMain { get; set; }

        public IList<int> SelectedFilterIds { get; set; }
    }
}