using Application.Catalog.Interfaces;
using Application.Common.Interfaces;
using Application.Customers.Interfaces;
using Application.Directory.Interfaces;
using Application.Logging;
using Application.Tax.Interfaces;
using Application.Tax.Requests;
using Application.Tax.Results;
using Domain;
using Domain.Entities.Catalog;
using Domain.Entities.Common;
using Domain.Entities.Customers;
using Domain.Entities.Directory;
using Domain.Entities.Orders;
using Domain.Entities.Shipping;
using Domain.Entities.Tax.Enums;
using SharedKernel.Defaults;
using SharedKernel.Enums;
using SharedKernel.Extensions.Events;
using SharedKernel.Settings.Common;
using SharedKernel.Settings.Customers;
using SharedKernel.Settings.Shipping;
using SharedKernel.Settings.Tax;
using System.Text.RegularExpressions;

namespace Application.Tax;

/// <summary>
/// Tax service
/// </summary>
public partial class TaxService : ITaxService
{
    #region Fields

    protected readonly AddressSettings _addressSettings;
    protected readonly CustomerSettings _customerSettings;
    protected readonly IAddressService _addressService;
    protected readonly IStateProvinceService _stateProvinceService;
    protected readonly ICustomerService _customerService;
    protected readonly IEventPublisher _eventPublisher;
    protected readonly IGenericAttributeService _genericAttributeService;
    protected readonly IGeoLookupService _geoLookupService;
    protected readonly ILogger _logger;
    protected readonly ICityService _cityService;
    protected readonly IStoreContext _storeContext;
    //protected readonly ITaxPluginManager _taxPluginManager;
    protected readonly IWebHelper _webHelper;
    protected readonly IWorkContext _workContext;
    protected readonly ShippingSettings _shippingSettings;
    protected readonly TaxSettings _taxSettings;
    protected readonly IProductAttributeService _productAttributeService;

    #endregion

    #region Ctor

    // TODO : Removing Dependency of plugins needed in this class
    public TaxService(AddressSettings addressSettings,
        CustomerSettings customerSettings,
        IAddressService addressService,
        IStateProvinceService stateProvinceService,
        ICustomerService customerService,
        IEventPublisher eventPublisher,
        IGenericAttributeService genericAttributeService,
        IGeoLookupService geoLookupService,
        ILogger logger,
        ICityService cityService,
        IStoreContext storeContext,
        //ITaxPluginManager taxPluginManager,
        IWebHelper webHelper,
        IWorkContext workContext,
        ShippingSettings shippingSettings,
        TaxSettings taxSettings,
        IProductAttributeService productAttributeService)
    {
        _addressSettings = addressSettings;
        _customerSettings = customerSettings;
        _addressService = addressService;
        _stateProvinceService = stateProvinceService;
        _customerService = customerService;
        _eventPublisher = eventPublisher;
        _genericAttributeService = genericAttributeService;
        _geoLookupService = geoLookupService;
        _logger = logger;
        _cityService = cityService;
        _storeContext = storeContext;
        //_taxPluginManager = taxPluginManager;
        _webHelper = webHelper;
        _workContext = workContext;
        _shippingSettings = shippingSettings;
        _taxSettings = taxSettings;
        _productAttributeService = productAttributeService;
    }

    #endregion

    #region Utilities

