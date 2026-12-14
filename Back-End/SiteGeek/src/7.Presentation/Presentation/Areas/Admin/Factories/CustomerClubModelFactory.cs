using Application.Catalog.Interfaces;
using Application.Configuration;
using Application.Customers.Interfaces;
using Application.Discounts.Interfaces;
using Application.Helpers;
using Application.Media.Interfaces;
using Application.Shipping;
using Domain.Entities.Discounts;
using Framework.Models.Extensions;
using Presentation.Areas.Admin.Infrastructure.Mapper.Extensions;
using Presentation.Areas.Admin.Models.CustomerClub;
using SharedKernel.Extensions.Data;
using SharedKernel.Helpers;

namespace Presentation.Areas.Admin.Factories
{
    /// <summary>
    /// Represents the customer model factory implementation
    /// </summary>
    public partial class CustomerClubModelFactory : ICustomerClubModelFactory
    {
        #region Fields

        private readonly IProductService _productService;
        private readonly ICustomerService _customerService;
        private readonly IShippingService _shippingService;
        private readonly ICustomerClubService _customerClubService;
        private readonly IDateTimeHelper _dateTimeHelper;
        private readonly IBaseAdminModelFactory _baseAdminModelFactory;
        private readonly IPictureService _pictureService;
        private readonly ISettingService _settingService;

        #endregion

        #region Ctor

        public CustomerClubModelFactory(IProductService productService,
            ICustomerService customerService,
            IShippingService shippingService,
            ICustomerClubService customerClubService,
            IDateTimeHelper dateTimeHelper,
            IBaseAdminModelFactory baseAdminModelFactory,
            IPictureService pictureService,
            ISettingService settingService)
        {
            _productService = productService;
            _customerService = customerService;
            _shippingService = shippingService;
            _customerClubService = customerClubService;
            _dateTimeHelper = dateTimeHelper;
            _baseAdminModelFactory = baseAdminModelFactory;
            _pictureService = pictureService;
            _settingService = settingService;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Prepare customer search model
        /// </summary>
        /// <param name="searchModel">Customer search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the customer search model
        /// </returns>
        public virtual async Task<CustomerClubSearchModel> PrepareCustomerClubSearchModelAsync(CustomerClubSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            await _baseAdminModelFactory.PrepareWarehousesAsync(searchModel.AvailableWarehouses);
            //prepare page parameters
            searchModel.SetGridPageSize();

            return searchModel;
        }

        /// <summary>
        /// Prepare paged customer list model
        /// </summary>
        /// <param name="searchModel">Customer search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the customer list model
        /// </returns>
        public virtual async Task<CustomerClubListModel> PrepareCustomerClubListModelAsync(CustomerClubSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));


            //get customers
            var phone = string.IsNullOrEmpty(searchModel.SearchPhoneNumber) ? "" : searchModel.SearchPhoneNumber.Trim();
            var warehouses = searchModel.SelectedWarehouseIds != null
                ? searchModel.SelectedWarehouseIds.ToArray()
                : new int[] { };
            var levelIds = searchModel.SelectedLevelIds != null
                ? searchModel.SelectedLevelIds.ToArray()
                : new int[] { };
            var customerclubs = await _customerClubService.SearchCustomerClubAsync(phone, warehouses, levelIds, searchModel.PageSize, searchModel.Page - 1);

            //prepare list model
            var model = await new CustomerClubListModel().PrepareToGridAsync(searchModel, customerclubs, () =>
            {
                return customerclubs.SelectAwait(async customerClub =>
                {
                    //fill in model values from the entity
                    var customerClubModel = new CustomerClubModel();
                    var returnCustomerClubModel = await PrepareCustomerClubModelAsync(customerClubModel, customerClub);
                    var ListItemModel = new CustomerClubListItemModel()
                    {
                        Id = returnCustomerClubModel.Id,
                        OrderTotal = returnCustomerClubModel.OrderTotal,
                        DiscountValue = returnCustomerClubModel.DiscountValue,
                        TotalItems = returnCustomerClubModel.TotalItems,
                        CustomerName = returnCustomerClubModel.Customer.FullName,
                        FormatedCreatedTime = returnCustomerClubModel.FormatedCreatedTime,
                        RecievedPoints = returnCustomerClubModel.RecievedPoints,
                        WarehouseName = returnCustomerClubModel.Warehouse.Name,
                        CustomerClubLevelName = returnCustomerClubModel.Customer.State
                    };
                    return ListItemModel;
                });
            });

            return model;
        }

