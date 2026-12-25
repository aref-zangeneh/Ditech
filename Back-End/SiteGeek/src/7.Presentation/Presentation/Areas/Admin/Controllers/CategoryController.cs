using Application.Catalog.Interfaces;
using Application.Common.Interfaces;
using Application.Configuration;
using Application.Customers.Interfaces;
using Application.Discounts.Interfaces;
using Application.ExportImport;
using Application.Localization.Interfaces;
using Application.Logging;
using Application.Media.Interfaces;
using Application.Messages.Interfaces;
using Application.Security;
using Application.Seo;
using Application.Stores;
using Domain;
using Domain.Entities.Catalog;
using Domain.Entities.Discounts;
using Domain.Entities.Discounts.Enums;
using Domain.Interfaces.Infrastructure;
using Framework.Controllers;
using Framework.Mvc;
using Framework.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Presentation.Areas.Admin.Factories;
using Presentation.Areas.Admin.Infrastructure.Mapper.Extensions;
using Presentation.Areas.Admin.Models.Catalog;
using Presentation.Areas.Admin.Services;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using SharedKernel;
using SharedKernel.Defaults;
using SharedKernel.Extensions.Data;
using System.Text;

namespace Presentation.Areas.Admin.Controllers
{
    public partial class CategoryController : BaseAdminController
    {
        #region Fields

        private readonly IAclService _aclService;
        private readonly ICategoryModelFactory _categoryModelFactory;
        private readonly ICategoryService _categoryService;
        private readonly ICustomerActivityService _customerActivityService;
        private readonly ICustomerService _customerService;
        private readonly IDiscountService _discountService;
        private readonly IExportManager _exportManager;
        private readonly IImportManager _importManager;
        private readonly ILocalizationService _localizationService;
        private readonly ILocalizedEntityService _localizedEntityService;
        private readonly INotificationService _notificationService;
        private readonly IPermissionService _permissionService;
        private readonly IPictureService _pictureService;
        private readonly IProductService _productService;
        private readonly IStaticCacheManager _staticCacheManager;
        private readonly IStoreMappingService _storeMappingService;
        private readonly IStoreService _storeService;
        private readonly IUrlRecordService _urlRecordService;
        private readonly IWorkContext _workContext;
        private readonly ISettingService _settingService;
        private readonly ISpecificationAttributeService _specificationAttributeService;
        private readonly IGenericAttributeService _genericAttributeService;

        #endregion

        #region Ctor

        public CategoryController(IAclService aclService,
            ICategoryModelFactory categoryModelFactory,
            ICategoryService categoryService,
            ICustomerActivityService customerActivityService,
            ICustomerService customerService,
            IDiscountService discountService,
            IExportManager exportManager,
            IImportManager importManager,
            ILocalizationService localizationService,
            ILocalizedEntityService localizedEntityService,
            INotificationService notificationService,
            IPermissionService permissionService,
            IPictureService pictureService,
            IProductService productService,
            IStaticCacheManager staticCacheManager,
            IStoreMappingService storeMappingService,
            IStoreService storeService,
            IUrlRecordService urlRecordService,
            IWorkContext workContext,
            ISettingService settingService, ISpecificationAttributeService specificationAttributeService, IGenericAttributeService genericAttributeService)
        {
            _aclService = aclService;
            _categoryModelFactory = categoryModelFactory;
            _categoryService = categoryService;
            _customerActivityService = customerActivityService;
            _customerService = customerService;
            _discountService = discountService;
            _exportManager = exportManager;
            _importManager = importManager;
            _localizationService = localizationService;
            _localizedEntityService = localizedEntityService;
            _notificationService = notificationService;
            _permissionService = permissionService;
            _pictureService = pictureService;
            _productService = productService;
            _staticCacheManager = staticCacheManager;
            _storeMappingService = storeMappingService;
            _storeService = storeService;
            _urlRecordService = urlRecordService;
            _workContext = workContext;
            _settingService = settingService;
            _specificationAttributeService = specificationAttributeService;
            _genericAttributeService = genericAttributeService;
        }

        #endregion

