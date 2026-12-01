namespace Application.SevenBlades.DTOs
{
    public class ManufacturerFilterModelDTO
    {
        public ManufacturerFilterModelDTO()
        {
            SelectedFilterIds = new List<int>();
        }

        public int Priority { get; set; }

        public IList<int> SelectedFilterIds { get; set; }
    }
}