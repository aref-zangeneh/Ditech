using Application.Catalog.Interfaces;
using Application.Configuration;
using Application.Customers.Interfaces;
using Application.Discounts.Interfaces;
using Application.Localization.Interfaces;
using Application.Security;
using Framework;
using Framework.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Presentation.Areas.Admin.Factories;
using Presentation.Areas.Admin.Models.Catalog;
using Presentation.Areas.Admin.Models.Discounts;
using SharedKernel.Defaults;

namespace Presentation.Areas.Admin.Controllers
{
    [Area(AreaNames.ADMIN)]
    [AutoValidateAntiforgeryToken]
    [AuthorizeAdmin]
    public class DiscountRequirementRuleController : BaseAdminController
    {
        private readonly IProductModelFactory _productModelFactory;
        private readonly IProductService _productService;
        private readonly ICustomerService _customerService;
        private readonly IDiscountService _discountService;
        private readonly ILocalizationService _localizationService;
        private readonly IPermissionService _permissionService;
        private readonly ISettingService _settingService;

        public DiscountRequirementRuleController(
            IProductModelFactory productModelFactory,
            IProductService productService,
            ICustomerService customerService,
            IDiscountService discountService,
            ILocalizationService localizationService,
            IPermissionService permissionService,
            ISettingService settingService)
        {
            _productModelFactory = productModelFactory;
            _productService = productService;
            _customerService = customerService;
            _discountService = discountService;
            _localizationService = localizationService;
            _permissionService = permissionService;
            _settingService = settingService;
        }

        // GET: Configure CustomerRoles requirement
        [HttpGet]
        public async Task<IActionResult> ConfigureCustomerRoles(int discountId, int? discountRequirementId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return Content("Access denied");

            var discount = await _discountService.GetDiscountByIdAsync(discountId);
            if (discount == null)
                throw new ArgumentException("Discount could not be loaded");

            if (discountRequirementId.HasValue && await _discountService.GetDiscountRequirementByIdAsync(discountRequirementId.Value) is null)
                return Content("Failed to load requirement.");

            var restrictedRoleId = await _settingService.GetSettingByKeyAsync<int>(string.Format(DiscountRuleCustomerRolesRequirementDefaults.SettingsKey, discountRequirementId ?? 0));

            var model = new CustomerRolesRequirementModel
            {
                RequirementId = discountRequirementId ?? 0,
                DiscountId = discountId,
                CustomerRoleId = restrictedRoleId
            };

            model.AvailableCustomerRoles = (await _customerService.GetAllCustomerRolesAsync(true)).Select(role => new SelectListItem
            {
                Text = role.Name,
                Value = role.Id.ToString(),
                Selected = role.Id == restrictedRoleId
            }).ToList();
            model.AvailableCustomerRoles.Insert(0, new SelectListItem
            {
                Text = await _localizationService.GetResourceAsync("Plugins.DiscountRules.CustomerRoles.Fields.CustomerRole.Select"),
                Value = "0"
            });

            ViewData.TemplateInfo.HtmlFieldPrefix = string.Format(DiscountRuleCustomerRolesRequirementDefaults.HtmlFieldPrefix, discountRequirementId ?? 0);

            return View("~/Areas/Admin/Views/DiscountRequirementRule/ConfigureCustomerRoles.cshtml", model);
        }

