using Framework.Models;

namespace Presentation.Models.Catalog
{
    public partial record SearchTermAutoCompleteModel : BaseSiteGeekModel
    {
        public string Label { get; set; }

        public string Producturl { get; set; }

        public string Productpictureurl { get; set; }

        public bool Showlinktoresultsearch { get; set; }

        public string ProductCategory { get; set; }
        public int Id { get; set; }
        public string Price { get; set; }
        public bool ShowImage { get; set; }
        public bool ShowLastCategory { get; set; }
        public string TadbirCode { get; set; }
        public string ModelNumber { get; set; }
        public int CustomerClubPoint { get; set; }
        public int WillReceivePoint { get; set; }
    }
}
