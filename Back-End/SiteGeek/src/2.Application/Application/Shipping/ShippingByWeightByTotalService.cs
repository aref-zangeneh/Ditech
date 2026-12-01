using Domain.Entities.Shipping;
using Domain.Interfaces.Infrastructure;
using Domain.Interfaces.Persistence;
using SharedKernel;
using SharedKernel.Caching;

namespace Application.Shipping
{
    /// <summary>
    /// Represents service shipping by weight service implementation
    /// </summary>
    public partial class ShippingByWeightByTotalService : IShippingByWeightByTotalService
    {
        #region Constants

        private readonly CacheKey _shippingByWeightByTotalAllKey = new CacheKey("SiteGeek.shippingbyweightbytotal.all", SHIPPINGBYWEIGHTBYTOTAL_PATTERN_KEY);
        private const string SHIPPINGBYWEIGHTBYTOTAL_PATTERN_KEY = "SiteGeek.shippingbyweightbytotal.";

        #endregion

        #region Fields

        private readonly IRepository<ShippingByWeightByTotalRecord> _sbwtRepository;
        private readonly IStaticCacheManager _staticCacheManager;

        #endregion

        #region Ctor

        public ShippingByWeightByTotalService(IRepository<ShippingByWeightByTotalRecord> sbwtRepository,
            IStaticCacheManager staticCacheManager)
        {
            _sbwtRepository = sbwtRepository;
            _staticCacheManager = staticCacheManager;
        }

        #endregion

        #region Methods

        public virtual async Task<IPagedList<ShippingByWeightByTotalRecord>> GetAllAsync(int pageIndex = 0, int pageSize = int.MaxValue)
        {
            var rez = await _sbwtRepository.GetAllAsync(query =>
            {
                return from sbw in query
                       orderby sbw.StoreId, sbw.CityId, sbw.CityId, sbw.Zip, sbw.ShippingMethodId,
                           sbw.WeightFrom, sbw.OrderSubtotalFrom
                       select sbw;
            }, cache => cache.PrepareKeyForShortTermCache(_shippingByWeightByTotalAllKey));

            var records = new PagedList<ShippingByWeightByTotalRecord>(rez, pageIndex, pageSize);

            return records;
        }

        public virtual async Task<IPagedList<ShippingByWeightByTotalRecord>> FindRecordsAsync(int shippingMethodId, int storeId, int warehouseId,
            int stateProvinceId, int cityId, int zoneId, string zip, decimal? weight, decimal? orderSubtotal, int pageIndex, int pageSize)
        {
            zip = zip?.Trim() ?? string.Empty;

            var existingRates = (await GetAllAsync())
                .Where(sbw =>
                (sbw.ShippingMethodId == shippingMethodId || shippingMethodId == 0)
                && (!weight.HasValue || weight >= sbw.WeightFrom && weight <= sbw.WeightTo))
                .ToList();

            var matchedBySubtotal = !orderSubtotal.HasValue ? existingRates :
                existingRates.Where(sbw => orderSubtotal >= sbw.OrderSubtotalFrom && orderSubtotal <= sbw.OrderSubtotalTo);

            var matchedByStore = storeId == 0
                ? matchedBySubtotal
                : matchedBySubtotal.Where(r => r.StoreId == storeId || r.StoreId == 0);

            var matchedByWarehouse = warehouseId == 0
                ? matchedByStore
                : matchedByStore.Where(r => r.WarehouseId == warehouseId || r.WarehouseId == 0);

            var matchedByStateProvince = stateProvinceId == 0
                ? matchedByWarehouse
                : matchedByWarehouse.Where(r => r.StateProvinceId == stateProvinceId || r.StateProvinceId == 0);

            var matchedByCity = cityId == 0
                ? matchedByStateProvince
                : matchedByStateProvince.Where(r => r.CityId == cityId || r.CityId == 0);

            var matchedByZone = zoneId == 0
                ? matchedByCity
                : matchedByCity.Where(r => r.ZoneId == zoneId || r.ZoneId == 0);

            var matchedByZip = string.IsNullOrEmpty(zip)
                ? matchedByZone
                : matchedByZone.Where(r => string.IsNullOrEmpty(r.Zip) || r.Zip.Equals(zip, StringComparison.InvariantCultureIgnoreCase));

            var foundRecords = matchedByZip.OrderBy(r => r.StoreId == 0).ThenBy(r => r.WarehouseId == 0)
                .ThenBy(r => r.StateProvinceId == 0).ThenBy(r => r.CityId == 0).ThenBy(r => r.ZoneId == 0)
                .ThenBy(r => string.IsNullOrEmpty(r.Zip));

            var records = new PagedList<ShippingByWeightByTotalRecord>(foundRecords.ToList(), pageIndex, pageSize);

            return records;
        }

        public virtual async Task<ShippingByWeightByTotalRecord> FindRecordsAsync(int shippingMethodId, int storeId, int warehouseId,
            int stateProvinceId, int cityId, int zoneId, string zip, decimal weight, decimal orderSubtotal)
        {
            var foundRecords = await FindRecordsAsync(shippingMethodId, storeId, warehouseId, stateProvinceId, cityId, zoneId, zip, weight, orderSubtotal, 0, int.MaxValue);

            return foundRecords.FirstOrDefault();
        }

        public virtual async Task<ShippingByWeightByTotalRecord> GetByIdAsync(int shippingByWeightRecordId)
        {
            return await _sbwtRepository.GetByIdAsync(shippingByWeightRecordId);
        }

        public virtual async Task InsertShippingByWeightRecordAsync(ShippingByWeightByTotalRecord shippingByWeightRecord)
        {
            await _sbwtRepository.InsertAsync(shippingByWeightRecord, false);
            await _staticCacheManager.RemoveByPrefixAsync(SHIPPINGBYWEIGHTBYTOTAL_PATTERN_KEY);
        }

        public virtual async Task UpdateShippingByWeightRecordAsync(ShippingByWeightByTotalRecord shippingByWeightRecord)
        {
            await _sbwtRepository.UpdateAsync(shippingByWeightRecord, false);
            await _staticCacheManager.RemoveByPrefixAsync(SHIPPINGBYWEIGHTBYTOTAL_PATTERN_KEY);
        }

        public virtual async Task DeleteShippingByWeightRecordAsync(ShippingByWeightByTotalRecord shippingByWeightRecord)
        {
            await _sbwtRepository.DeleteAsync(shippingByWeightRecord, false);
            await _staticCacheManager.RemoveByPrefixAsync(SHIPPINGBYWEIGHTBYTOTAL_PATTERN_KEY);
        }

        #endregion
    }
}