        #region Utilities

        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task UpdateLocalesAsync(Category category, CategoryModel model)
        {
            foreach (var localized in model.Locales)
            {
                await _localizedEntityService.SaveLocalizedValueAsync(category,
                    x => x.Name,
                    localized.Name,
                    localized.LanguageId);

                await _localizedEntityService.SaveLocalizedValueAsync(category,
                    x => x.Description,
                    localized.Description,
                    localized.LanguageId);

                await _localizedEntityService.SaveLocalizedValueAsync(category,
                    x => x.MetaKeywords,
                    localized.MetaKeywords,
                    localized.LanguageId);

                await _localizedEntityService.SaveLocalizedValueAsync(category,
                    x => x.MetaDescription,
                    !string.IsNullOrEmpty(localized.MetaDescription) ?
                    localized.MetaDescription :
                    category.Description,
                    localized.LanguageId);

                await _localizedEntityService.SaveLocalizedValueAsync(category,
                    x => x.MetaTitle,
                    !string.IsNullOrEmpty(localized.MetaTitle) ?
                    localized.MetaTitle :
                    category.Name,
                    localized.LanguageId);

                //search engine name
                var seName = await _urlRecordService.ValidateSeNameAsync(category, localized.SeName, localized.Name, false);
                await _urlRecordService.SaveSlugAsync(category, seName, localized.LanguageId);
            }
        }

        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task UpdatePictureSeoNamesAsync(Category category)
        {
            var picture = await _pictureService.GetPictureByIdAsync(category.PictureId);
            if (picture != null)
                await _pictureService.SetSeoFilenameAsync(picture.Id, await _pictureService.GetPictureSeNameAsync(category.Name));
        }

        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task SaveCategoryAclAsync(Category category, CategoryModel model)
        {
            category.SubjectToAcl = model.SelectedCustomerRoleIds.Any();
            await _categoryService.UpdateCategoryAsync(category);

            var existingAclRecords = await _aclService.GetAclRecordsAsync(category);
            var allCustomerRoles = await _customerService.GetAllCustomerRolesAsync(true);
            foreach (var customerRole in allCustomerRoles)
            {
                if (model.SelectedCustomerRoleIds.Contains(customerRole.Id))
                {
                    //new role
                    if (existingAclRecords.Count(acl => acl.CustomerRoleId == customerRole.Id) == 0)
                        await _aclService.InsertAclRecordAsync(category, customerRole.Id);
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

        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task SaveStoreMappingsAsync(Category category, CategoryModel model)
        {
            category.LimitedToStores = model.SelectedStoreIds.Any();
            await _categoryService.UpdateCategoryAsync(category);

            var existingStoreMappings = await _storeMappingService.GetStoreMappingsAsync(category);
            var allStores = await _storeService.GetAllStoresAsync();
            foreach (var store in allStores)
            {
                if (model.SelectedStoreIds.Contains(store.Id))
                {
                    //new store
                    if (existingStoreMappings.Count(sm => sm.StoreId == store.Id) == 0)
                        await _storeMappingService.InsertStoreMappingAsync(category, store.Id);
                }
                else
                {
                    //remove store
                    var storeMappingToDelete = existingStoreMappings.FirstOrDefault(sm => sm.StoreId == store.Id);
                    if (storeMappingToDelete != null)
                        await _storeMappingService.DeleteStoreMappingAsync(storeMappingToDelete);
                }
            }
        }

        #endregion

        #region List

        public virtual IActionResult Index()
        {
            return RedirectToAction("List");
        }

        public virtual async Task<IActionResult> List()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCategories))
                return AccessDeniedView();

            //prepare model
            var model = await _categoryModelFactory.PrepareCategorySearchModelAsync(new CategorySearchModel());

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> List(CategorySearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCategories))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _categoryModelFactory.PrepareCategoryListModelAsync(searchModel);

            return Json(model);
        }

        #endregion

        #region Create / Edit / Delete

