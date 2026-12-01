using Framework.Models;

namespace Presentation.Areas.Admin.Models.Orders
{
    /// <summary>
    /// Represents a shipment event model
    /// </summary>
    public partial record ShipmentStatusEventModel : BaseSiteGeekModel
    {
        #region Properties

        public string EventName { get; set; }

        public string Location { get; set; }

        public string StateProvince { get; set; }

        public DateTime? Date { get; set; }

        #endregion
    }
}