    /// <summary>
    /// Get a value indicating whether a customer is consumer (a person, not a company) located in Europe Union
    /// </summary>
    /// <param name="customer">Customer</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    protected virtual async Task<bool> IsEuConsumerAsync(Customer customer)
    {
        if (customer == null)
            throw new ArgumentNullException(nameof(customer));

        StateProvince stateProvince = null;

        //get stateProvince from billing address
        if (_addressSettings.StateProvinceEnabled && await _customerService.GetCustomerShippingAddressAsync(customer) is Address billingAddress)
            stateProvince = await _stateProvinceService.GetStateProvinceByAddressAsync(billingAddress);

        //get stateProvince specified during registration?
        if (stateProvince == null && _customerSettings.StateProvinceEnabled)
        {
            var stateProvinceId = await _genericAttributeService.GetAttributeAsync<Customer, int>(customer.Id, SiteGeekCustomerDefaults.StateProvinceIdAttribute);
            stateProvince = await _stateProvinceService.GetStateProvinceByIdAsync(stateProvinceId);
        }

        //get stateProvince by IP address
        if (stateProvince == null)
        {
            var ipAddress = _webHelper.GetCurrentIpAddress();
            var stateProvinceIsoCode = _geoLookupService.LookupStateProvinceIsoCode(ipAddress);
            stateProvince = await _stateProvinceService.GetStateProvinceByTwoLetterIsoCodeAsync(stateProvinceIsoCode);
        }

        //we cannot detect stateProvince
        if (stateProvince == null)
            return false;

        //outside EU
        //if (!stateProvince.SubjectToVat)
        //    return false;

        //company (business) or consumer?
        var customerVatStatus = (VatNumberStatus)await _genericAttributeService.GetAttributeAsync<int>(customer, SiteGeekCustomerDefaults.VatNumberStatusIdAttribute);
        if (customerVatStatus == VatNumberStatus.Valid)
            return false;

        //consumer
        return true;
    }

    /// <summary>
    /// Gets a default tax address
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the address
    /// </returns>
    protected virtual async Task<Address> LoadDefaultTaxAddressAsync()
    {
        var addressId = _taxSettings.DefaultTaxAddressId;

        return await _addressService.GetAddressByIdAsync(addressId);
    }

    /// <summary>
    /// Gets or sets a pickup point address for tax calculation
    /// </summary>
    /// <param name="pickupPoint">Pickup point</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the address
    /// </returns>
    protected virtual async Task<Address> LoadPickupPointTaxAddressAsync(PickupPoint pickupPoint)
    {
        if (pickupPoint == null)
            throw new ArgumentNullException(nameof(pickupPoint));

        var stateProvince = await _stateProvinceService.GetStateProvinceByTwoLetterIsoCodeAsync(pickupPoint.StateProvinceCode);
        //var state = await _cityService.GetCityByAbbreviationAsync(pickupPoint.StateAbbreviation, stateProvince?.Id);

        return new Address
        {
            CityId = 0,
            County = pickupPoint.City,
            City = pickupPoint.City,
            Address1 = pickupPoint.Address,
            ZipPostalCode = pickupPoint.ZipPostalCode
        };
    }

    /// <summary>
    /// Prepare request to get tax rate
    /// </summary>
    /// <param name="product">Product</param>
    /// <param name="taxCategoryId">Tax category identifier</param>
    /// <param name="customer">Customer</param>
    /// <param name="price">Price</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the package for tax calculation
    /// </returns>
    protected virtual async Task<TaxRateRequest> PrepareTaxRateRequestAsync(Product product, int taxCategoryId, Customer customer, decimal price)
    {
        if (customer == null)
            throw new ArgumentNullException(nameof(customer));

        var taxRateRequest = new TaxRateRequest
        {
            Customer = customer,
            Product = product,
            Price = price,
            TaxCategoryId = taxCategoryId > 0 ? taxCategoryId : product?.TaxCategoryId ?? 0,
            CurrentStoreId = (await _storeContext.GetCurrentStoreAsync()).Id
        };

        var basedOn = _taxSettings.TaxBasedOn;

        //new EU VAT rules starting January 1st 2015
        //find more info at http://ec.europa.eu/taxation_customs/taxation/vat/how_vat_works/telecom/index_en.htm#new_rules
        var overriddenBasedOn =
            //EU VAT enabled?
            _taxSettings.EuVatEnabled &&
            //telecommunications, broadcasting and electronic services?
            product != null && product.IsTelecommunicationsOrBroadcastingOrElectronicServices &&
            //January 1st 2015 passed? Yes, not required anymore
            //DateTime.UtcNow > new DateTime(2015, 1, 1, 0, 0, 0, DateTimeKind.Utc) &&
            //Europe Union consumer?
            await IsEuConsumerAsync(customer);
        if (overriddenBasedOn)
        {
            //We must charge VAT in the EU stateProvince where the customer belongs (not where the business is based)
            basedOn = TaxBasedOn.BillingAddress;
        }

        //tax is based on pickup point address
        if (!overriddenBasedOn && _taxSettings.TaxBasedOnPickupPointAddress && _shippingSettings.AllowPickupInStore)
        {
            var pickupPoint = await _genericAttributeService.GetAttributeAsync<PickupPoint>(customer,
                SiteGeekCustomerDefaults.SelectedPickupPointAttribute, (await _storeContext.GetCurrentStoreAsync()).Id);
            if (pickupPoint != null)
            {
                taxRateRequest.Address = await LoadPickupPointTaxAddressAsync(pickupPoint);
                return taxRateRequest;
            }
        }

        if (basedOn == TaxBasedOn.BillingAddress && customer.BillingAddressId == null ||
            basedOn == TaxBasedOn.ShippingAddress && customer.ShippingAddressId == null)
            basedOn = TaxBasedOn.DefaultAddress;

        switch (basedOn)
        {
            case TaxBasedOn.BillingAddress:
                var billingAddress = await _customerService.GetCustomerBillingAddressAsync(customer);
                taxRateRequest.Address = billingAddress;
                break;
            case TaxBasedOn.ShippingAddress:
                var shippingAddress = await _customerService.GetCustomerShippingAddressAsync(customer);
                taxRateRequest.Address = shippingAddress;
                break;
            case TaxBasedOn.DefaultAddress:
            default:
                taxRateRequest.Address = await LoadDefaultTaxAddressAsync();
                break;
        }

        return taxRateRequest;
    }

