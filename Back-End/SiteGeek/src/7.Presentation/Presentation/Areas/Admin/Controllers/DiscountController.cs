using Application.Catalog.Interfaces;
using Application.Configuration;
using Application.Directory.Interfaces;
using Application.Discounts.Interfaces;
using Application.Localization.Interfaces;
using Application.Logging;
using Application.Messages.Interfaces;
using Application.Security;
using Domain;
using Domain.Entities.Discounts;
using Domain.Entities.Discounts.Enums;
using Domain.Interfaces.Persistence;
using Framework.Controllers;
using Framework.Mvc;
using Framework.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Routing;
using Presentation.Areas.Admin.Factories;
using Presentation.Areas.Admin.Infrastructure.Mapper.Extensions;
using Presentation.Areas.Admin.Models.Discounts;
using SharedKernel.Helpers;
using SharedKernel.Settings.Catalog;

namespace Presentation.Areas.Admin.Controllers
{
    public partial class DiscountController : BaseAdminController
    {
        #region Fields

        private readonly CatalogSettings _catalogSettings;
        private readonly ICategoryService _categoryService;
        private readonly ICustomerActivityService _customerActivityService;
        private readonly IDiscountModelFactory _discountModelFactory;
        private readonly IDiscountService _discountService;
        private readonly ILocalizationService _localizationService;
        private readonly IManufacturerService _manufacturerService;
        private readonly INotificationService _notificationService;
        private readonly IPermissionService _permissionService;
        private readonly IProductService _productService;
        private readonly IRepository<Discount> _discountRepository;
        private readonly IProductAttributeService _productAttributeService;
        private readonly ICityService _cityService;
        private readonly ICustomerClubService _customerClubService;
        private readonly IUrlHelperFactory _urlHelperFactory;
        private readonly IActionContextAccessor _actionContextAccessor;
        private readonly IWebHelper _webHelper;
        private readonly ISettingService _settingService;
        private readonly IDiscountRequirementRuleFactory _discountRequirementRuleFactory;
        #endregion

        #region Ctor

        public DiscountController(CatalogSettings catalogSettings,
            ICategoryService categoryService,
            ICustomerActivityService customerActivityService,
            IDiscountModelFactory discountModelFactory,
            IDiscountService discountService,
            ILocalizationService localizationService,
            IManufacturerService manufacturerService,
            INotificationService notificationService,
            IPermissionService permissionService,
            IProductService productService, IRepository<Discount> repository,
            IProductAttributeService productAttributeService,
            ICityService cityService,
            ICustomerClubService customerClubService,
            IUrlHelperFactory urlHelperFactory,
            IActionContextAccessor actionContextAccessor,
            IWebHelper webHelper,
            ISettingService settingService,
            IDiscountRequirementRuleFactory discountRequirementRuleFactory)
        {
            _catalogSettings = catalogSettings;
            _categoryService = categoryService;
            _customerActivityService = customerActivityService;
            _discountModelFactory = discountModelFactory;
            _discountService = discountService;
            _localizationService = localizationService;
            _manufacturerService = manufacturerService;
            _notificationService = notificationService;
            _permissionService = permissionService;
            _productService = productService;
            _discountRepository = repository;
            _productAttributeService = productAttributeService;
            _cityService = cityService;
            _customerClubService = customerClubService;
            _urlHelperFactory = urlHelperFactory;
            _actionContextAccessor = actionContextAccessor;
            _webHelper = webHelper;
            _settingService = settingService;
            _discountRequirementRuleFactory = discountRequirementRuleFactory;
        }

        #endregion

        #region Methods

        #region Discounts

        public virtual IActionResult Index()
        {
            return RedirectToAction("List");
        }

        public virtual async Task<IActionResult> List()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return AccessDeniedView();

            //whether discounts are ignored
            if (_catalogSettings.IgnoreDiscounts)
                _notificationService.WarningNotification(await _localizationService.GetResourceAsync("Admin.Promotions.Discounts.IgnoreDiscounts.Warning"));

            //prepare model
            var model = await _discountModelFactory.PrepareDiscountSearchModelAsync(new DiscountSearchModel());

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> List(DiscountSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _discountModelFactory.PrepareDiscountListModelAsync(searchModel);

            return Json(model);
        }