        public virtual async Task<IActionResult> Create()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCategories))
                return AccessDeniedView();

            //prepare model
            var model = await _categoryModelFactory.PrepareCategoryModelAsync(new CategoryModel(), null);

            return View(model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        public virtual async Task<IActionResult> Create(CategoryModel model, bool continueEditing)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCategories))
                return AccessDeniedView();

            if (ModelState.IsValid)
            {
                var category = model.ToEntity<Category>();

                if (string.IsNullOrEmpty(category.Description))
                    category.Description = string.Empty;
                if (string.IsNullOrEmpty(category.AdminComment))
                    category.AdminComment = string.Empty;

                category.CreatedOnUtc = DateTime.UtcNow;
                category.UpdatedOnUtc = DateTime.UtcNow;
                await _categoryService.InsertCategoryAsync(category);

                //search engine name
                model.SeName = await _urlRecordService.ValidateSeNameAsync(category, model.SeName, category.Name, true);
                await _urlRecordService.SaveSlugAsync(category, model.SeName, 0);

                //locales
                await UpdateLocalesAsync(category, model);
                category.MetaDescription = string.IsNullOrEmpty(category.MetaDescription) ?
                    category.Description :
                    category.MetaDescription;

                category.MetaTitle = string.IsNullOrEmpty(category.MetaTitle) ?
                    category.Name :
                    category.MetaTitle;

                //discounts
                var allDiscounts = await _discountService.GetAllDiscountsAsync(DiscountType.AssignedToCategories, showHidden: true);
                foreach (var discount in allDiscounts)
                {
                    if (model.SelectedDiscountIds != null && model.SelectedDiscountIds.Contains(discount.Id))
                        await _categoryService.InsertDiscountCategoryMappingAsync(new DiscountCategoryMapping { DiscountId = discount.Id, EntityId = category.Id });
                }

                await _categoryService.UpdateCategoryAsync(category);

                //update picture seo file name
                await UpdatePictureSeoNamesAsync(category);

                //ACL (customer roles)
                await SaveCategoryAclAsync(category, model);

                //stores
                await SaveStoreMappingsAsync(category, model);
                await ShowInHomepageSetting(model, category);
                //activity log
                await _customerActivityService.InsertActivityAsync("AddNewCategory",
                    string.Format(await _localizationService.GetResourceAsync("ActivityLog.AddNewCategory"), category.Name), category);

                if ((!string.IsNullOrEmpty(model.CategoryNote)))
                {
                    await _genericAttributeService.SaveAttributeAsync(category, SiteGeekCategoryDefaults.CategoryNotes, model.CategoryNote.Replace("\r\n", ","));
                }

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Catalog.Categories.Added"));

                if (!continueEditing)
                    return RedirectToAction("List");

                return RedirectToAction("Edit", new { id = category.Id });
            }

            //prepare model
            model = await _categoryModelFactory.PrepareCategoryModelAsync(model, null, true);

            //if we got this far, something failed, redisplay form
            return View(model);
        }

        public virtual async Task ShowInHomepageSetting(CategoryModel model, Category category)
        {
            var newhomepageheaderlist = await _settingService.GetSettingByKeyAsync<List<int>>("CustomCategoryShortcut.HomepageHeaderTop") ?? new List<int>();
            var newhomepagetoplist = await _settingService.GetSettingByKeyAsync<List<int>>("CustomCategoryShortcut.HomepageSectionTop") ?? new List<int>();
            var newhomepagemidlist = await _settingService.GetSettingByKeyAsync<List<int>>("CustomCategoryShortcut.HomepageSectionMid") ?? new List<int>();
            var newhomepagebuttomlist = await _settingService.GetSettingByKeyAsync<List<int>>("CustomCategoryShortcut.HomepageSectionBottom") ?? new List<int>();
            var newHomepageTopCategorieslist = await _settingService.GetSettingByKeyAsync<List<int>>("CommonSettings.HomepageTopCategories") ?? new List<int>();
            var newHomepageBottomCategorieslist = await _settingService.GetSettingByKeyAsync<List<int>>("CommonSettings.HomepageBottomCategories") ?? new List<int>();

            if (model.ShowInHomepageHeaderSection && !newhomepageheaderlist.Contains(model.Id))
                newhomepageheaderlist.Add(model.Id);
            if (!model.ShowInHomepageHeaderSection && newhomepageheaderlist.Contains(model.Id))
                newhomepageheaderlist.Remove(model.Id);

            if (model.ShowInHomepageTopSection && !newhomepagetoplist.Contains(model.Id))
                newhomepagetoplist.Add(model.Id);
            if (!model.ShowInHomepageTopSection && newhomepagetoplist.Contains(model.Id))
                newhomepagetoplist.Remove(model.Id);

            if (model.ShowInHomepageMidSection && !newhomepagemidlist.Contains(model.Id))
                newhomepagemidlist.Add(model.Id);
            if (!model.ShowInHomepageMidSection && newhomepagemidlist.Contains(model.Id))
                newhomepagemidlist.Remove(model.Id);

            if (model.ShowInHomepageButtomSection && !newhomepagebuttomlist.Contains(model.Id))
                newhomepagebuttomlist.Add(model.Id);
            if (!model.ShowInHomepageButtomSection && newhomepagebuttomlist.Contains(model.Id))
                newhomepagebuttomlist.Remove(model.Id);

            if (model.ShowAsProductCategoryTop && !newHomepageTopCategorieslist.Contains(model.Id))
                newHomepageTopCategorieslist.Add(model.Id);
            if (!model.ShowAsProductCategoryTop && newHomepageTopCategorieslist.Contains(model.Id))
                newHomepageTopCategorieslist.Remove(model.Id);

            if (model.ShowAsProductCategoryBottom && !newHomepageBottomCategorieslist.Contains(model.Id))
                newHomepageBottomCategorieslist.Add(model.Id);
            if (!model.ShowAsProductCategoryBottom && newHomepageBottomCategorieslist.Contains(model.Id))
                newHomepageBottomCategorieslist.Remove(model.Id);

            await _settingService.SetSettingAsync("CustomCategoryShortcut.HomepageHeaderTop", newhomepageheaderlist);
            await _settingService.SetSettingAsync("CustomCategoryShortcut.HomepageSectionTop", newhomepagetoplist);
            await _settingService.SetSettingAsync("CustomCategoryShortcut.HomepageSectionMid", newhomepagemidlist);
            await _settingService.SetSettingAsync("CustomCategoryShortcut.HomepageSectionBottom", newhomepagebuttomlist);
            await _settingService.SetSettingAsync("CommonSettings.HomepageTopCategories", newHomepageTopCategorieslist);
            await _settingService.SetSettingAsync("CommonSettings.HomepageBottomCategories", newHomepageBottomCategorieslist);
        }

        public virtual async Task<IActionResult> Edit(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCategories))
                return AccessDeniedView();

            //try to get a category with the specified id
            var category = await _categoryService.GetCategoryByIdAsync(id);
            if (category == null || category.Deleted)
                return RedirectToAction("List");

            //prepare model
            var model = await _categoryModelFactory.PrepareCategoryModelAsync(null, category);

            return View(model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        public virtual async Task<IActionResult> Edit(CategoryModel model, bool continueEditing)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCategories))
                return AccessDeniedView();

            //try to get a category with the specified id
            var category = await _categoryService.GetCategoryByIdAsync(model.Id);
            if (category == null || category.Deleted)
                return RedirectToAction("List");

            if (ModelState.IsValid)
            {
                var prevPictureId = category.PictureId;

                //if parent category changes, we need to clear cache for previous parent category
                if (category.ParentCategoryId != model.ParentCategoryId)
                {
                    await _staticCacheManager.RemoveByPrefixAsync(SiteGeekCatalogDefaults.CategoriesByParentCategoryPrefix, category.ParentCategoryId);
                    await _staticCacheManager.RemoveByPrefixAsync(SiteGeekCatalogDefaults.CategoriesChildIdsPrefix, category.ParentCategoryId);
                }

                category = model.ToEntity(category);
                if (string.IsNullOrEmpty(category.Description))
                    category.Description = string.Empty;
                if (string.IsNullOrEmpty(category.AdminComment))
                    category.AdminComment = string.Empty;
                category.UpdatedOnUtc = DateTime.UtcNow;
                await _categoryService.UpdateCategoryAsync(category);

                //search engine name
                model.SeName = await _urlRecordService.ValidateSeNameAsync(category, model.SeName, category.Name, true);
                await _urlRecordService.SaveSlugAsync(category, model.SeName, 0);

                //locales
                await UpdateLocalesAsync(category, model);
                category.MetaDescription = string.IsNullOrEmpty(category.MetaDescription) ?
                    category.Description :
                    category.MetaDescription;

                category.MetaTitle = string.IsNullOrEmpty(category.MetaTitle) ?
                    category.Name :
                    category.MetaTitle;

                //discounts
                var allDiscounts = await _discountService.GetAllDiscountsAsync(DiscountType.AssignedToCategories, showHidden: true);
                foreach (var discount in allDiscounts)
                {
                    if (model.SelectedDiscountIds != null && model.SelectedDiscountIds.Contains(discount.Id))
                    {
                        //new discount
                        if (await _categoryService.GetDiscountAppliedToCategoryAsync(category.Id, discount.Id) is null)
                            await _categoryService.InsertDiscountCategoryMappingAsync(new DiscountCategoryMapping { DiscountId = discount.Id, EntityId = category.Id });
                    }
                    else
                    {
                        //remove discount
                        if (await _categoryService.GetDiscountAppliedToCategoryAsync(category.Id, discount.Id) is DiscountCategoryMapping mapping)
                            await _categoryService.DeleteDiscountCategoryMappingAsync(mapping);
                    }
                }

                await _categoryService.UpdateCategoryAsync(category);

                //delete an old picture (if deleted or updated)
                if (prevPictureId > 0 && prevPictureId != category.PictureId)
                {
                    var prevPicture = await _pictureService.GetPictureByIdAsync(prevPictureId);
                    if (prevPicture != null)
                        await _pictureService.DeletePictureAsync(prevPicture);
                }

                //update picture seo file name
                await UpdatePictureSeoNamesAsync(category);

                //ACL
                await SaveCategoryAclAsync(category, model);

                //stores
                await SaveStoreMappingsAsync(category, model);
                await ShowInHomepageSetting(model, category);

                //activity log
                //await _customerActivityService.InsertActivityAsync("EditCategory",
                //    string.Format(await _localizationService.GetResourceAsync("ActivityLog.EditCategory"), category.Name), category);

                string note = "";
                if ((!string.IsNullOrEmpty(model.CategoryNote)))
                {
                    note = model.CategoryNote.Replace("\r\n", ",");
                }
                await _genericAttributeService.SaveAttributeAsync(category, SiteGeekCategoryDefaults.CategoryNotes, note);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Catalog.Categories.Updated"));

                if (!continueEditing)
                    return RedirectToAction("List");

                return RedirectToAction("Edit", new { id = category.Id });
            }

            //prepare model
            model = await _categoryModelFactory.PrepareCategoryModelAsync(model, category, true);

            //if we got this far, something failed, redisplay form
            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> Delete(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCategories))
                return AccessDeniedView();

            //try to get a category with the specified id
            var category = await _categoryService.GetCategoryByIdAsync(id);
            if (category == null)
                return RedirectToAction("List");

            await _categoryService.DeleteCategoryAsync(category);

            //activity log
            await _customerActivityService.InsertActivityAsync("DeleteCategory",
                string.Format(await _localizationService.GetResourceAsync("ActivityLog.DeleteCategory"), category.Name), category);

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Catalog.Categories.Deleted"));

            return RedirectToAction("List");
        }

        [HttpPost]
        public virtual async Task<IActionResult> DeleteSelected(ICollection<int> selectedIds)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCategories))
                return AccessDeniedView();

            if (selectedIds != null)
            {
                await _categoryService.DeleteCategoriesAsync(await (await _categoryService.GetCategoriesByIdsAsync(selectedIds.ToArray())).WhereAwait(async p => await _workContext.GetCurrentVendorAsync() == null).ToListAsync());
            }

            return Json(new { Result = true });
        }

        #endregion

        #region Export / Import

        public virtual async Task<IActionResult> ExportXml()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCategories))
                return AccessDeniedView();

            try
            {
                var xml = await _exportManager.ExportCategoriesToXmlAsync();

                return File(Encoding.UTF8.GetBytes(xml), "application/xml", "categories.xml");
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);
                return RedirectToAction("List");
            }
        }

        public virtual async Task<IActionResult> ExportXlsx()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCategories))
                return AccessDeniedView();

            try
            {
                var universalExcel = HttpContext.RequestServices.GetRequiredService<IAdminUniversalExcelService>();
                var (bytes, fileName) = await universalExcel.ExportEntityAsync("category");

                return File(bytes, MimeTypes.TextXlsx, fileName);
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);
                return RedirectToAction("List");
            }
        }

        [HttpPost]
        public virtual async Task<IActionResult> ImportFromXlsx(IFormFile importexcelfile)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCategories))
                return AccessDeniedView();

            //a vendor cannot import categories
            if (await _workContext.GetCurrentVendorAsync() != null)
                return AccessDeniedView();

            var isAjax = string.Equals(Request.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.OrdinalIgnoreCase);

            try
            {
                if (importexcelfile == null || importexcelfile.Length == 0)
                {
                    var emptyMsg = await _localizationService.GetResourceAsync("Admin.Common.UploadFile");
                    if (isAjax)
                        return Json(new ExcelImportReport { EntityKey = "category", EntityTitle = "دسته‌بندی‌ها", Success = false, Message = emptyMsg });
                    _notificationService.ErrorNotification(emptyMsg);
                    return RedirectToAction("List");
                }

                await using var ms = new MemoryStream();
                await importexcelfile.CopyToAsync(ms);
                ms.Position = 0;

                var universalExcel = HttpContext.RequestServices.GetRequiredService<IAdminUniversalExcelService>();
                var report = await universalExcel.ImportEntityAsync("category", ms);

                if (isAjax)
                    return Json(report);

                TempData["DaitechExcelImportReport"] = JsonConvert.SerializeObject(report);
                if (report.ErrorCount == 0 && report.SuccessCount > 0)
                    _notificationService.SuccessNotification(report.Message);
                else if (report.SuccessCount > 0)
                    _notificationService.WarningNotification(report.Message);
                else
                    _notificationService.ErrorNotification(report.Message);

                return RedirectToAction("List");
            }
            catch (Exception exc)
            {
                if (isAjax)
                    return Json(new ExcelImportReport { EntityKey = "category", EntityTitle = "دسته‌بندی‌ها", Success = false, Message = exc.Message });
                await _notificationService.ErrorNotificationAsync(exc);
                return RedirectToAction("List");
            }
        }

        #endregion

        #region Products

        [HttpPost]
        public virtual async Task<IActionResult> ProductList(CategoryProductSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCategories))
                return await AccessDeniedDataTablesJson();

            //try to get a category with the specified id
            var category = await _categoryService.GetCategoryByIdAsync(searchModel.CategoryId)
                ?? throw new ArgumentException("No category found with the specified id");

            //prepare model
            var model = await _categoryModelFactory.PrepareCategoryProductListModelAsync(searchModel, category);

            return Json(model);
        }

        public virtual async Task<IActionResult> ProductUpdate(CategoryProductModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCategories))
                return AccessDeniedView();

            //try to get a product category with the specified id
            var productCategory = await _categoryService.GetProductCategoryByIdAsync(model.Id)
                ?? throw new ArgumentException("No product category mapping found with the specified id");

            //fill entity from product
            productCategory = model.ToEntity(productCategory);
            await _categoryService.UpdateProductCategoryAsync(productCategory);

            return new NullJsonResult();
        }

        public virtual async Task<IActionResult> ProductDelete(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCategories))
                return AccessDeniedView();

            //try to get a product category with the specified id
            var productCategory = await _categoryService.GetProductCategoryByIdAsync(id)
                ?? throw new ArgumentException("No product category mapping found with the specified id", nameof(id));

            await _categoryService.DeleteProductCategoryAsync(productCategory);

            return new NullJsonResult();
        }

        public virtual async Task<IActionResult> AttributeCategoryDelete(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCategories))
                return AccessDeniedView();

            //try to get a product category with the specified id
            var productCategory = await _categoryService.GetAttriuteCategoryByIdAsync(id)
                ?? throw new ArgumentException("No product category mapping found with the specified id", nameof(id));

            await _categoryService.DeleteAttributeCategoryAsync(productCategory);

            return new NullJsonResult();
        }

        public virtual async Task<IActionResult> ProductAddPopup(int categoryId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCategories))
                return AccessDeniedView();

            //prepare model
            var model = await _categoryModelFactory.PrepareAddProductToCategorySearchModelAsync(new AddProductToCategorySearchModel());

            return View(model);
        }

        public virtual async Task<IActionResult> AttributeGroupAddPopup(int categoryId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCategories))
                return AccessDeniedView();

            //prepare model
            var model = await _categoryModelFactory.PrepareAddProductToCategorySearchModelAsync(new AddProductToCategorySearchModel());

            return View("AttributeGroupAddPopup", new AddAttributeGroupToCategorySearchModel());
        }

        [HttpPost]
        public virtual async Task<IActionResult> AttributeGroupAddPopupList(AddAttributeGroupToCategorySearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCategories))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _categoryModelFactory.PrepareAddAttributeCategoryToCategoryListModelAsync(searchModel);

            return Json(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> ProductAddPopupList(AddProductToCategorySearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCategories))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _categoryModelFactory.PrepareAddProductToCategoryListModelAsync(searchModel);

            return Json(model);
        }

        [HttpPost]
        [FormValueRequired("save")]
        public virtual async Task<IActionResult> ProductAddPopup(AddProductToCategoryModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCategories))
                return AccessDeniedView();

            //get selected products
            var selectedProducts = await _productService.GetProductsByIdsAsync(model.SelectedProductIds.ToArray());
            if (selectedProducts.Any())
            {
                var existingProductCategories = await _categoryService.GetProductCategoriesByCategoryIdAsync(model.CategoryId, showHidden: true);
                foreach (var product in selectedProducts)
                {
                    //whether product category with such parameters already exists
                    if (_categoryService.FindProductCategory(existingProductCategories, product.Id, model.CategoryId) != null)
                        continue;

                    //insert the new product category mapping
                    await _categoryService.InsertProductCategoryAsync(new ProductCategory
                    {
                        CategoryId = model.CategoryId,
                        ProductId = product.Id,
                        IsFeaturedProduct = false,
                        DisplayOrder = 1
                    });
                }
            }

            ViewBag.RefreshPage = true;

            return View(new AddProductToCategorySearchModel());
        }

        [HttpPost]
        [FormValueRequired("save")]
        public virtual async Task<IActionResult> AttributeGroupAddPopup(AddAttributeGroupToCategoryModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCategories))
                return AccessDeniedView();

            //get selected products
            var attributeGroupsCategorys = await _specificationAttributeService.GetAttributeGroupByIdsAsync(model.SelectedAttributeCategoryIds.ToArray());
            if (attributeGroupsCategorys.Any())
            {
                var existingAttributeGroups = await _categoryService.GetAttributeCategoriesByCategoryIdAsync(model.CategoryId, showHidden: true);
                foreach (var group in attributeGroupsCategorys)
                {
                    //whether product category with such parameters already exists
                    var result = await _categoryService.FindAttributeCategory(existingAttributeGroups, group.Id, model.CategoryId);
                    if (result != null)
                        continue;

                    //insert the new product category mapping
                    await _categoryService.InsertAttributeCategoryAsync(new SpecificationAttributeCategory
                    {
                        CategoryId = model.CategoryId,
                        SpecificationAttributeGroupId = group.Id,
                        Deleted = false
                    });
                }
            }

            ViewBag.RefreshPage = true;

            return View(new AddAttributeGroupToCategorySearchModel());
        }

        #endregion


        [HttpPost]
        public virtual async Task<IActionResult> AttributeCategoryList(AttributeCategorySearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCategories))
                return await AccessDeniedDataTablesJson();

            //try to get a category with the specified id
            var category = await _categoryService.GetCategoryByIdAsync(searchModel.CategoryId)
                ?? throw new ArgumentException("No category found with the specified id");

            //prepare model
            var model = await _categoryModelFactory.PrepareAttributeCategoryListModelAsync(searchModel, category);

            return Json(model);
        }
    }
}