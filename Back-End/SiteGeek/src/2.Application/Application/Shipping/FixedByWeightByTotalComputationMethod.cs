using Application.Configuration;
using Application.Localization.Interfaces;
using Application.Orders.Interfaces;
using Application.Shipping.Requests;
using Application.Shipping.Responses;
using Domain;
using Domain.Entities.Shipping;
using SharedKernel.Defaults;
using SharedKernel.Extensions.Data;
using SharedKernel.Settings.Shipping;

namespace Application.Shipping;

/// <summary>
/// Fixed rate or by weight shipping computation method 
/// </summary>
public class FixedByWeightByTotalComputationMethod : IShippingRateComputationMethod
{
    #region Fields
    public string SystemName => "Shipping.FixedByWeightByTotal";
    public string DisplayName => "Fixed or By Weight Shipping";

    private readonly FixedByWeightByTotalSettings _fixedByWeightByTotalSettings;
    private readonly ILocalizationService _localizationService;
    private readonly Func<IShoppingCartService> _shoppingCartServiceFactory; // Lazy resolution
    private readonly ISettingService _settingService;
    private readonly IShippingByWeightByTotalService _shippingByWeightByTotalService;
    private readonly Func<IShippingService> _shippingServiceFactory; // lazy factory
    private readonly IStoreContext _storeContext;
    private readonly IWebHelper _webHelper;

    #endregion

    #region Ctor

    public FixedByWeightByTotalComputationMethod(FixedByWeightByTotalSettings fixedByWeightByTotalSettings,
        ILocalizationService localizationService,
        Func<IShoppingCartService> shoppingCartServiceFactory,
        ISettingService settingService,
        IShippingByWeightByTotalService shippingByWeightByTotalService,
        Func<IShippingService> shippingServiceFactory,
        IStoreContext storeContext,
        IWebHelper webHelper)
    {
        _fixedByWeightByTotalSettings = fixedByWeightByTotalSettings;
        _localizationService = localizationService;
        _shoppingCartServiceFactory = shoppingCartServiceFactory;
        _settingService = settingService;
        _shippingByWeightByTotalService = shippingByWeightByTotalService;
        _shippingServiceFactory = shippingServiceFactory;
        _storeContext = storeContext;
        _webHelper = webHelper;
    }

    #endregion

    #region Utilities

    /// <summary>
    /// Get fixed rate
    /// </summary>
    /// <param name="shippingMethodId">Shipping method ID</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the rate
    /// </returns>
    private async Task<decimal> GetRateAsync(int shippingMethodId)
    {
        return await _settingService.GetSettingByKeyAsync<decimal>(string.Format(FixedByWeightByTotalDefaults.FixedRateSettingsKey, shippingMethodId));
    }

    /// <summary>
    /// Gets the transit days
    /// </summary>
    /// <param name="shippingMethodId">Shipping method ID</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the ransit days
    /// </returns>
    private async Task<int?> GetTransitDaysAsync(int shippingMethodId)
    {
        return await _settingService.GetSettingByKeyAsync<int?>(string.Format(FixedByWeightByTotalDefaults.TransitDaysSettingsKey, shippingMethodId));
    }

    /// <summary>
    /// Get rate by weight and by total
    /// </summary>
    /// <param name="shippingByWeightByTotalRecord">Shipping by weight/by total record</param>
    /// <param name="subTotal">Subtotal</param>
    /// <param name="weight">Weight</param>
    /// <returns>Rate</returns>
    private decimal GetRate(ShippingByWeightByTotalRecord shippingByWeightByTotalRecord, decimal subTotal, decimal weight)
    {
        //additional fixed cost
        var shippingTotal = shippingByWeightByTotalRecord.AdditionalFixedCost;

        //charge amount per weight unit
        if (shippingByWeightByTotalRecord.RatePerWeightUnit > decimal.Zero)
        {
            var weightRate = Math.Max(weight - shippingByWeightByTotalRecord.LowerWeightLimit, decimal.Zero);
            shippingTotal += shippingByWeightByTotalRecord.RatePerWeightUnit * weightRate;
        }

        //percentage rate of subtotal
        if (shippingByWeightByTotalRecord.PercentageRateOfSubtotal > decimal.Zero)
        {
            shippingTotal += Math.Round((decimal)((((float)subTotal) * ((float)shippingByWeightByTotalRecord.PercentageRateOfSubtotal)) / 100f), 2);
        }

        return Math.Max(shippingTotal, decimal.Zero);
    }

    #endregion

    #region Methods

