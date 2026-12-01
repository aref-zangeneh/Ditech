using Framework.Models;
using System.ComponentModel.DataAnnotations;

namespace Presentation.Models.Newsletter
{
    public partial record NewsletterBoxModel : BaseSiteGeekModel
    {
        [DataType(DataType.EmailAddress)]
        public string NewsletterEmail { get; set; }
        public bool AllowToUnsubscribe { get; set; }
    }
}