        public virtual async Task<IActionResult> Create()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return AccessDeniedView();

            //prepare model
            var model = await _discountModelFactory.PrepareDiscountModelAsync(new DiscountModel(), null);

            return View(model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        public virtual async Task<IActionResult> Create(DiscountModel model, bool continueEditing)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return AccessDeniedView();

            if (ModelState.IsValid)
            {
                var discount = model.ToEntity<Discount>();

                if (model.UseDiscountCode)
                {
                    bool isGenerate = false;
                    while (!isGenerate)
                    {
                        var generateCode = CommonHelper.GenerateRandomInteger().ToString();
                        generateCode = $"{model.CouponCode}{generateCode}";
                        var existingDiscounts = await _discountRepository.GetAllAsync(dr => dr.Where(d => d.CouponCode == generateCode));
                        if (!existingDiscounts.Any())
                        {
                            model.CouponCode = $"{discount.CouponCode}{generateCode}";
                            isGenerate = true;
                        }
                    }
                }

                await _discountService.InsertDiscountAsync(discount);

                //activity log
                await _customerActivityService.InsertActivityAsync("AddNewDiscount",
                    string.Format(await _localizationService.GetResourceAsync("ActivityLog.AddNewDiscount"), discount.Name), discount);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Promotions.Discounts.Added"));

                if (!continueEditing)
                    return RedirectToAction("List");

                return RedirectToAction("Edit", new { id = discount.Id });
            }

            //prepare model
            model = await _discountModelFactory.PrepareDiscountModelAsync(model, null, true);

            //if we got this far, something failed, redisplay form
            return View(model);
        }

