using Framework.Models;

namespace Presentation.Areas.Admin.Models.Customers
{
    public partial record CustomerNoteSearchModel : BaseSearchModel
    {
        #region

        /// <summary>
        /// Related notes to a customer
        /// </summary>
        public int CustomerId { get; set; }

        #endregion
    }
}