    /// <summary>
    /// Calculated price
    /// </summary>
    /// <param name="price">Price</param>
    /// <param name="percent">Percent</param>
    /// <param name="increase">Increase</param>
    /// <returns>New price</returns>
    protected virtual decimal CalculatePrice(decimal price, decimal percent, bool increase)
    {
        if (percent == decimal.Zero)
            return price;

        decimal result;
        if (increase)
            result = price * (1 + percent / 100);
        else
            result = price - price / (100 + percent) * percent;

        return result;
    }

    /// <summary>
    /// Gets tax rate
    /// </summary>
    /// <param name="product">Product</param>
    /// <param name="taxCategoryId">Tax category identifier</param>
    /// <param name="customer">Customer</param>
    /// <param name="price">Price (taxable value)</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the calculated tax rate. A value indicating whether a request is taxable
    /// </returns>
    protected virtual async Task<(decimal taxRate, bool isTaxable)> GetTaxRateAsync(Product product, int taxCategoryId,
        Customer customer, decimal price)
    {
        //we force vat to 9. if no tax plugins available
        var taxRate = decimal.Zero;

        //active tax provider
        //var activeTaxProvider = await _taxPluginManager.LoadPrimaryPluginAsync(customer, (await _storeContext.GetCurrentStoreAsync()).Id);
        //if (activeTaxProvider == null)
        //    return (taxRate, true);

        ////tax request
        //var taxRateRequest = await PrepareTaxRateRequestAsync(product, taxCategoryId, customer, price);

        //var isTaxable = !await IsTaxExemptAsync(product, taxRateRequest.Customer);

        //tax exempt

        //make EU VAT exempt validation (the European Union Value Added Tax)
        //if (isTaxable &&
        //    _taxSettings.EuVatEnabled &&
        //    await IsVatExemptAsync(taxRateRequest.Address, taxRateRequest.Customer))
        //    //VAT is not chargeable
        //    isTaxable = false;

        ////get tax rate
        //var taxRateResult = await activeTaxProvider.GetTaxRateAsync(taxRateRequest);

        ////tax rate is calculated, now consumers can adjust it
        //await _eventPublisher.PublishAsync(new TaxRateCalculatedEvent(taxRateResult));

        //if (taxRateResult.Success)
        //{
        //    //ensure that tax is equal or greater than zero
        //    if (taxRateResult.TaxRate < decimal.Zero)
        //        taxRateResult.TaxRate = decimal.Zero;

        //    taxRate = taxRateResult.TaxRate;
        //}
        //else if (_taxSettings.LogErrors)
        //    foreach (var error in taxRateResult.Errors)
        //        await _logger.ErrorAsync($"No - {error}", null, customer);

        return (10m, false);
    }