        public virtual async Task<IActionResult> Edit(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return AccessDeniedView();

            //try to get a discount with the specified id
            var discount = await _discountService.GetDiscountByIdAsync(id);
            if (discount == null)
                return RedirectToAction("List");

            //prepare model
            var model = await _discountModelFactory.PrepareDiscountModelAsync(null, discount);

            return View(model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        public virtual async Task<IActionResult> Edit(DiscountModel model, bool continueEditing)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return AccessDeniedView();

            //try to get a discount with the specified id
            var discount = await _discountService.GetDiscountByIdAsync(model.Id);
            if (discount == null)
                return RedirectToAction("List");

            if (ModelState.IsValid)
            {
                var prevDiscountType = discount.DiscountType;
                bool isGenerate = false;

                if (model.UseDiscountCode)
                {
                    while (!isGenerate)
                    {
                        var generateCode = CommonHelper.GenerateRandomInteger(6).ToString();
                        generateCode = $"{model.CouponCode}{generateCode}";
                        var existingDiscounts = await _discountRepository.GetAllAsync(dr => dr.Where(d => d.CouponCode == generateCode));
                        if (!existingDiscounts.Any())
                        {
                            model.CouponCode = generateCode;
                            isGenerate = true;
                        }
                    }
                }


                discount = model.ToEntity(discount);
                await _discountService.UpdateDiscountAsync(discount);

                //clean up old references (if changed) 
                if (prevDiscountType != discount.DiscountType)
                {
                    switch (prevDiscountType)
                    {
                        case DiscountType.AssignedToSkus:
                            await _productService.ClearDiscountProductMappingAsync(discount);
                            break;
                        case DiscountType.AssignedToCategories:
                            await _categoryService.ClearDiscountCategoryMappingAsync(discount);
                            break;
                        case DiscountType.AssignedToManufacturers:
                            await _manufacturerService.ClearDiscountManufacturerMappingAsync(discount);
                            break;
                        case DiscountType.AssignedToSku:
                            await _productService.ClearDiscountSkuMappingAsync(discount);
                            break;
                        default:
                            break;
                    }
                }

                //activity log
                await _customerActivityService.InsertActivityAsync("EditDiscount",
                    string.Format(await _localizationService.GetResourceAsync("ActivityLog.EditDiscount"), discount.Name), discount);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Promotions.Discounts.Updated"));

                if (!continueEditing)
                    return RedirectToAction("List");

                return RedirectToAction("Edit", new { id = discount.Id });
            }

            //prepare model
            model = await _discountModelFactory.PrepareDiscountModelAsync(model, discount, true);

            //if we got this far, something failed, redisplay form
            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> Delete(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return AccessDeniedView();

            //try to get a discount with the specified id
            var discount = await _discountService.GetDiscountByIdAsync(id);
            if (discount == null)
                return RedirectToAction("List");

            //applied to products
            var products = await _productService.GetProductsWithAppliedDiscountAsync(discount.Id, true);

            await _discountService.DeleteDiscountAsync(discount);

            //applied to cities
            var discountCities = await _cityService.GetDiscountCityMappingsByDiscountIdAsync(discount.Id);

            foreach (var discountCity in discountCities)
            {
                await _cityService.DeleteDiscountCityMappingAsync(discountCity);
            }


            //update "HasDiscountsApplied" properties
            foreach (var p in products)
                await _productService.UpdateHasDiscountsAppliedAsync(p);

            //activity log
            await _customerActivityService.InsertActivityAsync("DeleteDiscount",
                string.Format(await _localizationService.GetResourceAsync("ActivityLog.DeleteDiscount"), discount.Name), discount);

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Promotions.Discounts.Deleted"));

            return RedirectToAction("List");
        }

        #endregion

        #region Discount requirements

        public virtual async Task<IActionResult> GetDiscountRequirementConfigurationUrl(string systemName, int discountId, int? discountRequirementId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return AccessDeniedView();

            if (string.IsNullOrEmpty(systemName))
                throw new ArgumentNullException(nameof(systemName));

            var discount = await _discountService.GetDiscountByIdAsync(discountId)
                ?? throw new ArgumentException("Discount could not be loaded");
            var url = "";
            if (systemName == "AddCustomerClub")
            {
                var urlHelper = _urlHelperFactory.GetUrlHelper(_actionContextAccessor.ActionContext);

                url = urlHelper.Action("ConfigureDiscountByCustomerClubLevel", "Discount",
                    new { discountId = discountId, discountRequirementId = discountRequirementId }, _webHelper.GetCurrentRequestProtocol());

                return Json(new { url });
            }

            var discountRequirementRule = _discountRequirementRuleFactory.GetRuleBySystemName(systemName)
                ?? throw new ArgumentException("Discount requirement rule could not be loaded");

            url = discountRequirementRule.GetConfigurationUrl(discount.Id, discountRequirementId);

            return Json(new { url });
        }

        public virtual async Task<IActionResult> GetDiscountRequirements(int discountId, int discountRequirementId,
            int? parentId, int? interactionTypeId, bool deleteRequirement)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return AccessDeniedView();

            var requirements = new List<DiscountRequirementRuleModel>();

            var discount = await _discountService.GetDiscountByIdAsync(discountId);
            if (discount == null)
                return Json(requirements);

            var discountRequirement = await _discountService.GetDiscountRequirementByIdAsync(discountRequirementId);
            if (discountRequirement != null)
            {
                //delete
                if (deleteRequirement)
                {
                    await _discountService.DeleteDiscountRequirementAsync(discountRequirement, true);

                    var discountRequirements = await _discountService.GetAllDiscountRequirementsAsync(discount.Id);

                    //delete default group if there are no any requirements
                    if (!discountRequirements.Any(requirement => requirement.ParentId.HasValue))
                    {
                        foreach (var dr in discountRequirements)
                            await _discountService.DeleteDiscountRequirementAsync(dr, true);
                    }
                }
                //or update the requirement
                else
                {
                    var defaultGroupId = (await _discountService.GetAllDiscountRequirementsAsync(discount.Id, true)).FirstOrDefault(requirement => requirement.IsGroup)?.Id ?? 0;
                    if (defaultGroupId == 0)
                    {
                        //add default requirement group
                        var defaultGroup = new DiscountRequirement
                        {
                            IsGroup = true,
                            DiscountId = discount.Id,
                            InteractionType = RequirementGroupInteractionType.And,
                            DiscountRequirementRuleSystemName = await _localizationService
                                .GetResourceAsync("Admin.Promotions.Discounts.Requirements.DefaultRequirementGroup")
                        };

                        await _discountService.InsertDiscountRequirementAsync(defaultGroup);

                        defaultGroupId = defaultGroup.Id;
                    }

                    //set parent identifier if specified
                    if (parentId.HasValue)
                        discountRequirement.ParentId = parentId.Value;
                    else
                    {
                        //or default group identifier
                        if (defaultGroupId != discountRequirement.Id)
                            discountRequirement.ParentId = defaultGroupId;
                    }

                    //set interaction type
                    if (interactionTypeId.HasValue)
                        discountRequirement.InteractionTypeId = interactionTypeId;

                    await _discountService.UpdateDiscountRequirementAsync(discountRequirement);
                }
            }

            //get current requirements
            var topLevelRequirements = (await _discountService.GetAllDiscountRequirementsAsync(discount.Id, true)).Where(requirement => requirement.IsGroup).ToList();

            //get interaction type of top-level group
            var interactionType = topLevelRequirements.FirstOrDefault()?.InteractionType;

            if (interactionType.HasValue)
            {
                requirements = (await _discountModelFactory
                    .PrepareDiscountRequirementRuleModelsAsync(topLevelRequirements, discount, interactionType.Value)).ToList();
            }

            //get available groups
            var requirementGroups = (await _discountService.GetAllDiscountRequirementsAsync(discount.Id)).Where(requirement => requirement.IsGroup);

            var availableRequirementGroups = requirementGroups.Select(requirement =>
                new SelectListItem { Value = requirement.Id.ToString(), Text = requirement.DiscountRequirementRuleSystemName }).ToList();

            return Json(new { Requirements = requirements, AvailableGroups = availableRequirementGroups });
        }

        public virtual async Task<IActionResult> AddNewGroup(int discountId, string name)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return AccessDeniedView();

            var discount = await _discountService.GetDiscountByIdAsync(discountId);
            if (discount == null)
                throw new ArgumentException("Discount could not be loaded");

            var defaultGroup = (await _discountService.GetAllDiscountRequirementsAsync(discount.Id, true)).FirstOrDefault(requirement => requirement.IsGroup);
            if (defaultGroup == null)
            {
                //add default requirement group
                await _discountService.InsertDiscountRequirementAsync(new DiscountRequirement
                {
                    DiscountId = discount.Id,
                    IsGroup = true,
                    InteractionType = RequirementGroupInteractionType.And,
                    DiscountRequirementRuleSystemName = await _localizationService
                        .GetResourceAsync("Admin.Promotions.Discounts.Requirements.DefaultRequirementGroup")
                });
            }

            //save new requirement group
            var discountRequirementGroup = new DiscountRequirement
            {
                DiscountId = discount.Id,
                IsGroup = true,
                DiscountRequirementRuleSystemName = name,
                InteractionType = RequirementGroupInteractionType.And
            };

            await _discountService.InsertDiscountRequirementAsync(discountRequirementGroup);

            if (!string.IsNullOrEmpty(name))
                return Json(new { Result = true, NewRequirementId = discountRequirementGroup.Id });

            //set identifier as group name (if not specified)
            discountRequirementGroup.DiscountRequirementRuleSystemName = $"#{discountRequirementGroup.Id}";
            await _discountService.UpdateDiscountRequirementAsync(discountRequirementGroup);

            await _discountService.UpdateDiscountAsync(discount);

            return Json(new { Result = true, NewRequirementId = discountRequirementGroup.Id });
        }

