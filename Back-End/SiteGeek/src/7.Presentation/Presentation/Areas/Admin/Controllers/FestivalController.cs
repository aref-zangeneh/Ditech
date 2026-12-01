using Application.Catalog.Interfaces;
using Application.Common.Interfaces;
using Application.Configuration;
using Application.Customers.Interfaces;
using Application.ExportImport;
using Application.ExportImport.ExcelItems;
using Application.Festivals;
using Application.Guaranties;
using Application.Helpers;
using Application.Localization.Interfaces;
using Application.Logging;
using Application.Messages.Interfaces;
using Application.Security;
using Application.Seo;
using Domain;
using Domain.Entities.Catalog;
using Domain.Entities.Customers;
using Domain.Entities.Festival;
using Domain.Entities.Orders;
using Domain.Interfaces.Infrastructure;
using Domain.Interfaces.Persistence;
using Framework.Controllers;
using Framework.Mvc;
using Framework.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Presentation.Areas.Admin.Factories;
using Presentation.Areas.Admin.Infrastructure.Mapper.Extensions;
using Presentation.Areas.Admin.Models.Festivals;
using SharedKernel;
using SharedKernel.Defaults;
using SharedKernel.Extensions.Data;
using SharedKernel.Helpers;
using SharedKernel.Settings.Vendor;

namespace Presentation.Areas.Admin.Controllers
{
    public class FestivalController : BaseAdminController
    {
        #region Fields

        private readonly IFestivalService _festivalService;
        private readonly IPermissionService _permissionService;
        private readonly IProductFestivalModelFactory _festivalModelFactory;
        private readonly ICustomerActivityService _customerActivityService;
        private readonly ILocalizationService _localizationService;
        private readonly INotificationService _notificationService;
        private readonly IWorkflowSMSService _workflowSMSService;
        private readonly IGenericAttributeService _genericAttributeService;
        private readonly IWorkContext _workContext;
        private readonly ISettingService _settingService;
        private readonly IStoreContext _storeContext;
        private readonly IRepository<Order> _repository;
        private readonly IProductService _productService;
        private readonly IProductModelFactory _productModelFactory;
        private readonly IExportManager _exportManager;
        private readonly IProductAttributeService _productAttributeService;
        private readonly IImportManager _importManager;
        private readonly VendorSettings _vendorSettings;
        private readonly IQueuedSMSService _queuedSMSService;
        private readonly ICustomerService _customerService;
        private readonly IUrlRecordService _urlRecordService;
        private readonly ILocalizedEntityService _localizedEntityService;
        private readonly IDateTimeHelper _dateTimeHelper;
        private readonly IManufacturerService _manufacturerService;
        private readonly IAclService _aclService;
        private readonly IProductAttributeParser _productAttributeParser;
        private readonly IGuarantyService _guarantyService;

        #endregion

        #region Constructor

        public FestivalController(IFestivalService festivalService,
           IPermissionService permissionService,
           IProductFestivalModelFactory festivalModelFactory,
           ICustomerActivityService customerActivityService,
           ILocalizationService localizationService,
           INotificationService notificationService,
           IGenericAttributeService genericAttributeService,
           IWorkContext workContext,
           IStaticCacheManager staticCacheManager,
           ISettingService settingService,
           IStoreContext storeContext,
           IRepository<Order> repository,
           IProductService productService,
           IProductModelFactory productModelFactory,
           IExportManager exportManager,
           IProductAttributeService productAttributeService,
           IImportManager importManager,
           VendorSettings vendorSettings,
           IWorkflowSMSService workflowSMSService,
           IQueuedSMSService queuedSMSService,
           ICustomerService customerService,
           IUrlRecordService urlRecordService,
           ILocalizedEntityService localizedEntityService,
           IDateTimeHelper dateTimeHelper,
           IManufacturerService manufacturerService,
           IAclService aclService,
           IProductAttributeParser productAttributeParser,
           IGuarantyService guarantyService)
        {
            _festivalService = festivalService;
            _permissionService = permissionService;
            _festivalModelFactory = festivalModelFactory;
            _customerActivityService = customerActivityService;
            _localizationService = localizationService;
            _notificationService = notificationService;
            _genericAttributeService = genericAttributeService;
            _workContext = workContext;
            _settingService = settingService;
            _storeContext = storeContext;
            _repository = repository;
            _productService = productService;
            _productModelFactory = productModelFactory;
            _exportManager = exportManager;
            _productAttributeService = productAttributeService;
            _importManager = importManager;
            _vendorSettings = vendorSettings;
            _workflowSMSService = workflowSMSService;
            _queuedSMSService = queuedSMSService;
            _customerService = customerService;
            _urlRecordService = urlRecordService;
            _localizedEntityService = localizedEntityService;
            _dateTimeHelper = dateTimeHelper;
            _manufacturerService = manufacturerService;
            _aclService = aclService;
            _productAttributeParser = productAttributeParser;
            _guarantyService = guarantyService;
        }