    /// <summary>
    /// Gets VAT Number status
    /// </summary>
    /// <param name="twoLetterIsoCode">Two letter ISO code of a stateProvince</param>
    /// <param name="vatNumber">VAT number</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the vAT Number status. Name (if received). Address (if received)
    /// </returns>
    protected virtual async Task<(VatNumberStatus vatNumberStatus, string name, string address)> GetVatNumberStatusAsync(string twoLetterIsoCode, string vatNumber)
    {
        var name = string.Empty;
        var address = string.Empty;

        if (string.IsNullOrEmpty(twoLetterIsoCode))
            return (VatNumberStatus.Empty, name, address);

        if (string.IsNullOrEmpty(vatNumber))
            return (VatNumberStatus.Empty, name, address);

        if (_taxSettings.EuVatAssumeValid)
            return (VatNumberStatus.Valid, name, address);

        if (!_taxSettings.EuVatUseWebService)
            return (VatNumberStatus.Unknown, name, address);

        var rez = await DoVatCheckAsync(twoLetterIsoCode, vatNumber);

        return (rez.vatNumberStatus, rez.name, rez.address);
    }

    /// <summary>
    /// Performs a basic check of a VAT number for validity
    /// </summary>
    /// <param name="twoLetterIsoCode">Two letters ISO code of a stateProvince</param>
    /// <param name="vatNumber">VAT number</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the vAT number status. Company name. Address. Exception
    /// </returns>
    protected virtual async Task<(VatNumberStatus vatNumberStatus, string name, string address, Exception exception)> DoVatCheckAsync(string twoLetterIsoCode, string vatNumber)
    {
        //if (vatNumber == null)
        //    vatNumber = string.Empty;
        //vatNumber = vatNumber.Trim().Replace(" ", string.Empty);

        //if (twoLetterIsoCode == null)
        //    twoLetterIsoCode = string.Empty;
        //if (!string.IsNullOrEmpty(twoLetterIsoCode))
        //    //The service returns INVALID_INPUT for stateProvince codes that are not uppercase.
        //    twoLetterIsoCode = twoLetterIsoCode.ToUpper();

        //string name;
        //string address;

        //try
        //{
        //    //var s = new EuropaCheckVatService.checkVatPortTypeClient();
        //    //var result = await s.checkVatAsync(new EuropaCheckVatService.checkVatRequest
        //    //{
        //    //    vatNumber = vatNumber,
        //    //    stateProvinceCode = twoLetterIsoCode
        //    //});

        //    var valid = result.valid;
        //    name = result.name;
        //    address = result.address;

        //    return (valid ? VatNumberStatus.Valid : VatNumberStatus.Invalid, name, address, null);
        //}
        //catch (Exception ex)
        //{
        //    name = address = string.Empty;
        //    var exception = ex;

        //    return (VatNumberStatus.Unknown, name, address, exception);
        //}
        return new ValueTuple<VatNumberStatus, string, string, Exception>();
    }

    /// <summary>
    /// Gets a value indicating whether a product is tax exempt
    /// </summary>
    /// <param name="product">Product</param>
    /// <param name="customer">Customer</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains a value indicating whether a product is tax exempt
    /// </returns>
    protected virtual async Task<bool> IsTaxExemptAsync(Product product, Customer customer)
    {
        if (customer != null)
        {
            if (customer.IsTaxExempt)
                return true;

            if ((await _customerService.GetCustomerRolesAsync(customer)).Any(cr => cr.TaxExempt))
                return true;
        }

        if (product == null)
            return false;

        if (product.IsTaxExempt)
            return true;

        return false;
    }

    /// <summary>
    /// Gets a value indicating whether EU VAT exempt (the European Union Value Added Tax)
    /// </summary>
    /// <param name="address">Address</param>
    /// <param name="customer">Customer</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    protected virtual async Task<bool> IsVatExemptAsync(Address address, Customer customer)
    {
        if (!_taxSettings.EuVatEnabled)
            return false;

        if (customer == null || address == null)
            return false;

        var stateProvince = await _stateProvinceService.GetStateProvinceByIdAsync(address.CityId ?? 0);
        if (stateProvince == null)
            return false;

        //if (!stateProvince.SubjectToVat)
        //    // VAT not chargeable if shipping outside VAT zone
        //    return true;

        // VAT not chargeable if address, customer and config meet our VAT exemption requirements:
        // returns true if this customer is VAT exempt because they are shipping within the EU but outside our shop stateProvince, they have supplied a validated VAT number, and the shop is configured to allow VAT exemption
        var customerVatStatus = (VatNumberStatus)await _genericAttributeService.GetAttributeAsync<int>(customer, SiteGeekCustomerDefaults.VatNumberStatusIdAttribute);

        return stateProvince.Id != _taxSettings.EuVatShopStateProvinceId &&
               customerVatStatus == VatNumberStatus.Valid &&
               _taxSettings.EuVatAllowVatExemption;
    }

