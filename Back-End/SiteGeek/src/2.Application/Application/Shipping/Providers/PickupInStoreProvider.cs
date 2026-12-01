using Application.Shipping.Responses;
using Application.StorePickupPoints;
using Domain.Entities.Common;
using Domain.Entities.Shipping;

namespace Application.Shipping.Providers
{
    public class PickupInStoreProvider : IPickupPointProvider
    {
        private readonly IStorePickupPointService _storePickupPointService;
        // Add other dependencies as needed (e.g., address service)

        public PickupInStoreProvider(IStorePickupPointService storePickupPointService)
        {
            _storePickupPointService = storePickupPointService;
        }

        public IShipmentTracker ShipmentTracker => null;

        public string SystemName => "Pickup in store";

        public string DisplayName => "Pickup in store";

        public async Task<GetPickupPointsResponse> GetPickupPointsAsync(Address address)
        {
            var result = new GetPickupPointsResponse();
            // For demo, fetch all pickup points for the store (address.StoreId if available)
            var storeId = 0; // TODO: get from address if needed
            var points = await _storePickupPointService.GetAllStorePickupPointsAsync(storeId);
            foreach (var point in points)
            {
                // Map StorePickupPoint to PickupPoint
                result.PickupPoints.Add(new PickupPoint
                {
                    Id = point.Id,
                    Name = point.Name,
                    Description = point.Description,
                    Address = "", // TODO: fetch address if needed
                    City = "", // TODO: fetch city if needed
                    StateProvince = "",
                    StateAbbreviation = "",
                    StateProvinceCode = "",
                    ZipPostalCode = "",
                    OpeningHours = point.OpeningHours,
                    PickupFee = point.PickupFee,
                    DisplayOrder = point.DisplayOrder,
                    ProviderSystemName = "Pickup.PickupInStore",
                    Latitude = point.Latitude,
                    Longitude = point.Longitude,
                    TransitDays = point.TransitDays,
                    CityId = null
                });
            }
            if (!result.PickupPoints.Any())
                result.AddError("No pickup points are available");
            return result;
        }
    }
}