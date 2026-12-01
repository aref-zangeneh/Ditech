using Framework.Models;

namespace Presentation.Areas.Admin.Models.CustomerClub
{
    public partial record CustomerClubLevelModel : BaseSiteGeekEntityModel
    {
        #region Fields

        public string Name { get; set; }

        public int PointsFrom { get; set; }

        public int PointsTo { get; set; }

        public string SystemName { get; set; }

        #endregion
    }
}