    #endregion

    #region Methods

    #region Product price

    /// <summary>
    /// Gets price
    /// </summary>
    /// <param name="product">Product</param>
    /// <param name="price">Price</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the price. Tax rate
    /// </returns>
    public virtual async Task<(decimal price, decimal taxRate)> GetProductPriceAsync(Product product, decimal price)
    {
        var customer = await _workContext.GetCurrentCustomerAsync();

        return await GetProductPriceAsync(product, price, customer);
    }

    /// <summary>
    /// Gets price
    /// </summary>
    /// <param name="product">Product</param>
    /// <param name="price">Price</param>
    /// <param name="customer">Customer</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the price. Tax rate
    /// </returns>
    public virtual async Task<(decimal price, decimal taxRate)> GetProductPriceAsync(Product product, decimal price,
        Customer customer)
    {
        var includingTax = await _workContext.GetTaxDisplayTypeAsync() == TaxDisplayType.IncludingTax;
        return await GetProductPriceAsync(product, price, includingTax, customer);
    }

    /// <summary>
    /// Gets price
    /// </summary>
    /// <param name="product">Product</param>
    /// <param name="price">Price</param>
    /// <param name="includingTax">A value indicating whether calculated price should include tax</param>
    /// <param name="customer">Customer</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the price. Tax rate
    /// </returns>
    public virtual async Task<(decimal price, decimal taxRate)> GetProductPriceAsync(Product product, decimal price,
        bool includingTax, Customer customer)
    {
        var priceIncludesTax = _taxSettings.PricesIncludeTax;
        var taxCategoryId = 0;
        return await GetProductPriceAsync(product, taxCategoryId, price, includingTax, customer, priceIncludesTax);
    }

    /// <summary>
    /// Gets price
    /// </summary>
    /// <param name="product">Product</param>
    /// <param name="taxCategoryId">Tax category identifier</param>
    /// <param name="price">Price</param>
    /// <param name="includingTax">A value indicating whether calculated price should include tax</param>
    /// <param name="customer">Customer</param>
    /// <param name="priceIncludesTax">A value indicating whether price already includes tax</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the price. Tax rate
    /// </returns>
    public virtual async Task<(decimal price, decimal taxRate)> GetProductPriceAsync(Product product, int taxCategoryId,
        decimal price, bool includingTax, Customer customer,
        bool priceIncludesTax)
    {
        //var productAttributes = await _productAttributeService.GetAllProductAttributeCombinationsAsync(product.Id);
        //if (productAttributes.Any())
        //{
        //    price = productAttributes.Where(c => c.OverriddenPrice > 0 && c.StockQuantity > 0).Min(c => c.OverriddenPrice).GetValueOrDefault();
        //}

        var taxRate = decimal.Zero;

        //no need to calculate tax rate if passed "price" is 0
        if (price == decimal.Zero)
            return (price, taxRate);

        bool isTaxable;

        (taxRate, isTaxable) = await GetTaxRateAsync(product, taxCategoryId, customer, price);

        if (priceIncludesTax)
        {
            //"price" already includes tax
            if (includingTax)
            {
                //we should calculate price WITH tax
                if (!isTaxable)
                {
                    //but our request is not taxable
                    //hence we should calculate price WITHOUT tax
                    price = CalculatePrice(price, taxRate, false);
                }
            }
            else
            {
                //we should calculate price WITHOUT tax
                price = CalculatePrice(price, taxRate, false);
            }
        }
        else
        {
            //"price" doesn't include tax
            if (includingTax)
            {
                //we should calculate price WITH tax
                //do it only when price is taxable
                if (isTaxable)
                {
                    price = CalculatePrice(price, taxRate, true);
                }
            }
        }

        if (!isTaxable)
        {
            //we return 0% tax rate in case a request is not taxable
            taxRate = decimal.Zero;
        }

        //allowed to support negative price adjustments
        //if (price < decimal.Zero)
        //    price = decimal.Zero;

        return (price, taxRate);
    }