        public async Task<IActionResult> ConfigureDiscountByCustomerClubLevel(int discountId, int? discountRequirementId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return Content("Access denied");

            //load the discount
            var discount = await _discountService.GetDiscountByIdAsync(discountId);
            if (discount == null)
                throw new ArgumentException("Discount could not be loaded");

            //check whether the discount requirement exists
            if (discountRequirementId.HasValue && await _discountService.GetDiscountRequirementByIdAsync(discountRequirementId.Value) is null)
                return Content("Failed to load requirement.");

            var customerClubLevelRequirement = await _settingService.GetSettingByKeyAsync<int>(string.Format(ManualDiscountRequirementSettings.CustomerClubLevelSettingKey, discountRequirementId ?? 0));

            var model = new DiscountByCustomerClubLevelModel
            {
                RequirementId = discountRequirementId ?? 0,
                DiscountId = discountId,
                CustomerClubLevelId = customerClubLevelRequirement
            };

            //set available customer roles
            model.AvailableCustomerClubLevels = (await _customerClubService.GetAllCustomerClubLevels()).Select(role => new SelectListItem
            {
                Text = role.Name,
                Value = role.Id.ToString()
            }).ToList();

            //set the HTML field prefix
            ViewData.TemplateInfo.HtmlFieldPrefix = string.Format(ManualDiscountRequirementSettings.CustomerClubLevelHtmlFieldPrefix, discountRequirementId ?? 0);
            return View("~/Areas/Admin/Views/Discount/DiscountByCustomerClubLevel.cshtml", model);
        }

