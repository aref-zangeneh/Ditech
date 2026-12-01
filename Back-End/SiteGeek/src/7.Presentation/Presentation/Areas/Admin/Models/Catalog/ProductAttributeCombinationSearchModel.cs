using Framework.Models;

namespace Presentation.Areas.Admin.Models.Catalog
{
    /// <summary>
    /// Represents a product attribute combination search model
    /// </summary>
    public partial record ProductAttributeCombinationSearchModel : BaseSearchModel
    {
        #region Properties

        public int ProductId { get; set; }
        public string CombinationProductNameSearch { get; set; }
        public int PriceStatusId { get; set; }
        public int QuantityStatusId { get; set; }


        #endregion
    }
}