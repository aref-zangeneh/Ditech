namespace Application.SevenBlades.DTOs
{
    public class VendorFilterModelDTO
    {
        public VendorFilterModelDTO()
        {
            SelectedFilterIds = new List<int>();
        }

        public int Priority { get; set; }

        public IList<int> SelectedFilterIds { get; set; }
    }
}