        // POST: Configure CustomerRoles requirement
        [HttpPost]
        public async Task<IActionResult> ConfigureCustomerRoles(CustomerRolesRequirementModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return Content("Access denied");

            if (ModelState.IsValid)
            {
                var discount = await _discountService.GetDiscountByIdAsync(model.DiscountId);
                if (discount == null)
                    return NotFound(new { Errors = new[] { "Discount could not be loaded" } });

                var discountRequirement = await _discountService.GetDiscountRequirementByIdAsync(model.RequirementId);
                if (discountRequirement == null)
                {
                    discountRequirement = new Domain.Entities.Discounts.DiscountRequirement
                    {
                        DiscountId = discount.Id,
                        DiscountRequirementRuleSystemName = DiscountRuleCustomerRolesRequirementDefaults.SystemName
                    };
                    await _discountService.InsertDiscountRequirementAsync(discountRequirement);
                }

                await _settingService.SetSettingAsync(string.Format(DiscountRuleCustomerRolesRequirementDefaults.SettingsKey, discountRequirement.Id), model.CustomerRoleId);

                return Ok(new { NewRequirementId = discountRequirement.Id });
            }

            return Ok(new { Errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)) });
        }

        // GET: Configure HasAllProducts requirement
        [HttpGet]
        public async Task<IActionResult> ConfigureHasAllProducts(int discountId, int? discountRequirementId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return Content("Access denied");

            var discount = await _discountService.GetDiscountByIdAsync(discountId);
            if (discount == null)
                throw new ArgumentException("Discount could not be loaded");

            if (discountRequirementId.HasValue && await _discountService.GetDiscountRequirementByIdAsync(discountRequirementId.Value) is null)
                return Content("Failed to load requirement.");

            var restrictedProductIds = await _settingService.GetSettingByKeyAsync<string>(string.Format(SharedKernel.Defaults.DiscountRuleHasAllProductsRequirementDefaults.SETTINGS_KEY, discountRequirementId ?? 0));

            var model = new HasAllProductsRequirementModel
            {
                RequirementId = discountRequirementId ?? 0,
                DiscountId = discountId,
                ProductIds = restrictedProductIds
            };

            ViewData.TemplateInfo.HtmlFieldPrefix = string.Format(SharedKernel.Defaults.DiscountRuleHasAllProductsRequirementDefaults.HTML_FIELD_PREFIX, discountRequirementId ?? 0);

            return View("~/Areas/Admin/Views/DiscountRequirementRule/ConfigureHasAllProducts.cshtml", model);
        }

        // POST: Configure HasAllProducts requirement
        [HttpPost]
        public async Task<IActionResult> ConfigureHasAllProducts(HasAllProductsRequirementModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return Content("Access denied");

            if (ModelState.IsValid)
            {
                var discount = await _discountService.GetDiscountByIdAsync(model.DiscountId);
                if (discount == null)
                    return NotFound(new { Errors = new[] { "Discount could not be loaded" } });

                var discountRequirement = await _discountService.GetDiscountRequirementByIdAsync(model.RequirementId);
                if (discountRequirement == null)
                {
                    discountRequirement = new Domain.Entities.Discounts.DiscountRequirement
                    {
                        DiscountId = discount.Id,
                        DiscountRequirementRuleSystemName = SharedKernel.Defaults.DiscountRuleHasAllProductsRequirementDefaults.SYSTEM_NAME
                    };
                    await _discountService.InsertDiscountRequirementAsync(discountRequirement);
                }

                await _settingService.SetSettingAsync(string.Format(SharedKernel.Defaults.DiscountRuleHasAllProductsRequirementDefaults.SETTINGS_KEY, discountRequirement.Id), model.ProductIds);

                return Ok(new { NewRequirementId = discountRequirement.Id });
            }

            return Ok(new { Errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)) });
        }

        // GET: Configure HasOneProduct requirement
        [HttpGet]
        public async Task<IActionResult> ConfigureHasOneProduct(int discountId, int? discountRequirementId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return Content("Access denied");

            var discount = await _discountService.GetDiscountByIdAsync(discountId);
            if (discount == null)
                throw new ArgumentException("Discount could not be loaded");

            if (discountRequirementId.HasValue && await _discountService.GetDiscountRequirementByIdAsync(discountRequirementId.Value) is null)
                return Content("Failed to load requirement.");

            var restrictedProductIds = await _settingService.GetSettingByKeyAsync<string>(string.Format(SharedKernel.Defaults.DiscountRuleHasOneProductRequirementDefaults.SETTINGS_KEY, discountRequirementId ?? 0));

            var model = new HasOneProductRequirementModel
            {
                RequirementId = discountRequirementId ?? 0,
                DiscountId = discountId,
                ProductIds = restrictedProductIds
            };

            ViewData.TemplateInfo.HtmlFieldPrefix = string.Format(SharedKernel.Defaults.DiscountRuleHasOneProductRequirementDefaults.HTML_FIELD_PREFIX, discountRequirementId ?? 0);

            return View("~/Areas/Admin/Views/DiscountRequirementRule/ConfigureHasOneProduct.cshtml", model);
        }

        // POST: Configure HasOneProduct requirement
        [HttpPost]
        public async Task<IActionResult> ConfigureHasOneProduct(HasOneProductRequirementModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageDiscounts))
                return Content("Access denied");

            if (ModelState.IsValid)
            {
                var discount = await _discountService.GetDiscountByIdAsync(model.DiscountId);
                if (discount == null)
                    return NotFound(new { Errors = new[] { "Discount could not be loaded" } });

                var discountRequirement = await _discountService.GetDiscountRequirementByIdAsync(model.RequirementId);
                if (discountRequirement == null)
                {
                    discountRequirement = new Domain.Entities.Discounts.DiscountRequirement
                    {
                        DiscountId = discount.Id,
                        DiscountRequirementRuleSystemName = SharedKernel.Defaults.DiscountRuleHasOneProductRequirementDefaults.SYSTEM_NAME
                    };
                    await _discountService.InsertDiscountRequirementAsync(discountRequirement);
                }

                await _settingService.SetSettingAsync(string.Format(SharedKernel.Defaults.DiscountRuleHasOneProductRequirementDefaults.SETTINGS_KEY, discountRequirement.Id), model.ProductIds);

                return Ok(new { NewRequirementId = discountRequirement.Id });
            }

            return Ok(new { Errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)) });
        }

        // GET: Product Add Popup for HasAllProducts
        [HttpGet]
        public async Task<IActionResult> ProductAddPopupHasAllProducts(string btnId, string productIdsInput)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //prepare model
            var model = await _productModelFactory.PrepareProductSearchModelAsync(new ProductSearchModel());

            ViewBag.productIdsInput = productIdsInput;
            ViewBag.btnId = btnId;

            return View("~/Areas/Admin/Views/DiscountRequirementRule/ProductAddPopupHasAllProducts.cshtml", model);
        }

        // POST: AJAX endpoint for friendly names
        [HttpPost]
        public async Task<IActionResult> LoadProductFriendlyNamesHasAllProducts(string productIds)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return Json(new { Text = string.Empty });

            if (string.IsNullOrWhiteSpace(productIds))
                return Json(new { Text = string.Empty });

            var ids = new List<int>();
            var rangeArray = productIds
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .ToList();

            foreach (var productQuantityPair in rangeArray)
            {
                var temp = productQuantityPair;
                if (productQuantityPair.Contains(":"))
                    temp = productQuantityPair.Split(new[] { ':' }, StringSplitOptions.RemoveEmptyEntries)[0];
                if (int.TryParse(temp, out var productId))
                    ids.Add(productId);
            }

            var products = await _productService.GetProductsByIdsAsync(ids.ToArray());
            var result = "<ul class='req-produt-item-list'>";
            foreach (var p in products)
            {
                result += $"<li>{p.Name}</li>";
            }
            result += "</ul>";

            return Json(new { Text = result });
        }

        // GET: Product Add Popup for HasOneProduct
        [HttpGet]
        public async Task<IActionResult> ProductAddPopupHasOneProduct()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            var model = await _productModelFactory.PrepareProductSearchModelAsync(new ProductSearchModel());
            return View("~/Areas/Admin/Views/DiscountRequirementRule/ProductAddPopupHasOneProduct.cshtml", model);
        }

        // POST: AJAX endpoint for friendly names
        [HttpPost]
        public async Task<IActionResult> LoadProductFriendlyNamesHasOneProduct(string productIds)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return Json(new { Text = string.Empty });

            if (string.IsNullOrWhiteSpace(productIds))
                return Json(new { Text = string.Empty });

            var ids = new List<int>();
            var rangeArray = productIds.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            foreach (var productQuantityPair in rangeArray)
            {
                var temp = productQuantityPair;
                if (productQuantityPair.Contains(":"))
                    temp = productQuantityPair.Split(new[] { ':' }, StringSplitOptions.RemoveEmptyEntries)[0];
                if (int.TryParse(temp, out var productId))
                    ids.Add(productId);
            }

            var products = await _productService.GetProductsByIdsAsync(ids.ToArray());
            var result = "<ul class='req-produt-item-list'>";
            foreach (var p in products)
            {
                result += $"<li>{p.Name}</li>";
            }
            result += "</ul>";
            return Json(new { Text = result });
        }
    }
}