    /// <summary>
    ///  Gets available shipping options
    /// </summary>
    /// <param name="getShippingOptionRequest">A request for getting shipping options</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the represents a response of getting shipping rate options
    /// </returns>
    public async Task<GetShippingOptionResponse> GetShippingOptionsAsync(GetShippingOptionRequest getShippingOptionRequest)
    {
        if (getShippingOptionRequest == null)
            throw new ArgumentNullException(nameof(getShippingOptionRequest));

        var response = new GetShippingOptionResponse();

        if (getShippingOptionRequest.Items == null || !getShippingOptionRequest.Items.Any())
        {
            response.AddError("No shipment items");
            return response;
        }

        //choose the shipping rate calculation method
        if (_fixedByWeightByTotalSettings.ShippingByWeightByTotalEnabled)
        {
            //shipping rate calculation by products weight

            if (getShippingOptionRequest.ShippingAddress == null)
            {
                response.AddError("Shipping address is not set");
                return response;
            }

            var storeId = getShippingOptionRequest.StoreId != 0 ? getShippingOptionRequest.StoreId : (await _storeContext.GetCurrentStoreAsync()).Id;
            var stateProvinceId = getShippingOptionRequest.ShippingAddress.StateProvinceId ?? 0;
            var cityId = getShippingOptionRequest.ShippingAddress.CityId ?? 0;
            var zoneId = getShippingOptionRequest.ShippingAddress.ZoneId ?? 0;
            var warehouseId = getShippingOptionRequest.WarehouseFrom?.Id ?? 0;
            var zip = getShippingOptionRequest.ShippingAddress.ZipPostalCode;

            var shoppingCartService = _shoppingCartServiceFactory();
            var shippingService = _shippingServiceFactory();

            //get subtotal of shipped items
            var subTotal = decimal.Zero;
            foreach (var packageItem in getShippingOptionRequest.Items)
            {
                if (await shippingService.IsFreeShippingAsync(packageItem.ShoppingCartItem))
                    continue;

                subTotal += (await shoppingCartService.GetSubTotalAsync(packageItem.ShoppingCartItem, true)).subTotal;
            }

            //get weight of shipped items (excluding items with free shipping)
            var weight = await shippingService.GetTotalWeightAsync(getShippingOptionRequest, ignoreFreeShippedItems: true);

            var shippingByWeightByTotalRecords = new List<ShippingByWeightByTotalRecord>();
            var shippingMethods = await shippingService.GetAllShippingMethodsAsync(stateProvinceId);

            foreach (var shippingMethod in shippingMethods)
            {
                var shippingByWeightByTotalRecord = await _shippingByWeightByTotalService.FindRecordsAsync(
                        shippingMethod.Id, storeId, warehouseId, stateProvinceId, cityId, zoneId, zip, weight, subTotal);
                if (shippingByWeightByTotalRecord != null)
                    shippingByWeightByTotalRecords.Add(shippingByWeightByTotalRecord);
            }

            if (_fixedByWeightByTotalSettings.LimitMethodsToCreated)
                if (zoneId > 0)
                    if (shippingByWeightByTotalRecords
                        .Any(x => x.ZoneId == zoneId))
                    {
                        shippingByWeightByTotalRecords =
                            await shippingByWeightByTotalRecords
                            .Where(x => x.ZoneId == zoneId)
                            .ToListAsync();
                    }

            foreach (var shippingByWeightByTotalRecord in shippingByWeightByTotalRecords)
            {
                int? transitDays = null;
                var rate = decimal.Zero;
                if (shippingByWeightByTotalRecord == null)
                {
                    if (_fixedByWeightByTotalSettings.LimitMethodsToCreated)
                        continue;
                }
                else
                {
                    rate = GetRate(shippingByWeightByTotalRecord, subTotal, weight);
                    transitDays = shippingByWeightByTotalRecord.TransitDays;
                }

                response.ShippingOptions.Add(new ShippingOption
                {
                    Name = await _localizationService.GetLocalizedAsync
                    (
                        shippingMethods.FirstOrDefault
                        (x => x.Id == shippingByWeightByTotalRecord.ShippingMethodId
                        ), x => x.Name),

                    Description = await _localizationService.GetLocalizedAsync
                    (shippingMethods.FirstOrDefault
                    (x => x.Id == shippingByWeightByTotalRecord.ShippingMethodId)
                    , x => x.Description),

                    Rate = rate,
                    TransitDays = transitDays
                });
            }
        }
        else
        {
            var shippingService = _shippingServiceFactory();

            //shipping rate calculation by fixed rate
            var restrictByStateProvinceId = getShippingOptionRequest.ShippingAddress?.CityId;
            response.ShippingOptions = await (await shippingService.GetAllShippingMethodsAsync(restrictByStateProvinceId)).SelectAwait(async shippingMethod => new ShippingOption
            {
                Name = await _localizationService.GetLocalizedAsync(shippingMethod, x => x.Name),
                Description = await _localizationService.GetLocalizedAsync(shippingMethod, x => x.Description),
                Rate = await GetRateAsync(shippingMethod.Id),
                TransitDays = await GetTransitDaysAsync(shippingMethod.Id)
            }).ToListAsync();
        }

        return response;
    }

    /// <summary>
    /// Gets fixed shipping rate (if shipping rate computation method allows it and the rate can be calculated before checkout).
    /// </summary>
    /// <param name="getShippingOptionRequest">A request for getting shipping options</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the fixed shipping rate; or null in case there's no fixed shipping rate
    /// </returns>
    public async Task<decimal?> GetFixedRateAsync(GetShippingOptionRequest getShippingOptionRequest)
    {
        if (getShippingOptionRequest == null)
            throw new ArgumentNullException(nameof(getShippingOptionRequest));

        //if the "shipping calculation by weight" method is selected, the fixed rate isn't calculated
        if (_fixedByWeightByTotalSettings.ShippingByWeightByTotalEnabled)
            return null;

        var shippingService = _shippingServiceFactory();

        var restrictByStateProvinceId = getShippingOptionRequest.ShippingAddress?.CityId;
        var rates = await (await shippingService.GetAllShippingMethodsAsync(restrictByStateProvinceId))
            .SelectAwait(async shippingMethod => await GetRateAsync(shippingMethod.Id)).Distinct().ToListAsync();

        //return default rate if all of them equal
        if (rates.Count == 1)
            return rates.FirstOrDefault();

        return null;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets a shipment tracker
    /// </summary>
    /// <remarks>
    /// uncomment a line below to return a general shipment tracker (finds an appropriate tracker by tracking number)
    /// return new GeneralShipmentTracker(EngineContext.Current.Resolve<ITypeFinder>());
    /// </remarks>
    public IShipmentTracker ShipmentTracker => null;

    #endregion
}