using Domain.Entities.Customers;
using Domain.Entities.Orders;

namespace Application.Tax.Requests;

/// <summary>
/// Represents a request to get tax total
/// </summary>
public partial class TaxTotalRequest
{
    #region Properties

    /// <summary>
    /// Gets or sets a shopping cart
    /// </summary>
    public IList<ShoppingCartItem> ShoppingCart { get; set; } = new List<ShoppingCartItem>();

    /// <summary>
    /// Gets or sets a customer
    /// </summary>
    public Customer Customer { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to use payment method additional fee
    /// </summary>
    public bool UsePaymentMethodAdditionalFee { get; set; }

    /// <summary>
    /// Gets or sets a store identifier
    /// </summary>
    public int StoreId { get; set; }

    #endregion
}