    #endregion

    #region Shipping price

    /// <summary>
    /// Gets shipping price
    /// </summary>
    /// <param name="price">Price</param>
    /// <param name="customer">Customer</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the price. Tax rate
    /// </returns>
    public virtual async Task<(decimal price, decimal taxRate)> GetShippingPriceAsync(decimal price, Customer customer)
    {
        var includingTax = await _workContext.GetTaxDisplayTypeAsync() == TaxDisplayType.IncludingTax;

        return await GetShippingPriceAsync(price, includingTax, customer);
    }

    /// <summary>
    /// Gets shipping price
    /// </summary>
    /// <param name="price">Price</param>
    /// <param name="includingTax">A value indicating whether calculated price should include tax</param>
    /// <param name="customer">Customer</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the price. Tax rate
    /// </returns>
    public virtual async Task<(decimal price, decimal taxRate)> GetShippingPriceAsync(decimal price, bool includingTax, Customer customer)
    {
        var taxRate = decimal.Zero;

        if (!_taxSettings.ShippingIsTaxable)
        {
            return (price, taxRate);
        }

        var taxClassId = _taxSettings.ShippingTaxClassId;
        var priceIncludesTax = _taxSettings.ShippingPriceIncludesTax;

        return await GetProductPriceAsync(null, taxClassId, price, includingTax, customer, priceIncludesTax);
    }

    #endregion

    #region Payment additional fee

    /// <summary>
    /// Gets payment method additional handling fee
    /// </summary>
    /// <param name="price">Price</param>
    /// <param name="customer">Customer</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the price. Tax rate
    /// </returns>
    public virtual async Task<(decimal price, decimal taxRate)> GetPaymentMethodAdditionalFeeAsync(decimal price, Customer customer)
    {
        var includingTax = await _workContext.GetTaxDisplayTypeAsync() == TaxDisplayType.IncludingTax;

        return await GetPaymentMethodAdditionalFeeAsync(price, includingTax, customer);
    }

    /// <summary>
    /// Gets payment method additional handling fee
    /// </summary>
    /// <param name="price">Price</param>
    /// <param name="includingTax">A value indicating whether calculated price should include tax</param>
    /// <param name="customer">Customer</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the price. Tax rate
    /// </returns>
    public virtual async Task<(decimal price, decimal taxRate)> GetPaymentMethodAdditionalFeeAsync(decimal price, bool includingTax, Customer customer)
    {
        var taxRate = decimal.Zero;

        if (!_taxSettings.PaymentMethodAdditionalFeeIsTaxable)
        {
            return (price, taxRate);
        }

        var taxClassId = _taxSettings.PaymentMethodAdditionalFeeTaxClassId;
        var priceIncludesTax = _taxSettings.PaymentMethodAdditionalFeeIncludesTax;
        return await GetProductPriceAsync(null, taxClassId, price, includingTax, customer, priceIncludesTax);
    }

    #endregion

    #region Checkout attribute price

    /// <summary>
    /// Gets checkout attribute value price
    /// </summary>
    /// <param name="ca">Checkout attribute</param>
    /// <param name="cav">Checkout attribute value</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the price. Tax rate
    /// </returns>
    public virtual async Task<(decimal price, decimal taxRate)> GetCheckoutAttributePriceAsync(CheckoutAttribute ca, CheckoutAttributeValue cav)
    {
        var customer = await _workContext.GetCurrentCustomerAsync();

        return await GetCheckoutAttributePriceAsync(ca, cav, customer);
    }

    /// <summary>
    /// Gets checkout attribute value price
    /// </summary>
    /// <param name="ca">Checkout attribute</param>
    /// <param name="cav">Checkout attribute value</param>
    /// <param name="customer">Customer</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the price. Tax rate
    /// </returns>
    public virtual async Task<(decimal price, decimal taxRate)> GetCheckoutAttributePriceAsync(CheckoutAttribute ca, CheckoutAttributeValue cav, Customer customer)
    {
        var includingTax = await _workContext.GetTaxDisplayTypeAsync() == TaxDisplayType.IncludingTax;

        return await GetCheckoutAttributePriceAsync(ca, cav, includingTax, customer);
    }

