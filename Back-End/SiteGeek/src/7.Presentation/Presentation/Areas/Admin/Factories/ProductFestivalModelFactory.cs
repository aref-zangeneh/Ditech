using Application.Catalog.Interfaces;
using Application.Configuration;
using Application.Customers.Interfaces;
using Application.Festivals;
using Application.Guaranties;
using Application.Helpers;
using Application.Localization.Interfaces;
using Application.Messages.Interfaces;
using Application.Seo;
using Domain;
using Domain.Entities.Catalog;
using Domain.Entities.Catalog.Enums;
using Domain.Entities.Festival;
using Framework.Factories;
using Framework.Models.Extensions;
using Microsoft.AspNetCore.Mvc.Rendering;
using Presentation.Areas.Admin.Infrastructure.Mapper.Extensions;
using Presentation.Areas.Admin.Models.Catalog;
using Presentation.Areas.Admin.Models.Festivals;
using SharedKernel.Extensions.Data;

namespace Presentation.Areas.Admin.Factories
{
    public partial class ProductFestivalModelFactory : IProductFestivalModelFactory
    {
        #region Fields

        private readonly IBaseAdminModelFactory _baseAdminModelFactory;
        private readonly IUrlRecordService _urlRecordService;
        private readonly IWorkContext _workContext;
        private readonly IProductService _productService;
        private readonly IWebHelper _webHelper;
        private readonly ILocalizationService _localizationService;
        private readonly ILocalizedModelFactory _localizedModelFactory;
        private readonly IDateTimeHelper _dateTimeHelper;
        private readonly IProductAttributeParser _productAttributeParser;
        private readonly IFestivalService _festivalService;
        private readonly ICustomerService _customerService;
        private readonly IAclSupportedModelFactory _aclSupportedModelFactory;
        private readonly ISettingService _settingService;
        private readonly IProductAttributeService _productAttributeService;
        private readonly IGuarantyService _guarantyService;
        private readonly ICategoryService _categoryService;
        private readonly IManufacturerService _manufacturerService;
        private readonly INotificationService _notificationService;

        #endregion

        #region Ctor

