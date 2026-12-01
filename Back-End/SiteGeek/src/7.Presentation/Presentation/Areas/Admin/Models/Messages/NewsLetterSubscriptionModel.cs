using Framework.Models;
using Framework.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace Presentation.Areas.Admin.Models.Messages
{
    /// <summary>
    /// Represents a newsletter subscription model
    /// </summary>
    public partial record NewsletterSubscriptionModel : BaseSiteGeekEntityModel
    {
        #region Properties

        [DataType(DataType.EmailAddress)]
        [SiteGeekResourceDisplayName("Admin.Promotions.NewsLetterSubscriptions.Fields.Email")]
        public string Email { get; set; }

        [SiteGeekResourceDisplayName("Admin.Promotions.NewsLetterSubscriptions.Fields.Active")]
        public bool Active { get; set; }

        [SiteGeekResourceDisplayName("Admin.Promotions.NewsLetterSubscriptions.Fields.Store")]
        public string StoreName { get; set; }

        [SiteGeekResourceDisplayName("Admin.Promotions.NewsLetterSubscriptions.Fields.CreatedOn")]
        public string CreatedOn { get; set; }

        #endregion
    }
}