    /// <summary>
    /// Gets checkout attribute value price
    /// </summary>
    /// <param name="ca">Checkout attribute</param>
    /// <param name="cav">Checkout attribute value</param>
    /// <param name="includingTax">A value indicating whether calculated price should include tax</param>
    /// <param name="customer">Customer</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the price. Tax rate
    /// </returns>
    public virtual async Task<(decimal price, decimal taxRate)> GetCheckoutAttributePriceAsync(CheckoutAttribute ca, CheckoutAttributeValue cav,
        bool includingTax, Customer customer)
    {
        if (cav == null)
            throw new ArgumentNullException(nameof(cav));

        var taxRate = decimal.Zero;

        var price = cav.PriceAdjustment;
        if (ca.IsTaxExempt)
            return (price, taxRate);

        var priceIncludesTax = _taxSettings.PricesIncludeTax;
        var taxClassId = ca.TaxCategoryId;

        return await GetProductPriceAsync(null, taxClassId, price, includingTax, customer, priceIncludesTax);
    }

    #endregion

    #region VAT

    /// <summary>
    /// Gets VAT Number status
    /// </summary>
    /// <param name="fullVatNumber">Two letter ISO code of a stateProvince and VAT number (e.g. GB 111 1111 111)</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the vAT Number status. Name (if received). Address (if received)
    /// </returns>
    public virtual async Task<(VatNumberStatus vatNumberStatus, string name, string address)> GetVatNumberStatusAsync(string fullVatNumber)
    {
        var name = string.Empty;
        var address = string.Empty;

        if (string.IsNullOrWhiteSpace(fullVatNumber))
            return (VatNumberStatus.Empty, name, address);
        fullVatNumber = fullVatNumber.Trim();

        //GB 111 1111 111 or GB 1111111111
        //more advanced regex - http://codeigniter.com/wiki/European_Vat_Checker
        var r = new Regex(@"^(\w{2})(.*)");
        var match = r.Match(fullVatNumber);
        if (!match.Success)
            return (VatNumberStatus.Invalid, name, address);

        var twoLetterIsoCode = match.Groups[1].Value;
        var vatNumber = match.Groups[2].Value;

        return await GetVatNumberStatusAsync(twoLetterIsoCode, vatNumber);
    }

    #endregion

    #region Tax total

    /// <summary>
    /// Get tax total for the passed shopping cart
    /// </summary>
    /// <param name="cart">Shopping cart</param>
    /// <param name="usePaymentMethodAdditionalFee">A value indicating whether we should use payment method additional fee when calculating tax</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    public virtual async Task<TaxTotalResult> GetTaxTotalAsync(IList<ShoppingCartItem> cart, bool usePaymentMethodAdditionalFee = true)
    {
        //var customer = await _customerService.GetShoppingCartCustomerAsync(cart);
        //var activeTaxProvider = await _taxPluginManager.LoadPrimaryPluginAsync(customer, (await _storeContext.GetCurrentStoreAsync()).Id);
        //if (activeTaxProvider == null)
        //    return null;

        ////get result by using primary tax provider
        //var taxTotalRequest = new TaxTotalRequest
        //{
        //    ShoppingCart = cart,
        //    Customer = customer,
        //    StoreId = (await _storeContext.GetCurrentStoreAsync()).Id,
        //    UsePaymentMethodAdditionalFee = usePaymentMethodAdditionalFee
        //};
        //var taxTotalResult = await activeTaxProvider.GetTaxTotalAsync(taxTotalRequest);

        ////tax total is calculated, now consumers can adjust it
        //await _eventPublisher.PublishAsync(new TaxTotalCalculatedEvent(taxTotalRequest, taxTotalResult));

        ////error logging
        //if (taxTotalResult != null && !taxTotalResult.Success && _taxSettings.LogErrors)
        //{
        //    foreach (var error in taxTotalResult.Errors)
        //    {
        //        await _logger.ErrorAsync($"{activeTaxProvider.PluginDescriptor.FriendlyName} - {error}", null, customer);
        //    }
        //}

        //return taxTotalResult;
        return new TaxTotalResult();
    }

    #endregion

    #endregion
}