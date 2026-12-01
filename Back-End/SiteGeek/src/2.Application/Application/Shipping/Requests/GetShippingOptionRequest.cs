using Domain.Entities.Catalog;
using Domain.Entities.Common;
using Domain.Entities.Customers;
using Domain.Entities.Directory;
using Domain.Entities.Orders;
using Domain.Entities.Shipping;

namespace Application.Shipping.Requests;

/// <summary>
/// Represents a request for getting shipping rate options
/// </summary>
public partial class GetShippingOptionRequest
{
    #region Properties

    /// <summary>
    /// Gets or sets a customer
    /// </summary>
    public virtual Customer Customer { get; set; }

    /// <summary>
    /// Gets or sets a shopping cart items
    /// </summary>
    public IList<PackageItem> Items { get; set; } = new List<PackageItem>();

    /// <summary>
    /// Gets or sets a shipping address (where we ship to)
    /// </summary>
    public Address ShippingAddress { get; set; }

    /// <summary>
    /// Shipped from warehouse
    /// </summary>
    public Warehouse WarehouseFrom { get; set; }

    /// <summary>
    /// Shipped from stateProvince
    /// </summary>
    public StateProvince StateProvinceFrom { get; set; }

    /// <summary>
    /// Shipped from City
    /// </summary>
    public City CityFroms { get; set; }

    /// <summary>
    /// Shipped from zip/postal code
    /// </summary>
    public string ZipPostalCodeFrom { get; set; } = string.Empty;

    /// <summary>
    /// Shipped from county
    /// </summary>
    public string CountyFrom { get; set; } = string.Empty;

    /// <summary>
    /// Shipped from city
    /// </summary>
    public string CityFrom { get; set; } = string.Empty;

    /// <summary>
    /// Shipped from address
    /// </summary>
    public string AddressFrom { get; set; } = string.Empty;

    /// <summary>
    /// Limit to store (identifier)
    /// </summary>
    public int StoreId { get; set; }

    #endregion

    #region Nested classes

    /// <summary>
    /// Package item
    /// </summary>
    public class PackageItem
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="sci">Shopping cart item</param>
        /// <param name="product">Product</param>
        /// <param name="qty">Override "Quantity" property of shopping cart item</param>
        public PackageItem(ShoppingCartItem sci, Product product, int? qty = null)
        {
            ShoppingCartItem = sci;
            Product = product;
            OverriddenQuantity = qty;
        }

        /// <summary>
        /// Shopping cart item
        /// </summary>
        public ShoppingCartItem ShoppingCartItem { get; set; }

        /// <summary>
        /// Product
        /// </summary>
        public Product Product { get; set; }

        /// <summary>
        /// If specified, override "Quantity" property of "ShoppingCartItem
        /// </summary>
        public int? OverriddenQuantity { get; set; }

        /// <summary>
        /// Get quantity
        /// </summary>
        /// <returns></returns>
        public int GetQuantity()
        {
            if (OverriddenQuantity.HasValue)
                return OverriddenQuantity.Value;

            return ShoppingCartItem.Quantity;
        }
    }

    #endregion
}