        public ProductFestivalModelFactory(IUrlRecordService urlRecordService,
           IWorkContext workContext,
           IBaseAdminModelFactory baseAdminModelFactory,
           IProductService productService,
           IWebHelper webHelper,
           ILocalizationService localizationService,
           ILocalizedModelFactory localizedModelFactory,
           IDateTimeHelper dateTimeHelper,
           IProductAttributeParser productAttributeParser,
           IFestivalService festivalService,
           ICustomerService customerService,
           IAclSupportedModelFactory aclSupportedModelFactory,
           ISettingService settingService,
           IProductAttributeService productAttributeService,
           IGuarantyService guarantyService,
           ICategoryService categoryService,
           IManufacturerService manufacturerService,
           INotificationService notificationService)
        {
            _urlRecordService = urlRecordService;
            _workContext = workContext;
            _baseAdminModelFactory = baseAdminModelFactory;
            _productService = productService;
            _webHelper = webHelper;
            _localizationService = localizationService;
            _localizedModelFactory = localizedModelFactory;
            _dateTimeHelper = dateTimeHelper;
            _productAttributeParser = productAttributeParser;
            _festivalService = festivalService;
            _customerService = customerService;
            _aclSupportedModelFactory = aclSupportedModelFactory;
            _settingService = settingService;
            _productAttributeService = productAttributeService;
            _guarantyService = guarantyService;
            _categoryService = categoryService;
            _manufacturerService = manufacturerService;
            _notificationService = notificationService;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="searchModel"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public async Task<FestivalListModel> PrepareFestivalListModelAsync(FestivalProductSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            var festivals = (await _festivalService.GetAllFestivalsAsync()).ToPagedList(searchModel);

            //prepare grid model
            var model = new FestivalListModel().PrepareToGrid(searchModel, festivals, () =>
            {
                return festivals.Select(festival =>
                {
                    //fill in model values from the entity
                    var festivalModel = festival.ToModel<FestivalModel>();
                    return festivalModel;
                });
            });

            return model;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <param name="festival"></param>
        /// <param name="excludeProperties"></param>
        /// <returns></returns>
        public virtual async Task<FestivalModel> PrepareFestivalModelAsync(FestivalModel model, Festival festival, bool excludeProperties = false)
        {
            Action<FestivalLocalizedModel, int> localizedModelConfiguration = null;
            //fill in model values from the entity
            if (festival != null)
            {
                if (model == null)
                {
                    model = festival.ToModel<FestivalModel>();
                    model.StartDate = await _dateTimeHelper.ConvertToUserTimeAsync(model.StartDate, DateTimeKind.Utc);
                    model.EndDate = await _dateTimeHelper.ConvertToUserTimeAsync(model.EndDate, DateTimeKind.Utc);
                    model.SeName = await _urlRecordService.GetSeNameAsync(festival, 0, true, false);
                }
                //model ??= festival.ToModel<FestivalModel>();

                //model.UrlRecord = _webHelper.GetStoreLocation() +
                //    await _urlRecordService.GetSeNameAsync
                //    (festival.Id, festival.GetType().Name);

                localizedModelConfiguration = async (locale, languageId) =>
                {
                    locale.Name = await _localizationService.GetLocalizedAsync(festival, entity => entity.Name, languageId, false, false);
                    locale.Description = await _localizationService.GetLocalizedAsync(festival, entity => entity.Descriptions, languageId, false, false);
                    locale.MetaKeywords = await _localizationService.GetLocalizedAsync(festival, entity => entity.MetaKeywords, languageId, false, false);
                    locale.MetaDescription = await _localizationService.GetLocalizedAsync(festival, entity => entity.MetaDescription, languageId, false, false);
                    locale.MetaTitle = await _localizationService.GetLocalizedAsync(festival, entity => entity.MetaTitle, languageId, false, false);
                    locale.SeName = await _urlRecordService.GetSeNameAsync(festival, languageId, false, false);
                };
            }

            await _aclSupportedModelFactory.PrepareModelCustomerRolesAsync(model, festival, excludeProperties);
            var availableRoles = await _customerService.GetAllCustomerRolesAsync(showHidden: true);
            model.AvailableCustomerRoles = await availableRoles.Select(role => new SelectListItem
            {
                Text = role.Name,
                Value = role.Id.ToString(),
                Selected = model.SelectedCustomerRoleIds.Contains(role.Id)
            }).ToListAsync();

            model.SelectedCustomerRoleIdsForSms = null;
            model.AvailableCustomerRolesForSms = await availableRoles.Select(role => new SelectListItem
            {
                Text = role.Name,
                Value = role.Id.ToString(),
                Selected = false
            }).ToListAsync();

            var todaysales = await _settingService.GetSettingByKeyAsync<int>("store.todaysale");
            model.IsTodaySale = todaysales == 0;
            if (!excludeProperties)
                model.Locales = await _localizedModelFactory.PrepareLocalizedModelsAsync(localizedModelConfiguration);


            if (model.FestivalProductSearchModel != null)
                model.FestivalProductSearchModel = await PrepareFestivalSearchModelAsync(model.FestivalProductSearchModel);
            else
                model.FestivalProductSearchModel = await PrepareFestivalSearchModelAsync(new FestivalProductSearchModel());


            return model;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="searchModel"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public async Task<FestivalProductSearchModel> PrepareFestivalSearchModelAsync(FestivalProductSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            await _baseAdminModelFactory.PrepareCategoriesAsync(searchModel.AvailableCategories);

            await _baseAdminModelFactory.PrepareManufacturersAsync(searchModel.AvailableManufacturers);

            //prepare page parameters
            searchModel.SetGridPageSize();

            return searchModel;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="searchModel"></param>
        /// <returns></returns>
        public virtual async Task<AddFestivalProductSearchModel> PrepareAddFestivalProductSearchModelAsync(AddFestivalProductSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            searchModel.IsLoggedInAsVendor = await _workContext.GetCurrentVendorAsync() != null;

            //prepare available categories
            await _baseAdminModelFactory.PrepareCategoriesAsync(searchModel.AvailableCategories);

            //prepare available manufacturers
            await _baseAdminModelFactory.PrepareManufacturersAsync(searchModel.AvailableManufacturers);

            //prepare available stores
            await _baseAdminModelFactory.PrepareStoresAsync(searchModel.AvailableStores);

            //prepare available vendors
            await _baseAdminModelFactory.PrepareVendorsAsync(searchModel.AvailableVendors);

            //prepare available product types
            await _baseAdminModelFactory.PrepareProductTypesAsync(searchModel.AvailableProductTypes);

            //prepare page parameters
            searchModel.SetPopupGridPageSize();

            return searchModel;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="searchModel"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public virtual async Task<AddGiftProductListModel> PrepareAddFestivalItemListModelAsync(AddFestivalProductSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null)
                searchModel.SearchVendorId = (await _workContext.GetCurrentVendorAsync()).Id;

            //get products
            var products = await _productService.SearchProductsAsync(showHidden: true,
                categoryIds: new List<int> { searchModel.SearchCategoryId },
                manufacturerIds: new List<int> { searchModel.SearchManufacturerId },
                storeId: searchModel.SearchStoreId,
                vendorId: searchModel.SearchVendorId,
                productType: searchModel.SearchProductTypeId > 0 ? (ProductType?)searchModel.SearchProductTypeId : null,
                keywords: searchModel.SearchNameGtinSku,
                searchSku: true,
                pageIndex: searchModel.Page - 1, pageSize: searchModel.PageSize);

            var colorsList = await _productAttributeService.GetPredefinedProductAttributeValuesAsync(1);

            //prepare grid model
            var model = await new AddGiftProductListModel().PrepareToGridAsync(searchModel, products, () =>
            {
                return products.SelectAwait(async product =>
                {
                    var productModel = product.ToModel<ProductModel>();

                    productModel.SeName = await _urlRecordService.GetSeNameAsync(product, 0, true, false);

                    var combinationSku = await _productService.GetCombinationBySkuAsync(searchModel.SearchNameGtinSku);

                    if (combinationSku != null)
                    {
                        var combinationSkuProduct = await _productService.GetProductByIdAsync(combinationSku.ProductId);

                        var xmlAttributes = await _productAttributeParser.ParseProductAttributeValuesAsync(combinationSku.AttributesXml);

                        string productName = combinationSkuProduct.Name;

                        foreach (var xmlAttribute in xmlAttributes)
                        {
                            productName = productName + " -- " + xmlAttribute.Name;
                        }

                        productModel.Id = combinationSku.Id;
                        productModel.Gtin = combinationSku.Gtin;
                        productModel.Sku = combinationSku.Sku;
                        productModel.StockQuantity = combinationSku.StockQuantity;
                        productModel.Name = productName;
                        productModel.Price = (combinationSku.OverriddenPrice.HasValue) ? combinationSku.OverriddenPrice.Value : product.Price;
                        productModel.ItemName = string.Format(await _localizationService.GetResourceAsync("admin.festivalitem.types.Combination"));
                        productModel.IsCombination = true;

                        return productModel;
                    }
                    else
                    {
                        var color = colorsList.FirstOrDefault(c => c.ColorCode == product.Color)?.Name;
                        var guarantyName = (product.GuarantyId.HasValue) ? (await _guarantyService.GetGuarantyByIdAsync(product.GuarantyId.Value)).Name : string.Empty;

                        if (!string.IsNullOrEmpty(color))
                            productModel.Name += " -- " + color;

                        if (!string.IsNullOrEmpty(guarantyName))
                            productModel.Name += " -- " + guarantyName;

                        productModel.Id = product.Id;
                        productModel.Gtin = product.Gtin;
                        productModel.Sku = product.Sku;
                        productModel.StockQuantity = product.StockQuantity;
                        productModel.Price = product.Price;
                        productModel.ItemName = string.Format(await _localizationService.GetResourceAsync("admin.festivalitem.types.product"));
                        productModel.IsCombination = false;
                    }

                    return productModel;
                });
            });

            return model;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="searchModel"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public async Task<FestivalListModel> PrepareFestivalProductModelAsync(FestivalProductSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            var fstivals = (await _festivalService.GetFestivalsByProductIdAsync(searchModel.ProductId))
                .ToPagedList(searchModel);

            //prepare grid model
            var model = new FestivalListModel().PrepareToGrid(searchModel, fstivals, () =>
            {
                return fstivals.Select(festival =>
                {
                    //fill in model values from the entity
                    var festivalModel = festival.Festival.ToModel<FestivalModel>();
                    festivalModel.Price = festival.Price.ToString("N0");
                    return festivalModel;
                });
            });

            return model;
        }

        /// <summary>
        /// Prepares festival items list
        /// </summary>
        /// <param name="searchModel"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public async Task<FestivalItemListModel> PrepareFestivalItemListModelAsync(FestivalProductSearchModel searchModel)
        {
            try
            {
                if (searchModel == null)
                    throw new ArgumentNullException(nameof(searchModel));

                //Get all festival items based on given festival id
                var festivalItems = await _festivalService.GetFestivalItemsByFestivalIdAsync(festivalId: searchModel.FestivalId);

                festivalItems = festivalItems.OrderByDescending(fi => fi.Id).ToList();

                List<int> productIds = new List<int>();
                List<int> combinationIds = new List<int>();

                //Add product ids and combination ids based on item name of each festival item
                foreach (var item in festivalItems)
                {
                    if (string.Equals(item.ItemName, "Combination", StringComparison.OrdinalIgnoreCase))
                    {
                        combinationIds.Add(item.ItemId);
                    }
                    else
                    {
                        productIds.Add(item.ItemId);
                    }
                }

                //Get combinations by combination ids that we just created
                var combinations = await _productAttributeService.GetProductAttributeCombinationsByIdsAsync(combinationIds.ToArray());

                //Find the combinations which are deleted
                var notFountCombs = combinationIds.Except(combinations.Select(c => c.Id)).ToList();

                if (notFountCombs.Any())
                {
                    //Notify the user
                    _notificationService.WarningNotification(string.Format(await _localizationService.GetResourceAsync("Admin.Festival.FestivalItems.CombinationNotFound")));

                    //filter festival items which their linked combinations are deleted
                    var notFoundFestivalItems = festivalItems.Where(fi => notFountCombs.Contains(fi.ItemId));

                    //delete the related festival items
                    foreach (var notFoundFestivalItem in notFoundFestivalItems)
                    {
                        await _festivalService.DeleteFestivalItemAsync(notFoundFestivalItem);
                    }
                }

                //Filter out the deleted combination festival items
                festivalItems = festivalItems.Where(fi => notFountCombs.Contains(fi.ItemId) == false).ToList();

                //Get combination's product ids to 
                var combinationProductIds = combinations.Select(c => c.ProductId).ToList();

                productIds.AddRange(combinationProductIds);

                //Get products related to the product ids that we created
                var products = await _productService.GetProductsByIdsAsync(productIds.ToArray());

                //Apply SearchCategory filter
                if (searchModel.SearchCategoryId != 0)
                {
                    //Get product categories by the created product ids
                    var productCategories = await _categoryService.GetProductCategoryByProductIdsAsync(products.Select(p => p.Id).ToArray());

                    //Filter the product categories by searchCategoryId
                    productCategories = await productCategories.Where(pc => pc.CategoryId == searchModel.SearchCategoryId).ToListAsync();

                    //Get product ids to filter festival items which their item name is "Product" and their item ids are in our porudct ids
                    var categoryFilteredProductIds = await productCategories.Select(pc => pc.ProductId).ToListAsync();

                    //Get related combinations of the filtered product ids
                    var categoryFilteredCombinations = await _productService.GetCombinationsByProductIdsAsync(categoryFilteredProductIds.ToArray());

                    //Get combination ids to filter festival items which their item name is "Combination" and their item ids are in our combination ids
                    var categoryFilteredCombinationIds = await categoryFilteredCombinations.Select(cfc => cfc.Id).ToListAsync();

                    //Filter festival items
                    var productCategoryFiltredFestivalItems = await festivalItems.Where(fi => categoryFilteredProductIds.Contains(fi.ItemId) && fi.ItemName == "Product").ToListAsync();
                    var combinationCategoryFiltredFestivalItems = await festivalItems.Where(fi => categoryFilteredCombinationIds.Contains(fi.ItemId) && fi.ItemName == "Combination").ToListAsync();

                    //merge two lists (product and combination lists)
                    festivalItems = await productCategoryFiltredFestivalItems.Concat(combinationCategoryFiltredFestivalItems).ToListAsync();
                }

                //Apply SearchManufacturer filter -> same thing as SearchCategory filter
                if (searchModel.SearchManufacturerId != 0)
                {
                    var productMnaufacturers = await _manufacturerService.GetProductManufacturersByProductIdsAsync(products.Select(p => p.Id).ToArray());

                    productMnaufacturers = await productMnaufacturers.Where(pm => pm.ManufacturerId == searchModel.SearchManufacturerId).ToListAsync();

                    var manufacturerFilteredProductIds = await productMnaufacturers.Select(pm => pm.ProductId).ToListAsync();

                    var manufacturerFilteredCombinations = await _productService.GetCombinationsByProductIdsAsync(manufacturerFilteredProductIds.ToArray());

                    var manufacturerFilteredCombinationIds = await manufacturerFilteredCombinations.Select(cfc => cfc.Id).ToListAsync();

                    var productManufacturerFilteredFestivalItems = await festivalItems.Where(fi => manufacturerFilteredProductIds.Contains(fi.ItemId) && fi.ItemName == "Product").ToListAsync();
                    var combinationManufacturerFilteredFestivalItems = await festivalItems.Where(fi => manufacturerFilteredCombinationIds.Contains(fi.ItemId) && fi.ItemName == "Combination").ToListAsync();

                    festivalItems = await productManufacturerFilteredFestivalItems.Concat(combinationManufacturerFilteredFestivalItems).ToListAsync();
                }

                if (!string.IsNullOrEmpty(searchModel.ProductName))
                {
                    products = await products.Where(p =>
                        p.Name != null && p.Name.Contains(searchModel.ProductName) ||
                        p.ShortDescription != null && p.ShortDescription.Contains(searchModel.ProductName) ||
                        p.FullDescription != null && p.FullDescription.Contains(searchModel.ProductName) ||
                        p.Gtin != null && p.Gtin.Contains(searchModel.ProductName.Trim()) ||
                        p.Sku != null && p.Sku.Contains(searchModel.ProductName)).ToListAsync();

                    var searchNameFilteredProductsIds = await products.Select(p => p.Id).ToListAsync();

                    combinations = await combinations.Where(c =>
                        c.Sku != null && c.Sku.Contains(searchModel.ProductName) ||
                        c.Gtin != null && c.Gtin.Contains(searchModel.ProductName.Trim())).ToListAsync();

                    var searchNameFilteredCombinationIds = await combinations.Select(c => c.Id).ToListAsync();

                    var searchNameProductFestivalItems = await festivalItems.Where(fi => searchNameFilteredProductsIds.Contains(fi.ItemId) && fi.ItemName == "Product").ToListAsync();

                    var searchNameCombinationFestivalItems = await festivalItems.Where(fi => searchNameFilteredCombinationIds.Contains(fi.ItemId) && fi.ItemName == "Combination").ToListAsync();

                    festivalItems = await searchNameProductFestivalItems.Concat(searchNameCombinationFestivalItems).ToListAsync();

                }

                var resultFestivalItems = festivalItems.ToPagedList(searchModel);

                var model = await new FestivalItemListModel().PrepareToGridAsync(searchModel, resultFestivalItems, () =>
                {
                    return resultFestivalItems.SelectAwait(async festivalItem =>
                    {
                        var festivalItemModel = festivalItem.ToModel<FestivalItemModel>();

                        if (!string.Equals(festivalItem.ItemName, "Combination", StringComparison.OrdinalIgnoreCase))
                        {
                            festivalItemModel.ItemName = await _localizationService.GetResourceAsync("Admin.FestivalItem.Types.Product");

                            var product = await _productService.GetProductByIdAsync(festivalItem.ItemId);
                            festivalItemModel.SKU = product?.Sku ?? string.Empty;
                            festivalItemModel.Gtin = product?.Gtin ?? string.Empty;
                            festivalItemModel.Name = product != null
                                ? await GenerateFestivalItemName(festivalItem, product, null)
                                : festivalItem.ItemName ?? $"#{festivalItem.ItemId}";
                        }
                        else
                        {
                            festivalItemModel.ItemName = await _localizationService.GetResourceAsync("Admin.FestivalItem.Types.Combination");
                            var combinationSku = await _productService.GetCombinationByIdAsync(festivalItem.ItemId);
                            festivalItemModel.SKU = combinationSku?.Sku ?? string.Empty;
                            festivalItemModel.Gtin = combinationSku?.Gtin ?? string.Empty;
                            var combinationSkuProduct = combinationSku != null
                                ? await _productService.GetProductByIdAsync(combinationSku.ProductId)
                                : null;
                            festivalItemModel.Name = combinationSkuProduct != null
                                ? await GenerateFestivalItemName(festivalItem, combinationSkuProduct, combinationSku)
                                : $"#{festivalItem.ItemId}";
                        }

                        return festivalItemModel;
                    });
                });

                return model;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public async Task<string> GenerateFestivalItemName(FestivalItem festivalItem, Product product, ProductAttributeCombination combination)
        {
            var colorsList = await _productAttributeService.GetPredefinedProductAttributeValuesAsync(1);
            string _name = string.Empty;
            if (!string.Equals(festivalItem.ItemName, "Combination", StringComparison.OrdinalIgnoreCase))
            {
                var color = colorsList.FirstOrDefault(c => c.ColorCode == product.Color)?.Name;
                var guarantyName = product.GuarantyId.HasValue
                    ? (await _guarantyService.GetGuarantyByIdAsync(product.GuarantyId.Value))?.Name ?? string.Empty
                    : string.Empty;
                _name = product.Name;

                if (!string.IsNullOrEmpty(color))
                    _name += " -- " + color;

                if (!string.IsNullOrEmpty(guarantyName))
                    _name += " -- " + guarantyName;
                return _name;
            }
            else
            {
                if (combination == null)
                    return product.Name;
                var xmlAttributes = await _productAttributeParser.ParseProductAttributeValuesAsync(combination.AttributesXml);

                _name = product.Name;

                foreach (var xmlAttribute in xmlAttributes)
                {
                    _name = _name + " -- " + xmlAttribute.Name;
                }

                return _name;
            }
        }
    }
}
