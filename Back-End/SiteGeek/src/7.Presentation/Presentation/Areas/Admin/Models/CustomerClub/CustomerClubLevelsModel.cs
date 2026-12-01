using Framework.Models;

namespace Presentation.Areas.Admin.Models.CustomerClub
{
    /// <summary>
    /// Represents a customer club model
    /// </summary>
    public partial record CustomerClubLevelsModel : BaseSiteGeekEntityModel
    {
        #region Ctor

        public CustomerClubLevelsModel()
        {
            PriceRanges = new List<CustomerClubPriceRangeModel>();
        }

        #endregion

        #region Properties

        public string Name { get; set; }
        public int PointsFrom { get; set; }
        public int PointsTo { get; set; }
        public string SystemName { get; set; }
        public int Id { get; set; }
        public List<CustomerClubPriceRangeModel> PriceRanges { get; set; }
        #endregion

        #region Nested classes

        public partial record CustomerClubPriceRangeModel
        {
            public int Id { get; set; }
            public decimal From { get; set; }
            public decimal To { get; set; }
            public int Percent { get; set; }
            public decimal MaxDiscount { get; set; }
            public int LevelId { get; set; }
            public string LevelName { get; set; }
        }

        #endregion
    }
}