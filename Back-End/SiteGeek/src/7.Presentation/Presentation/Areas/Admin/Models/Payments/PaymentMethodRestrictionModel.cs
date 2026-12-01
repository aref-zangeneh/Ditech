using Framework.Models;
using Presentation.Areas.Admin.Models.Directory;

namespace Presentation.Areas.Admin.Models.Payments
{
    /// <summary>
    /// Represents a payment method restriction model
    /// </summary>
    public partial record PaymentMethodRestrictionModel : BaseSiteGeekModel
    {
        #region Ctor

        public PaymentMethodRestrictionModel()
        {
            AvailablePaymentMethods = new List<PaymentMethodModel>();
            AvailableStatePrevinces = new List<StateProvinceModel>();
            Restricted = new Dictionary<string, IDictionary<int, bool>>();
        }

        #endregion

        #region Properties

        public IList<PaymentMethodModel> AvailablePaymentMethods { get; set; }

        public IList<StateProvinceModel> AvailableStatePrevinces { get; set; }
        public IList<CityModel> AvailableCitys { get; set; }

        //[payment method system name] / [customer role id] / [restricted]
        public IDictionary<string, IDictionary<int, bool>> Restricted { get; set; }

        #endregion
    }
}