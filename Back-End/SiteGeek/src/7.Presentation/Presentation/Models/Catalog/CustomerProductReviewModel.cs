using Framework.Models;
using Framework.Models.Common;

namespace Presentation.Models.Catalog
{
    public record CustomerProductReviewModel : BaseSiteGeekModel
    {
        public CustomerProductReviewModel()
        {
            AdditionalProductReviewList = new List<ProductReviewReviewTypeMappingModel>();
        }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductSeName { get; set; }
        public string ColorName { get; set; }
        public string CustomerName { get; set; }
        public string ColorCode { get; set; }
        public string Title { get; set; }
        public string ReviewText { get; set; }
        public string ReplyText { get; set; }
        public bool IsProductBuyer { get; set; }
        public int Rating { get; set; }
        public string WrittenOnStr { get; set; }
        public string ApprovalStatus { get; set; }
        public IList<ProductReviewReviewTypeMappingModel> AdditionalProductReviewList { get; set; }
    }

    public record CustomerProductReviewsModel : BaseSiteGeekModel
    {
        public CustomerProductReviewsModel()
        {
            ProductReviews = new List<CustomerProductReviewModel>();
        }

        public IList<CustomerProductReviewModel> ProductReviews { get; set; }
        public PagerModel PagerModel { get; set; }
        public bool IsProductBuyer { get; set; }

        #region Nested class

        /// <summary>
        /// record that has only page for route value. Used for (My Account) My Product Reviews pagination
        /// </summary>
        public partial record CustomerProductReviewsRouteValues : IRouteValues
        {
            public int pageNumber { get; set; }
        }

        #endregion
    }
}