        /// <summary>
        /// Prepare customer model
        /// </summary>
        /// <param name="model">Customer model</param>
        /// <param name="customer">Customer</param>
        /// <param name="excludeProperties">Whether to exclude populating of some properties of model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the customer model
        /// </returns>
        public virtual async Task<CustomerClubModel> PrepareCustomerClubModelAsync(CustomerClubModel model, CustomerClub customerClub, bool hidePhonenumber = true)
        {
            if (customerClub != null)
            {
                //fill in model values from the entity
                model ??= new CustomerClubModel();
                model.Id = customerClub.Id;
                model.OrderTotal = customerClub.OrderTotal;
                model.TotalDiscount = customerClub.TotalDiscount;
                model.PhoneNumber = hidePhonenumber ? CommonHelper.HidePhonenumber(customerClub.PhoneNumber) : customerClub.PhoneNumber;
            }

            var customer = await _customerService.GetCustomerByIdAsync(customerClub.CustomerId);
            model.Customer.FullName = $"{customer.Firstname} {customer.Lastname}";
            model.Customer.Id = customer.Id;
            model.Customer.PhoneNumber = hidePhonenumber ? CommonHelper.HidePhonenumber(customer.Username) : customer.Username;
            model.Customer.Point = await _customerClubService.CalculateCustomerClubPoints(customer.Id);
            model.Customer.State = (await _customerClubService.CalculateCustomerClubLevel(customer.Id)).Name;
            model.Details = customerClub.Details;
            model.HasCustomerNotes = await _customerService.HasCustomerNotes(customer.Id);

            var items = await _customerClubService.GetCustomerClubItemsByCustomerClubId(customerClub.Id);
            var itemList = new List<CustomerClubModel.CustomerClubItem>();
            model.TotalItems = items.Sum(c => c.ProductQuantity);
            model.FormatedCreatedTime = (await _dateTimeHelper.ConvertToUserTimeAsync(customerClub.CreatedOnUtc, DateTimeKind.Utc)).ToString("");
            foreach (var item in items)
            {
                var productPicture = (await _pictureService.GetPicturesByProductIdAsync(item.ProductId)).FirstOrDefault();
                var ccItem = new CustomerClubModel.CustomerClubItem()
                {
                    Quantity = item.ProductQuantity,
                    ProductId = item.ProductId,
                    CustomCode = item.CustomCode,
                    ProductName = (await _productService.GetProductByIdAsync(item.ProductId)).Name,
                    ImageUrl = (await _pictureService.GetPictureUrlAsync(productPicture, 100)).Url,
                };
                itemList.Add(ccItem);
                model.RecievedPoints = items.Sum(i => i.ReceivedPoints);
            }

            var warehouse = await _shippingService.GetWarehouseByIdAsync(customerClub.WarehouseId);

            var warehouseModel = new CustomerClubModel.WarehouseModel() { Name = warehouse.Name, Id = warehouse.Id };
            model.Warehouse = warehouseModel;
            model.Items = itemList;
            return model;
        }


        /// <summary>
        /// prepare customer club levels model
        /// </summary>
        /// <returns>A task that represent an asynchronous operation</returns>
        public virtual async Task<List<CustomerClubLevelsModel>> PrepareCustomerClubLevelsModelAsync()
        {
            var levels = await _customerClubService.GetAllCustomerClubLevels();
            var returnModel = new List<CustomerClubLevelsModel>();
            foreach (var level in levels)
            {
                var model = new CustomerClubLevelsModel();
                model.Name = level.Name;
                model.Id = level.Id;
                model.PointsFrom = level.PointsFrom;
                model.PointsTo = level.PointsTo;
                model.SystemName = level.SystemName;
                var ranges = await _customerClubService.GetCustomerClubDiscountRangeAsync(level.Id);
                foreach (var range in ranges)
                {
                    model.PriceRanges.Add(new CustomerClubLevelsModel.CustomerClubPriceRangeModel()
                    {
                        From = range.From,
                        To = range.To,
                        LevelId = level.Id,
                        LevelName = level.Name,
                        MaxDiscount = range.MaxDiscount,
                        Percent = range.DiscountPercentage,
                        Id = range.Id
                    });
                }
                returnModel.Add(model);
            }

            return returnModel;
        }

        /// <summary>
        /// prepare customer club settings model
        /// </summary>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task<CustomerClubMainSettingsModel> PrepareCustomerClubMainSettingsModelAsync()
        {
            var model = new CustomerClubMainSettingsModel();
            model.Active = await _settingService.GetSettingByKeyAsync<bool>("customerclub.active", true);
            model.CustomerClubProductId = await _settingService.GetSettingByKeyAsync<int>("customerclub.product.sample.id");
            model.LoyalRoleSystemName = await _settingService.GetSettingByKeyAsync<string>("customerclub.product.loyalcustomerid");
            model.RegisterPoint = await _settingService.GetSettingByKeyAsync<int>("customerclub.registerpoint");
            return model;
        }

        public async Task<CustomerClubLevelModel> PrepareCustomerClubLevelModelAsync(CustomerClubLevelModel model, CustomerClubLevel customerClubLevel)
        {
            //Fill in the model values from the entity
            if (customerClubLevel != null)
                model ??= customerClubLevel.ToModel<CustomerClubLevelModel>();

            return model;
        }

        #endregion
    }
}