        #endregion

        #region Methods

        public async Task<IActionResult> List()
        {
            //Check permissions
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageFestivals))
                return AccessDeniedView();

            var model = await _festivalModelFactory.PrepareFestivalSearchModelAsync(new FestivalProductSearchModel());
            return View(model);
        }

        protected virtual async Task SaveProductAclAsync(Festival festival, FestivalModel model)
        {
            festival.SubjectToAcl = model.SelectedCustomerRoleIds.Any();
            await _festivalService.UpdateAsync(festival);

            var existingAclRecords = await _aclService.GetAclRecordsAsync(festival);
            var allCustomerRoles = await _customerService.GetAllCustomerRolesAsync(true);
            foreach (var customerRole in allCustomerRoles)
            {
                if (model.SelectedCustomerRoleIds.Contains(customerRole.Id))
                {
                    //new role
                    if (existingAclRecords.Count(acl => acl.CustomerRoleId == customerRole.Id) == 0)
                        await _aclService.InsertAclRecordAsync(festival, customerRole.Id);
                }
                else
                {
                    //remove role
                    var aclRecordToDelete = existingAclRecords.FirstOrDefault(acl => acl.CustomerRoleId == customerRole.Id);
                    if (aclRecordToDelete != null)
                        await _aclService.DeleteAclRecordAsync(aclRecordToDelete);
                }
            }
        }

        public virtual async Task<IActionResult> TodaySales()
        {
            var todaySalesId = await _settingService.GetSettingByKeyAsync<int>("store.todaysale");
            return todaySalesId == 0 ? RedirectToAction("Index", "Home") : RedirectToAction("Edit", "Festival", new { id = todaySalesId, showtour = true });
        }

        [HttpPost]
        public virtual async Task<IActionResult> List(FestivalProductSearchModel searchModel)
        {
            //Check permissions
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageFestivals))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _festivalModelFactory.PrepareFestivalListModelAsync(searchModel);
            var todaysales = await _settingService.GetSettingByKeyAsync<int>("store.todaysale");
            if (todaysales > 0)
                model.Data = model.Data.Where(c => c.FestivalId != todaysales);

            return Json(model);
        }

        public virtual async Task<IActionResult> Create()
        {
            //Check permissions
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageFestivals))
                return AccessDeniedView();

            //prepare model
            var model = await _festivalModelFactory.PrepareFestivalModelAsync(new FestivalModel(), null);

            return View(model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        [FormValueRequired("save", "save-continue")]
        public virtual async Task<IActionResult> Create(FestivalModel model, bool continueEditing)
        {
            //Check permissions
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageFestivals))
                return AccessDeniedView();

            if (model.StartDate.Equals(model.EndDate))
            {
                ModelState.AddModelError("", await _localizationService.GetResourceAsync("Admin.Festival.Insert.CanNotEqualTwoDateTime"));
            }

            if (model.StartDate > model.EndDate)
            {
                ModelState.AddModelError("", await _localizationService.GetResourceAsync("Admin.Festival.Insert.CanNotBiggerStartDateTimeFromEndDateTime"));
            }

            if (ModelState.IsValid)
            {
                var festival = model.ToEntity<Festival>();
                festival.EndDate = _dateTimeHelper.ConvertToUtcTime(model.EndDate);
                festival.StartDate = _dateTimeHelper.ConvertToUtcTime(model.StartDate);

                await _festivalService.InsertAsync(festival);
                await SaveProductAclAsync(festival, model);

                model.SeName = await _urlRecordService.ValidateSeNameAsync(festival, string.Empty, festival.Name, false);
                await _urlRecordService.SaveSlugAsync(festival, model.SeName, 0);

                await UpdateLocalesAsync(festival, model);
                //activity log
                await _customerActivityService.InsertActivityAsync("AddNewFestival",
                    string.Format(await _localizationService.GetResourceAsync("ActivityLog.AddNewFestival"), festival.Name), festival);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Configuration.AddNewFestivals.Added"));

                return continueEditing ? RedirectToAction("Edit", new { id = festival.Id }) : RedirectToAction("List");
            }

            //prepare model
            model = await _festivalModelFactory.PrepareFestivalModelAsync(model, null);
            return View(model);
        }

        protected virtual async Task UpdateLocalesAsync(Festival festival, FestivalModel model)
        {
            foreach (var localized in model.Locales)
            {
                await _localizedEntityService.SaveLocalizedValueAsync(festival,
                    x => x.Name,
                    localized.Name,
                    localized.LanguageId);

                await _localizedEntityService.SaveLocalizedValueAsync(festival,
                    x => x.Descriptions,
                    localized.Description,
                    localized.LanguageId);

                await _localizedEntityService.SaveLocalizedValueAsync(festival,
                    x => x.MetaKeywords,
                    localized.MetaKeywords,
                    localized.LanguageId);

                await _localizedEntityService.SaveLocalizedValueAsync(festival,
                    x => x.MetaDescription,
                    localized.MetaDescription,
                    localized.LanguageId);

                await _localizedEntityService.SaveLocalizedValueAsync(festival,
                    x => x.MetaTitle,
                    localized.MetaTitle,
                    localized.LanguageId);

                //search engine name
                var seName = await _urlRecordService.ValidateSeNameAsync(festival, localized.SeName, localized.Name, false);
                await _urlRecordService.SaveSlugAsync(festival, seName, localized.LanguageId);
            }
        }

        public virtual async Task<IActionResult> Edit(int id, bool showtour = false)
        {
            //Check permissions
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageFestivals))
                return AccessDeniedView();

            var festival = await _festivalService.GetFestivalByIdAsync(id);
            if (festival == null)
                return RedirectToAction("List");

            //prepare model
            var model = await _festivalModelFactory.PrepareFestivalModelAsync(null, festival);

            //show configuration tour
            if (showtour)
            {
                var hideCard = await _genericAttributeService.GetAttributeAsync<bool>(await _workContext.GetCurrentCustomerAsync(), SiteGeekCustomerDefaults.HideConfigurationStepsAttribute);
                var closeCard = await _genericAttributeService.GetAttributeAsync<bool>(await _workContext.GetCurrentCustomerAsync(), SiteGeekCustomerDefaults.CloseConfigurationStepsAttribute);

                if (!hideCard && !closeCard)
                    ViewBag.ShowTour = true;
            }
            model.FestivalProductSearchModel.SetGridPageSize();
            return View(model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        [FormValueRequired("save", "save-continue")]
        public virtual async Task<IActionResult> Edit(FestivalModel model, bool continueEditing)
        {
            //Check perrmission
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageFestivals))
                return AccessDeniedView();

            var festival = await _festivalService.GetFestivalByIdAsync(model.Id);
            string beforeFestivalName = festival.Name;
            if (festival == null)
                return RedirectToAction("List");

            if (ModelState.IsValid)
            {
                festival = model.ToEntity(festival);
                festival.EndDate = _dateTimeHelper.ConvertToUtcTime(model.EndDate);
                festival.StartDate = _dateTimeHelper.ConvertToUtcTime(model.StartDate);
                await _festivalService.UpdateAsync(festival);
                await SaveProductAclAsync(festival, model);

                //search engine name
                model.SeName = await _urlRecordService.ValidateSeNameAsync(festival, model.SeName, festival.Name, true);
                await _urlRecordService.SaveSlugAsync(festival, model.SeName, 0);

                //locales
                await UpdateLocalesAsync(festival, model);

                //activity log
                await _customerActivityService.InsertActivityAsync("Edit",
                    string.Format(await _localizationService.GetResourceAsync("ActivityLog.Edit"), festival.Id), festival);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Configuration.Festivals.Updated"));

                return continueEditing ? RedirectToAction("Edit", new { id = festival.Id }) : RedirectToAction("List");
            }

            //prepare model
            model = await _festivalModelFactory.PrepareFestivalModelAsync(model, festival);

            //if we got this far, something failed, redisplay form
            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> Delete(int id)
        {
            //Check permissions
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageFestivals))
                return AccessDeniedView();

            //try to get an email account with the specified id
            var festival = await _festivalService.GetFestivalByIdAsync(id);
            if (festival == null)
                return RedirectToAction("List");

            try
            {
                var result = await _festivalService.DeleteFestivalAsync(festival);
                if (result.Item1)
                {
                    //activity log
                    await _customerActivityService.InsertActivityAsync("DeleteFestival",
                        string.Format(await _localizationService.GetResourceAsync("ActivityLog.DeleteFestival"), festival.Name), festival);

                    await _festivalService.DeleteBulkFestivalItemsAsync(x => x.FestivalId == id);

                    _notificationService.SuccessNotification(await _localizationService.GetResourceAsync(result.Item2));
                    //return RedirectToAction("List");
                    return Json(null);
                }
                else
                {
                    _notificationService.ErrorNotification(await _localizationService.GetResourceAsync(result.Item2));
                    return RedirectToAction("Edit", new { id = festival.Id });
                }
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);
                return RedirectToAction("Edit", new { id = festival.Id });
            }
        }

        public virtual async Task<IActionResult> FestivalItemAddPopup()
        {
            //Check permissions
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageFestivals))
                return AccessDeniedView();

            //prepare model
            var model = await _festivalModelFactory.PrepareAddFestivalProductSearchModelAsync(new AddFestivalProductSearchModel());

            return View(model);
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public virtual async Task<IActionResult> FestivalItemAddPopup([FromBody] AddFestivalItemModel addFestivalItemModel)
        {
            //Check permissions
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageFestivals))
                return AccessDeniedView();

            var festivalItems = new List<FestivalItem>();

            //Get the existing festival items of the current festival
            var existingFestivalItems = await _festivalService.GetFestivalItemsByFestivalIdAsync(addFestivalItemModel.FestivalId);

            //Chek festival items validation
            foreach (var item in addFestivalItemModel.Items)
            {
                //Check if the given item is product or a combination
                if (item.IsCombination)
                {
                    //Check festival item validation
                    if (!await _festivalService.IsItemValid(item.Id, addFestivalItemModel.FestivalId, "Combination"))
                        continue;

                    var combination = await _productAttributeService.GetProductAttributeCombinationByIdAsync(item.Id);

                    var combinationSkuProduct = await _productService.GetProductByIdAsync(combination.ProductId);

                    var xmlAttributes = await _productAttributeParser.ParseProductAttributeValuesAsync(combination.AttributesXml);

                    string productName = combinationSkuProduct.Name;

                    foreach (var xmlAttribute in xmlAttributes)
                    {
                        productName = productName + " -- " + xmlAttribute.Name;
                    }

                    //Check product festival items for items that have the same id as the combination's product id
                    if (existingFestivalItems.Any(_ => _.ItemId == combination.ProductId && _.ItemName == "Product"))
                    {
                        _notificationService.WarningNotification(string.Format(await _localizationService.GetResourceAsync("Admin.Festival.FestivalItems.ProductOfCombinationExists"), productName));
                        continue;
                    }

                    var festivalItemExistsInOtherFestivalName = await _festivalService.FestivalItemsExistsInOtherFestival(combination.Id, addFestivalItemModel.FestivalId);

                    if (!string.IsNullOrWhiteSpace(festivalItemExistsInOtherFestivalName))
                    {
                        _notificationService.WarningNotification(string.Format(await _localizationService.GetResourceAsync("Admin.Festival.FestivalItems.CombinationExistsInOtherFestival"), productName, festivalItemExistsInOtherFestivalName));
                        continue;
                    }
                }
                else
                {
                    //Check festival item validation
                    if (!await _festivalService.IsItemValid(item.Id, addFestivalItemModel.FestivalId, "Product"))
                        continue;

                    var product = await _productService.GetProductByIdAsync(item.Id);

                    //Check combination festival items for items that contain any ids of the product's combination ids : till line: 487
                    var combinations = await _productAttributeService.GetAllProductAttributeCombinationsAsync(product.Id);

                    //Parent products cannot be added to festival
                    if (combinations.Any())
                    {
                        _notificationService.WarningNotification(string.Format(await _localizationService.GetResourceAsync("Admin.Festival.FestivalItems.ParentProductsCannotBeAdded"), product.Id));
                        continue;
                    }

                    var festivalItemExistsInOtherFestivalName = await _festivalService.FestivalItemsExistsInOtherFestival(product.Id, addFestivalItemModel.FestivalId);

                    if (!string.IsNullOrEmpty(festivalItemExistsInOtherFestivalName))
                    {
                        _notificationService.WarningNotification(string.Format(await _localizationService.GetResourceAsync("Admin.Festival.FestivalItems.ProductExistsInOtherFestival"), product.Id, festivalItemExistsInOtherFestivalName));
                        continue;
                    }
                }

                festivalItems.Add(new FestivalItem
                {
                    FestivalId = addFestivalItemModel.FestivalId,
                    ItemId = item.Id,
                    Price = item.Price,
                    ItemName = (item.IsCombination) ? "Combination" : "Product"
                });

            }

            //Insert festival items
            if (festivalItems.Count > 0)
            {
                //Insertion
                await _festivalService.InsertBulkFestivalItemsAsync(festivalItems);

                //Add activity log based on item name
                foreach (var item in festivalItems)
                {
                    if (item.ItemName == "Product")
                    {
                        //Fetch product
                        var product = await _productService.GetProductByIdAsync(item.ItemId);
                        await _customerActivityService.InsertActivityAsync("AddToProductFestival",
                        string.Format(await _localizationService.GetResourceAsync("ActivityLog.AddProductToFestival"), product.Name), festivalItems.FirstOrDefault());
                    }
                    else
                    {
                        //Fetch combination
                        var combination = await _productAttributeService.GetProductAttributeCombinationByIdAsync(item.ItemId);
                        await _customerActivityService.InsertActivityAsync("AddToSkuFestival",
                        string.Format(await _localizationService.GetResourceAsync("ActivityLog.AddSkuToFestival"), combination.Sku), festivalItems.FirstOrDefault());
                    }
                }
            }

            //ViewBag.RefreshPage = true;

            //return View(new AddFestivalProductSearchModel());

            return Ok(new { success = true });
        }


        [HttpPost]
        public virtual async Task<IActionResult> FestivalItemAddPopupList(AddFestivalProductSearchModel searchModel)
        {
            //Check permissions
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageFestivals))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _festivalModelFactory.PrepareAddFestivalItemListModelAsync(searchModel);

            return Json(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> FestivalItemsList(FestivalProductSearchModel searchModel)
        {
            //Chek prmission
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageFestivals))
                return await AccessDeniedDataTablesJson();

            //try to get a festival with the festival id
            var festival = await _festivalService.GetFestivalByIdAsync(searchModel.FestivalId) ?? throw new ArgumentException("No discount found with the specified id");

            //Set search model festival id
            searchModel.FestivalId = festival.Id;

            //prepare model
            var model = await _festivalModelFactory.PrepareFestivalItemListModelAsync(searchModel);

            return Json(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> UpdateFestivalItemPrice(FestivalModel model)
        {
            //Check permissions
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageFestivals))
                return AccessDeniedView();

            //Get festival item
            var festivalItem = await _festivalService.GetFestivalItemByIdAsync(model.Id);

            //Check if entered price is with % or not
            if (model.Price.Contains('%'))
            {
                try
                {
                    //Check item name : Product or Combination
                    if (festivalItem.ItemName == "Product")
                    {
                        //Set price based on %
                        int percent = Convert.ToInt32(model.Price.Replace("%", ""));
                        var product = await _productService.GetProductByIdAsync(festivalItem.ItemId);
                        decimal discountedPrice = product.Price - ((product.Price * percent) / 100);
                        model.Price = discountedPrice.ToString("G29");
                    }
                    else
                    {
                        //Set price based on %
                        int percent = Convert.ToInt32(model.Price.Replace("%", ""));
                        var combination = await _productService.GetCombinationByIdAsync(festivalItem.ItemId);
                        if (combination.OverriddenPrice.HasValue)
                        {
                            decimal discountedPrice = combination.OverriddenPrice.Value - ((combination.OverriddenPrice.Value * percent) / 100);
                            model.Price = discountedPrice.ToString("G29");
                        }
                    }
                }
                catch
                {
                    throw new NullReferenceException("enter real number");
                }
            }

            //If priuce does not contain % then set the price value
            festivalItem.Price = Convert.ToDecimal(model.Price.Trim());

            //Update festival item
            await _festivalService.UpdateFestivalItemAsync(festivalItem);

            return new NullJsonResult();
        }

        [HttpPost]
        public virtual async Task<IActionResult> DeleteFestivalItem(int id)
        {
            //Check permissions
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageFestivals))
                return AccessDeniedView();

            //try to get a related item with the specified id
            var festivalItem = await _festivalService.GetFestivalItemByIdAsync(id) ?? throw new ArgumentException("No related item found with the specified id");

            //Get festival
            var festival = await _festivalService.GetFestivalByIdAsync(festivalItem.FestivalId);

            //Set item id and item name
            var itemId = festivalItem.ItemId;
            var itemName = festivalItem.ItemName;

            //Delete all festival items of the given festival
            await _festivalService.DeleteBulkFestivalItemsAsync(x => x.Id == id);

            //Activity log based on item name : Product or Combination
            if (itemName == "Product")
            {
                //Fetch product
                var product = await _productService.GetProductByIdAsync(itemId);
                await _customerActivityService.InsertActivityAsync("AddToProductFestival",
                string.Format(await _localizationService.GetResourceAsync("ActivityLog.DeleteFestivalProduct"), product.Name), festival);
            }
            else
            {
                //Fetch combination
                var combination = await _productAttributeService.GetProductAttributeCombinationByIdAsync(itemId);
                await _customerActivityService.InsertActivityAsync("AddToSkuFestival",
                string.Format(await _localizationService.GetResourceAsync("ActivityLog.DeleteFestivalCombination"), combination.Sku), festival);
            }

            return new NullJsonResult();
        }

        [HttpPost]
        public virtual async Task<IActionResult> DeleteSelectedFestivalItems(ICollection<int> selectedIds)
        {
            //Check permissions
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageFestivals))
                return AccessDeniedView();

            //Get festival items by id
            var festivalItems = await _festivalService.GetFestivalItemsByIdsAsync(selectedIds.ToArray());

            //Delete the selected festival items
            await _festivalService.DeleteFestivalItemsAsync(festivalItems);

            return new NullJsonResult();
        }

        [HttpPost, ActionName("ExportPriceToExcel")]
        [FormValueRequired("exportpriceexcel-all")]
        public virtual async Task<IActionResult> ExportPriceExcelAll(int festivalId)
        {
            //Check permissions
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageFestivals))
                return AccessDeniedView();

            //Get festival items
            var festivalItems = await _festivalService.GetFestivalItemsByFestivalIdAsync(festivalId);

            //Get colors list to use in advance in GenerateFestivalExcelItemAsync method
            var colorsList = await _productAttributeService.GetPredefinedProductAttributeValuesAsync(1);

            try
            {
                //Generate GenerateFestivalExcelItems
                var festivalItemsToXLSX = festivalItems.SelectAwait(async item =>
                {
                    return await GenerateFestivalExcelItemAsync(item, colorsList);
                });

                var festivalItemsToXLSXList = await festivalItemsToXLSX.ToListAsync();

                var bytes = await _exportManager.ExportFestivalItemsPriceToXlsxAsync(festivalItemsToXLSXList);

                return File(bytes, MimeTypes.TextXlsx, "FestivalItems.xlsx");
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);

                return RedirectToAction("List");
            }
        }

        [HttpPost]
        public virtual async Task<IActionResult> ExportPriceExcelSelected(string selectedIds)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageFestivals))
                return AccessDeniedView();

            List<string> lstIds = selectedIds.Split(',').ToList();
            var ids = lstIds.Select(x => Convert.ToInt32(x)).ToArray();

            var festivalItems = await _festivalService.GetFestivalItemsByIdsAsync(ids);

            var colorsList = await _productAttributeService.GetPredefinedProductAttributeValuesAsync(1);

            try
            {
                var festivalItemsToXLSX = festivalItems.SelectAwait(async item =>
                {
                    return await GenerateFestivalExcelItemAsync(item, colorsList);
                });

                var festivalItemsToXLSXList = await festivalItemsToXLSX.ToListAsync();

                var bytes = await _exportManager.ExportFestivalItemsPriceToXlsxAsync(festivalItemsToXLSXList);

                return File(bytes, MimeTypes.TextXlsx, "FestivalItemsSelected.xlsx");
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);

                return RedirectToAction("List");
            }
        }

        [HttpPost]
        public virtual async Task<IActionResult> ImportExcelFestivalItems(IFormFile importpriceexcelfile, int currentFestivalId)
        {
            //Check permissions
            var errorMessage = new List<string>();
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageFestivals))
                return AccessDeniedView();

            try
            {
                //Chekc if import file has been uploaded
                if (importpriceexcelfile != null && importpriceexcelfile.Length > 0)
                {
                    await _importManager.ImportFestivalItemsFromXlsxAsync(importpriceexcelfile.OpenReadStream(), currentFestivalId);
                }
                else
                {
                    _notificationService.ErrorNotification(await _localizationService.GetResourceAsync("Admin.Common.UploadFile"));

                    return RedirectToAction("List");
                }

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Festival.FestivalItems.Imported"));

                return RedirectToAction("Edit", new { id = currentFestivalId });
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);

                return RedirectToAction("Edit", new { id = currentFestivalId });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SendNotificationToCustomer(FestivalModel festivalModel, IFormFile importexcelfile)
        {
            var phoneNumbers = new List<string>();

            if (importexcelfile != null && importexcelfile.Length > 0)
            {
                var excelResult = await _importManager.ImportPhonenumbersFromXlsxAsync(importexcelfile.OpenReadStream());
                phoneNumbers.AddRange(excelResult);
            }


            var lines = festivalModel.SMSPhonenumbers.Split(Environment.NewLine);

            foreach (var line in lines)
            {
                var trimLine = line.Trim();
                phoneNumbers.AddRange(trimLine.Split(','));
            }
            if (phoneNumbers != null)
            {
                foreach (var item in phoneNumbers.ToList())
                {
                    if (String.IsNullOrEmpty(item))
                        phoneNumbers.Remove(item);
                }
            }
            //var phoneNumbers = festivalModel.SMSPhonenumbers.Split(',').ToList();

            if (festivalModel.SelectedCustomerRoleIdsForSms != null)
            {
                var phonenumberByCustomerRole = new List<Customer>();
                foreach (var roleItem in festivalModel.SelectedCustomerRoleIdsForSms)
                {
                    var customers = await _customerService.GetAllCustomersInRoleByRoleId(roleItem);
                    foreach (var customer in customers)
                    {
                        if (!string.IsNullOrEmpty(customer.Username) && !phonenumberByCustomerRole.Select(c => c.Id).Contains(customer.Id))
                        {
                            phonenumberByCustomerRole.Add(customer);
                        }
                    }
                }
                phoneNumbers.AddRange(phonenumberByCustomerRole.Select(c => c.Username));
            }
            var sanitizedPhonenumbers = new List<string>();
            foreach (var item in phoneNumbers.Distinct())
            {
                bool isValid = true;
                if (!CommonHelper.IsValidMobile(item))
                    isValid = false;
                if (!CommonHelper.IsValidPhoneNumber(item))
                    isValid = false;
                if (sanitizedPhonenumbers.Contains(item))
                    isValid = false;

                if (isValid)
                    sanitizedPhonenumbers.Add(item);
            }

            await _workflowSMSService.AddFestivalToQueuedSMS(sanitizedPhonenumbers, festivalModel.TextMessage);
            _notificationService.SuccessNotification
                (await _localizationService.GetResourceAsync
                ("Admin.Festival.SendNotificationToCustomer.SuccessNotification"));

            return RedirectToAction("Edit", new { id = festivalModel.Id });
        }

        /// <summary>
        /// Generate FestivalExcelItem to use in export as excel service
        /// </summary>
        /// <param name="item"></param>
        /// <param name="colorsList"></param>
        /// <returns></returns>
        private async Task<FestivalExcelItem> GenerateFestivalExcelItemAsync(FestivalItem item, IList<PredefinedProductAttributeValue> colorsList)
        {
            var festivalExcelItemModel = new FestivalExcelItem();

            //Set price and itemId
            festivalExcelItemModel.Id = item.Id;
            festivalExcelItemModel.ItemId = item.ItemId;
            festivalExcelItemModel.FestivalPrice = item.Price;

            //Check whether it's a product or a combination 
            if (item.ItemName == "Product")
            {
                var product = await _productService.GetProductByIdAsync(item.ItemId);
                string productName = await _urlRecordService.GetSeNameAsync(product, 0, true, false);

                var color = colorsList.FirstOrDefault(c => c.ColorCode == product.Color)?.Name;
                var guarantyName = (product.GuarantyId.HasValue) ? (await _guarantyService.GetGuarantyByIdAsync(product.GuarantyId.Value)).Name : string.Empty;

                if (!string.IsNullOrEmpty(color))
                    productName += " -- " + color;

                if (!string.IsNullOrEmpty(guarantyName))
                    productName += " -- " + guarantyName;

                festivalExcelItemModel.Name = productName;
                festivalExcelItemModel.Type = string.Format(await _localizationService.GetResourceAsync("admin.festivalitem.types.Product"));
                festivalExcelItemModel.Sku = product.Sku;
                festivalExcelItemModel.Gtin = product.Gtin;
            }
            else
            {
                var combination = await _productService.GetCombinationByIdAsync(item.ItemId);

                var combinationSkuProduct = await _productService.GetProductByIdAsync(combination.ProductId);

                var xmlAttributes = await _productAttributeParser.ParseProductAttributeValuesAsync(combination.AttributesXml);

                string productName = combinationSkuProduct.Name;

                foreach (var xmlAttribute in xmlAttributes)
                {
                    productName = productName + " -- " + xmlAttribute.Name;
                }

                festivalExcelItemModel.Name = productName;
                festivalExcelItemModel.Type = string.Format(await _localizationService.GetResourceAsync("admin.festivalitem.types.Combination"));
                festivalExcelItemModel.Sku = combination.Sku;
                festivalExcelItemModel.Gtin = combination.Gtin;
            }

            return festivalExcelItemModel;
        }
        #endregion
    }
}