        [HttpPost]
        public async Task<IActionResult> ConfigureDiscountByCustomerClubLevel(DiscountByCustomerClubLevelModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return Content("Access denied");

            //load the discount
            var discount = await _discountService.GetDiscountByIdAsync(model.DiscountId);
            if (discount == null)
                return NotFound(new { Errors = new[] { "Discount could not be loaded" } });

            //get the discount requirement
            var discountRequirement = await _discountService.GetDiscountRequirementByIdAsync(model.RequirementId);

            //the discount requirement does not exist, so create a new one
            if (discountRequirement == null)
            {
                discountRequirement = new DiscountRequirement
                {
                    DiscountId = discount.Id,
                    DiscountRequirementRuleSystemName = "DiscountRequirment.CustomerClub"
                };

                await _discountService.InsertDiscountRequirementAsync(discountRequirement);
            }

            //save restricted customer role identifier
            await _settingService.SetSettingAsync(string.Format(ManualDiscountRequirementSettings.CustomerClubLevelSettingKey, discountRequirement.Id), model.CustomerClubLevelId);

            return Ok(new { NewRequirementId = discountRequirement.Id });

        }

        #endregion

        #region Applied to products

        [HttpPost]
        public virtual async Task<IActionResult> ProductList(DiscountProductSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return await AccessDeniedDataTablesJson();

            //try to get a discount with the specified id
            var discount = await _discountService.GetDiscountByIdAsync(searchModel.DiscountId)
                ?? throw new ArgumentException("No discount found with the specified id");

            //prepare model
            var model = await _discountModelFactory.PrepareDiscountProductListModelAsync(searchModel, discount);

            return Json(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> SkuList(DiscountSkuSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return await AccessDeniedDataTablesJson();

            //try to get a discount with the specified id
            var discount = await _discountService.GetDiscountByIdAsync(searchModel.DiscountId)
                ?? throw new ArgumentException("No discount found with the specified id");

            //prepare model
            var model = await _discountModelFactory.PrepareDiscountSkuListModelAsync(searchModel, discount);

            return Json(model);
        }

        public virtual async Task<IActionResult> SkuView(string id)
        {
            var productSku = await _productService.GetProductBySkuAsync(id);

            if (productSku != null)
                return RedirectToAction("Edit", "Product", new { id = productSku.Id });

            var combinationSkus = await _productService.GetCombinationBySkuAsync(id);
            return RedirectToAction("ProductAttributeCombinationEditPopup",
                "Product", new { id = combinationSkus.Id });
        }

        public virtual async Task<IActionResult> ProductDelete(int discountId, int productId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return AccessDeniedView();

            //try to get a discount with the specified id
            var discount = await _discountService.GetDiscountByIdAsync(discountId)
                ?? throw new ArgumentException("No discount found with the specified id", nameof(discountId));

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(productId)
                ?? throw new ArgumentException("No product found with the specified id", nameof(productId));

            //remove discount
            if (await _productService.GetDiscountAppliedToProductAsync(product.Id, discount.Id) is DiscountProductMapping discountProductMapping)
                await _productService.DeleteDiscountProductMappingAsync(discountProductMapping);

            await _productService.UpdateProductAsync(product);
            await _productService.UpdateHasDiscountsAppliedAsync(product);

            return new NullJsonResult();
        }

        public virtual async Task<IActionResult> SkuDelete(int discountId, string sku)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return AccessDeniedView();

            //remove discount
            if (await _productService.GetDiscountAppliedToSkuAsync(sku, discountId) is DiscountSkuMapping discountSkuMapping)
                await _productService.DeleteDiscountSkuMappingAsync(discountSkuMapping);

            return new NullJsonResult();
        }

        public virtual async Task<IActionResult> ProductAddPopup(int discountId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return AccessDeniedView();

            //prepare model
            var model = await _discountModelFactory.PrepareAddProductToDiscountSearchModelAsync(new AddProductToDiscountSearchModel());

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> ProductAddPopupList(AddProductToDiscountSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _discountModelFactory.PrepareAddProductToDiscountListModelAsync(searchModel);

            return Json(model);
        }

        [HttpPost]
        [FormValueRequired("save")]
        public virtual async Task<IActionResult> ProductAddPopup(AddProductToDiscountModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return AccessDeniedView();

            //try to get a discount with the specified id
            var discount = await _discountService.GetDiscountByIdAsync(model.DiscountId)
                ?? throw new ArgumentException("No discount found with the specified id");

            var selectedProducts = await _productService.GetProductsByIdsAsync(model.SelectedProductIds.ToArray());
            if (selectedProducts.Any())
            {
                foreach (var product in selectedProducts)
                {
                    if (await _productService.GetDiscountAppliedToProductAsync(product.Id, discount.Id) is null)
                        await _productService.InsertDiscountProductMappingAsync(new DiscountProductMapping { EntityId = product.Id, DiscountId = discount.Id });

                    await _productService.UpdateProductAsync(product);
                    await _productService.UpdateHasDiscountsAppliedAsync(product);
                }
            }

            ViewBag.RefreshPage = true;

            return View(new AddProductToDiscountSearchModel());
        }

        public virtual async Task<IActionResult> SkuReservedWarning(string searchSku)
        {
            string message;

            //check whether product with passed SKU already exists
            var productBySku = await _productService.GetProductBySkuAsync(searchSku);
            if (productBySku != null)
            {
                message = string.Format(await _localizationService.GetResourceAsync("Admin.Catalog.Products.Fields.Sku.Reserved"), productBySku.Name);
                return Json(new { Result = message });
            }

            //check whether combination with passed SKU already exists
            var combinationBySku = await _productAttributeService.GetProductAttributeCombinationBySkuAsync(searchSku);
            if (combinationBySku == null)
                return Json(new { Result = string.Empty });

            message = string.Format(await _localizationService.GetResourceAsync("Admin.Catalog.Products.ProductAttributes.AttributeCombinations.Fields.Sku.Reserved"),
                (await _productService.GetProductByIdAsync(combinationBySku.ProductId))?.Name);

            return Json(new { Result = message });
        }

        public virtual async Task<IActionResult> SkuAddPopup(int discountId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return AccessDeniedView();

            //prepare model
            return View(new AddSkuToDiscountSearchModel());
        }

        [HttpPost]
        [FormValueRequired("save")]
        public virtual async Task<IActionResult> SkuAddPopup(AddSkuToDiscountModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return AccessDeniedView();

            //try to get a discount with the specified id
            var discount = await _discountService.GetDiscountByIdAsync(model.DiscountId)
                ?? throw new ArgumentException("No discount found with the specified id");

            if (await _productService.GetDiscountAppliedToSkuAsync(model.SearchSku, discount.Id) is null)
                await _productService.InsertDiscountSkuMappingAsync(new DiscountSkuMapping { Sku = model.SearchSku, DiscountId = discount.Id });

            ViewBag.RefreshPage = true;

            return View(new AddSkuToDiscountSearchModel());
        }


        #endregion

        #region Applied to categories

        [HttpPost]
        public virtual async Task<IActionResult> CategoryList(DiscountCategorySearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return await AccessDeniedDataTablesJson();

            //try to get a discount with the specified id
            var discount = await _discountService.GetDiscountByIdAsync(searchModel.DiscountId)
                ?? throw new ArgumentException("No discount found with the specified id");

            //prepare model
            var model = await _discountModelFactory.PrepareDiscountCategoryListModelAsync(searchModel, discount);

            return Json(model);
        }

        public virtual async Task<IActionResult> CategoryDelete(int discountId, int categoryId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return AccessDeniedView();

            //try to get a discount with the specified id
            var discount = await _discountService.GetDiscountByIdAsync(discountId)
                ?? throw new ArgumentException("No discount found with the specified id", nameof(discountId));

            //try to get a category with the specified id
            var category = await _categoryService.GetCategoryByIdAsync(categoryId)
                ?? throw new ArgumentException("No category found with the specified id", nameof(categoryId));

            //remove discount
            if (await _categoryService.GetDiscountAppliedToCategoryAsync(category.Id, discount.Id) is DiscountCategoryMapping mapping)
                await _categoryService.DeleteDiscountCategoryMappingAsync(mapping);

            await _categoryService.UpdateCategoryAsync(category);

            return new NullJsonResult();
        }

        public virtual async Task<IActionResult> CategoryAddPopup(int discountId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return AccessDeniedView();

            //prepare model
            var model = await _discountModelFactory.PrepareAddCategoryToDiscountSearchModelAsync(new AddCategoryToDiscountSearchModel());

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> CategoryAddPopupList(AddCategoryToDiscountSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _discountModelFactory.PrepareAddCategoryToDiscountListModelAsync(searchModel);

            return Json(model);
        }

        [HttpPost]
        [FormValueRequired("save")]
        public virtual async Task<IActionResult> CategoryAddPopup(AddCategoryToDiscountModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return AccessDeniedView();

            //try to get a discount with the specified id
            var discount = await _discountService.GetDiscountByIdAsync(model.DiscountId)
                ?? throw new ArgumentException("No discount found with the specified id");

            foreach (var id in model.SelectedCategoryIds)
            {
                var category = await _categoryService.GetCategoryByIdAsync(id);
                if (category == null)
                    continue;

                if (await _categoryService.GetDiscountAppliedToCategoryAsync(category.Id, discount.Id) is null)
                    await _categoryService.InsertDiscountCategoryMappingAsync(new DiscountCategoryMapping { DiscountId = discount.Id, EntityId = category.Id });

                await _categoryService.UpdateCategoryAsync(category);
            }

            ViewBag.RefreshPage = true;

            return View(new AddCategoryToDiscountSearchModel());
        }

        #endregion

        #region Applied to manufacturers

        [HttpPost]
        public virtual async Task<IActionResult> ManufacturerList(DiscountManufacturerSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return await AccessDeniedDataTablesJson();

            //try to get a discount with the specified id
            var discount = await _discountService.GetDiscountByIdAsync(searchModel.DiscountId)
                ?? throw new ArgumentException("No discount found with the specified id");

            //prepare model
            var model = await _discountModelFactory.PrepareDiscountManufacturerListModelAsync(searchModel, discount);

            return Json(model);
        }

        public virtual async Task<IActionResult> ManufacturerDelete(int discountId, int manufacturerId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return AccessDeniedView();

            //try to get a discount with the specified id
            var discount = await _discountService.GetDiscountByIdAsync(discountId)
                ?? throw new ArgumentException("No discount found with the specified id", nameof(discountId));

            //try to get a manufacturer with the specified id
            var manufacturer = await _manufacturerService.GetManufacturerByIdAsync(manufacturerId)
                ?? throw new ArgumentException("No manufacturer found with the specified id", nameof(manufacturerId));

            //remove discount
            if (await _manufacturerService.GetDiscountAppliedToManufacturerAsync(manufacturer.Id, discount.Id) is DiscountManufacturerMapping discountManufacturerMapping)
                await _manufacturerService.DeleteDiscountManufacturerMappingAsync(discountManufacturerMapping);

            await _manufacturerService.UpdateManufacturerAsync(manufacturer);

            return new NullJsonResult();
        }

        public virtual async Task<IActionResult> ManufacturerAddPopup(int discountId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return AccessDeniedView();

            //prepare model
            var model = await _discountModelFactory.PrepareAddManufacturerToDiscountSearchModelAsync(new AddManufacturerToDiscountSearchModel());

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> ManufacturerAddPopupList(AddManufacturerToDiscountSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _discountModelFactory.PrepareAddManufacturerToDiscountListModelAsync(searchModel);

            return Json(model);
        }

        [HttpPost]
        [FormValueRequired("save")]
        public virtual async Task<IActionResult> ManufacturerAddPopup(AddManufacturerToDiscountModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return AccessDeniedView();

            //try to get a discount with the specified id
            var discount = await _discountService.GetDiscountByIdAsync(model.DiscountId)
                ?? throw new ArgumentException("No discount found with the specified id");

            foreach (var id in model.SelectedManufacturerIds)
            {
                var manufacturer = await _manufacturerService.GetManufacturerByIdAsync(id);
                if (manufacturer == null)
                    continue;

                if (await _manufacturerService.GetDiscountAppliedToManufacturerAsync(manufacturer.Id, discount.Id) is null)
                    await _manufacturerService.InsertDiscountManufacturerMappingAsync(new DiscountManufacturerMapping { EntityId = manufacturer.Id, DiscountId = discount.Id });

                await _manufacturerService.UpdateManufacturerAsync(manufacturer);
            }

            ViewBag.RefreshPage = true;

            return View(new AddManufacturerToDiscountSearchModel());
        }

        #endregion

        #region Applied to cities

        public virtual async Task<IActionResult> CityAddPopup(int discountId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return AccessDeniedView();

            //prepare model
            var model = await _discountModelFactory.PrepareAddCityToDiscountSearchModelAsync(new AddCityToDiscountSearchModel());

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> CityAddPopupList(AddCityToDiscountSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _discountModelFactory.PrepareAddCityToDiscountListModelAsync(searchModel);

            return Json(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> CityList(DiscountCitySearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return await AccessDeniedDataTablesJson();

            //try to get a discount with the specified id
            var discount = await _discountService.GetDiscountByIdAsync(searchModel.DiscountId)
                ?? throw new ArgumentException("No discount found with the specified id");

            //prepare model
            var model = await _discountModelFactory.PrepareDiscountCityListModelAsync(searchModel, discount);

            return Json(model);
        }

        [HttpPost]
        [FormValueRequired("save")]
        public virtual async Task<IActionResult> CityAddPopup(AddCityToDiscountModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return AccessDeniedView();

            //try to get a discount with the specified id
            var discount = await _discountService.GetDiscountByIdAsync(model.DiscountId)
                ?? throw new ArgumentException("No discount found with the specified id");

            foreach (var id in model.SelectedCityIds)
            {
                var city = await _cityService.GetCityByIdAsync(id);
                if (city == null)
                    continue;

                if (await _cityService.GetDiscountAppliedToCityAsync(city.Id, discount.Id) is null)
                    await _cityService.InsertDiscountCityMappingAsync(new DiscountCityMapping { DiscountId = discount.Id, EntityId = city.Id });

                // await _cityService.UpdateCityAsync(city);
            }

            ViewBag.RefreshPage = true;

            return View(new AddCityToDiscountSearchModel());
        }

        public virtual async Task<IActionResult> CityDelete(int discountId, int cityId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return AccessDeniedView();

            //try to get a discount with the specified id
            var discount = await _discountService.GetDiscountByIdAsync(discountId)
                ?? throw new ArgumentException("No discount found with the specified id", nameof(discountId));

            //try to get a city with the specified id
            var city = await _cityService.GetCityByIdAsync(cityId)
                ?? throw new ArgumentException("No city found with the specified id", nameof(cityId));

            //remove discount
            if (await _cityService.GetDiscountAppliedToCityAsync(city.Id, discount.Id) is DiscountCityMapping mapping)
                await _cityService.DeleteDiscountCityMappingAsync(mapping);

            //await _categoryService.UpdateCategoryAsync(city);

            return new NullJsonResult();
        }


        #endregion

        #region Discount usage history

        [HttpPost]
        public virtual async Task<IActionResult> UsageHistoryList(DiscountUsageHistorySearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return await AccessDeniedDataTablesJson();

            //try to get a discount with the specified id
            var discount = await _discountService.GetDiscountByIdAsync(searchModel.DiscountId)
                ?? throw new ArgumentException("No discount found with the specified id");

            //prepare model
            var model = await _discountModelFactory.PrepareDiscountUsageHistoryListModelAsync(searchModel, discount);

            return Json(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> UsageHistoryDelete(int discountId, int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return AccessDeniedView();

            //try to get a discount with the specified id
            _ = await _discountService.GetDiscountByIdAsync(discountId)
                ?? throw new ArgumentException("No discount found with the specified id", nameof(discountId));

            //try to get a discount usage history entry with the specified id
            var discountUsageHistoryEntry = await _discountService.GetDiscountUsageHistoryByIdAsync(id)
                ?? throw new ArgumentException("No discount usage history entry found with the specified id", nameof(id));

            await _discountService.DeleteDiscountUsageHistoryAsync(discountUsageHistoryEntry);

            return new NullJsonResult();
        }

        #endregion

        #endregion
    }
}