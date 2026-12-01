using Framework.Models;
using Framework.Mvc.ModelBinding;
using Presentation.Models.Common;

namespace Presentation.Models.Order
{
    public partial record CustomerRewardPointsModel : BaseSiteGeekModel
    {
        public CustomerRewardPointsModel()
        {
            RewardPoints = new List<RewardPointsHistoryModel>();
        }

        public IList<RewardPointsHistoryModel> RewardPoints { get; set; }
        public PagerModel PagerModel { get; set; }
        public int RewardPointsBalance { get; set; }
        public string RewardPointsAmount { get; set; }
        public int MinimumRewardPointsBalance { get; set; }
        public string MinimumRewardPointsAmount { get; set; }

        #region Nested classes

        public partial record RewardPointsHistoryModel : BaseSiteGeekEntityModel
        {
            [SiteGeekResourceDisplayName("RewardPoints.Fields.Points")]
            public int Points { get; set; }

            [SiteGeekResourceDisplayName("RewardPoints.Fields.PointsBalance")]
            public string PointsBalance { get; set; }

            [SiteGeekResourceDisplayName("RewardPoints.Fields.Message")]
            public string Message { get; set; }

            [SiteGeekResourceDisplayName("RewardPoints.Fields.CreatedDate")]
            public DateTime CreatedOn { get; set; }

            [SiteGeekResourceDisplayName("RewardPoints.Fields.EndDate")]
            public DateTime? EndDate { get; set; }
        }

        #endregion
    }
}