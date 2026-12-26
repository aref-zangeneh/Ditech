using Application.Catalog.Interfaces;
using Application.Common.Interfaces;
using Application.Configuration;
using Application.Customers.Interfaces;
using Application.Discounts.Interfaces;
using Application.ExportImport;
using Application.Festivals;
using Application.Guaranties;
using Application.Localization.Interfaces;
using Application.Logging;
using Application.Media.Interfaces;
using Application.Messages.Interfaces;
using Application.Orders.Interfaces;
using Application.Security;
using Application.Seo;
using Application.Shipping;
using Domain;
using Domain.Entities.Catalog;
using Domain.Entities.Catalog.Enums;
using Domain.Entities.Discounts;
using Domain.Entities.Discounts.Enums;
using Domain.Entities.Festival;
using Domain.Entities.Media;
using Domain.Entities.Orders.Enums;
using Domain.Extensions.Catalog;
using Framework.Controllers;
using Framework.Models.Extensions;
using Framework.Mvc;
using Framework.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Primitives;
using Presentation.Areas.Admin.Factories;
using Presentation.Areas.Admin.Infrastructure.Mapper.Extensions;
using Presentation.Areas.Admin.Models.Catalog;
using Presentation.Areas.Admin.Services;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Presentation.Areas.Admin.Models.Festivals;
using SharedKernel;
using SharedKernel.Defaults;
using SharedKernel.Extensions.Data;
using SharedKernel.Infrastructure;
using SharedKernel.Settings.Catalog;
using SharedKernel.Settings.Vendor;
using StackExchange.Profiling.Internal;
using System.Text;


namespace Presentation.Areas.Admin.Controllers
{
    public partial class ProductController : BaseAdminController
    {
        #region Fields

        private readonly IAclService _aclService;
        private readonly IBackInStockSubscriptionService _backInStockSubscriptionService;
        private readonly ICategoryService _categoryService;
        private readonly ICopyProductService _copyProductService;
        private readonly ICustomerActivityService _customerActivityService;
        private readonly ICustomerService _customerService;
        private readonly IDiscountService _discountService;
        private readonly IDownloadService _downloadService;
        private readonly IExportManager _exportManager;
        private readonly IImportManager _importManager;
        private readonly ILanguageService _languageService;
        private readonly ILocalizationService _localizationService;
        private readonly ILocalizedEntityService _localizedEntityService;
        private readonly IManufacturerService _manufacturerService;
        private readonly ISiteGeekFileProvider _fileProvider;
        private readonly INotificationService _notificationService;
        private readonly IPdfService _pdfService;
        private readonly IPermissionService _permissionService;
        private readonly IPictureService _pictureService;
        private readonly IProductAttributeParser ProductAttributeParserExtensions;
        private readonly IProductAttributeService _productAttributeService;
        private readonly IProductAttributeFormatter _productAttributeFormatter;
        private readonly IProductModelFactory _productModelFactory;
        private readonly IProductService _productService;
        private readonly IProductTagService _productTagService;
        private readonly ISettingService _settingService;
        private readonly IShippingService _shippingService;
        private readonly IShoppingCartService _shoppingCartService;
        private readonly ISpecificationAttributeService _specificationAttributeService;
        private readonly IStoreContext _storeContext;
        private readonly IUrlRecordService _urlRecordService;
        private readonly IGenericAttributeService _genericAttributeService;
        private readonly IWorkContext _workContext;
        private readonly VendorSettings _vendorSettings;
        private readonly IAttributeCategoryService _attributeCategoryService;
        private readonly IProductAttributeModelFactory _productAttributeModelFactory;
        private readonly IGuarantyService _guarantyService;
        private readonly ILogger<ProductController> _logger;
        private readonly IProductFestivalModelFactory _productFestivalModelFactory;
        private readonly IFestivalService _festivalService;
        private readonly IProductTemplateService _productTemplateService;
        private readonly IPriceCalculationService _priceCalculationService;

        #endregion

        #region Ctor

        public ProductController(IAclService aclService,
            IBackInStockSubscriptionService backInStockSubscriptionService,
            ICategoryService categoryService,
            ICopyProductService copyProductService,
            ICustomerActivityService customerActivityService,
            ICustomerService customerService,
            IDiscountService discountService,
            IDownloadService downloadService,
            IExportManager exportManager,
            IImportManager importManager,
            ILanguageService languageService,
            ILocalizationService localizationService,
            ILocalizedEntityService localizedEntityService,
            IManufacturerService manufacturerService,
            ISiteGeekFileProvider fileProvider,
            INotificationService notificationService,
            IPdfService pdfService,
            IPermissionService permissionService,
            IPictureService pictureService,
            IProductAttributeParser productAttributeParser,
            IProductAttributeService productAttributeService,
            IProductAttributeFormatter productAttributeFormatter,
            IProductModelFactory productModelFactory,
            IProductService productService,
            IProductTagService productTagService,
            ISettingService settingService,
            IShippingService shippingService,
            IShoppingCartService shoppingCartService,
            ISpecificationAttributeService specificationAttributeService,
            IStoreContext storeContext,
            IUrlRecordService urlRecordService,
            IGenericAttributeService genericAttributeService,
            IWorkContext workContext,
            VendorSettings vendorSettings,
            IAttributeCategoryService attributeCategory,
            IProductAttributeModelFactory productAttributeModelFactory,
            IGuarantyService guarantyService, ILogger<ProductController> logger,
            IProductFestivalModelFactory productFestivalModelFactory,
            IFestivalService festivalService,
            IProductTemplateService productTemplateService,
            IPriceCalculationService priceCalculationService)
        {
            _aclService = aclService;
            _backInStockSubscriptionService = backInStockSubscriptionService;
            _categoryService = categoryService;
            _copyProductService = copyProductService;
            _customerActivityService = customerActivityService;
            _customerService = customerService;
            _discountService = discountService;
            _downloadService = downloadService;
            _exportManager = exportManager;
            _importManager = importManager;
            _languageService = languageService;
            _localizationService = localizationService;
            _localizedEntityService = localizedEntityService;
            _manufacturerService = manufacturerService;
            _fileProvider = fileProvider;
            _notificationService = notificationService;
            _pdfService = pdfService;
            _permissionService = permissionService;
            _pictureService = pictureService;
            ProductAttributeParserExtensions = productAttributeParser;
            _productAttributeService = productAttributeService;
            _productAttributeFormatter = productAttributeFormatter;
            _productModelFactory = productModelFactory;
            _productService = productService;
            _productTagService = productTagService;
            _settingService = settingService;
            _shippingService = shippingService;
            _shoppingCartService = shoppingCartService;
            _specificationAttributeService = specificationAttributeService;
            _storeContext = storeContext;
            _urlRecordService = urlRecordService;
            _genericAttributeService = genericAttributeService;
            _workContext = workContext;
            _vendorSettings = vendorSettings;
            _attributeCategoryService = attributeCategory;
            _productAttributeModelFactory = productAttributeModelFactory;
            _guarantyService = guarantyService;
            _logger = logger;
            _productFestivalModelFactory = productFestivalModelFactory;
            _festivalService = festivalService;
            _productTemplateService = productTemplateService;
            _priceCalculationService = priceCalculationService;
        }

        #endregion

        #region Utilities

        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task UpdateLocalesAsync(Product product, ProductModel model)
        {
            foreach (var localized in model.Locales)
            {
                await _localizedEntityService.SaveLocalizedValueAsync(product,
                    x => x.Name,
                    localized.Name,
                    localized.LanguageId);
                await _localizedEntityService.SaveLocalizedValueAsync(product,
                    x => x.ShortDescription,
                    localized.ShortDescription,
                    localized.LanguageId);
                await _localizedEntityService.SaveLocalizedValueAsync(product,
                    x => x.FullDescription,
                    localized.FullDescription,
                    localized.LanguageId);
                await _localizedEntityService.SaveLocalizedValueAsync(product,
                    x => x.MetaKeywords,
                    localized.MetaKeywords,
                    localized.LanguageId);
                await _localizedEntityService.SaveLocalizedValueAsync(product,
                    x => x.MetaDescription,
                    !string.IsNullOrEmpty(localized.MetaDescription) ?
                    localized.MetaDescription :
                    product.ShortDescription,
                    localized.LanguageId);
                await _localizedEntityService.SaveLocalizedValueAsync(product,
                    x => x.MetaCanonical,
                    localized.MetaCanonical,
                    localized.LanguageId);
                await _localizedEntityService.SaveLocalizedValueAsync(product,
                    x => x.MetaTitle,
                    !string.IsNullOrEmpty(localized.MetaTitle) ?
                    localized.MetaTitle :
                    product.Name,
                    localized.LanguageId);

                //search engine name
                var seName = await _urlRecordService.ValidateSeNameAsync(product, localized.SeName, localized.Name, false);
                await _urlRecordService.SaveSlugAsync(product, seName, localized.LanguageId);
            }
        }

        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task UpdateLocalesAsync(ProductTag productTag, ProductTagModel model)
        {
            foreach (var localized in model.Locales)
            {
                await _localizedEntityService.SaveLocalizedValueAsync(productTag,
                    x => x.Name,
                    localized.Name,
                    localized.LanguageId);

                var seName = await _urlRecordService.ValidateSeNameAsync(productTag, string.Empty, localized.Name, false);
                await _urlRecordService.SaveSlugAsync(productTag, seName, localized.LanguageId);
            }
        }

        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task UpdateLocalesAsync(ProductAttributeMapping pam, ProductAttributeMappingModel model)
        {
            foreach (var localized in model.Locales)
            {
                await _localizedEntityService.SaveLocalizedValueAsync(pam,
                    x => x.TextPrompt,
                    localized.TextPrompt,
                    localized.LanguageId);
                await _localizedEntityService.SaveLocalizedValueAsync(pam,
                    x => x.DefaultValue,
                    localized.DefaultValue,
                    localized.LanguageId);
            }
        }

        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task UpdateLocalesAsync(ProductAttributeValue pav, ProductAttributeValueModel model)
        {
            foreach (var localized in model.Locales)
            {
                await _localizedEntityService.SaveLocalizedValueAsync(pav,
                    x => x.Name,
                    localized.Name,
                    localized.LanguageId);
            }
        }

        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task UpdatePictureSeoNamesAsync(Product product)
        {
            foreach (var pp in await _productService.GetProductPicturesByProductIdAsync(product.Id))
                await _pictureService.SetSeoFilenameAsync(pp.PictureId, await _pictureService.GetPictureSeNameAsync(product.Name));
        }

        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task SaveProductAclAsync(Product product, ProductModel model)
        {
            product.SubjectToAcl = model.SelectedCustomerRoleIds.Any();
            await _productService.UpdateProductAsync(product);

            var existingAclRecords = await _aclService.GetAclRecordsAsync(product);
            var allCustomerRoles = await _customerService.GetAllCustomerRolesAsync(true);
            foreach (var customerRole in allCustomerRoles)
            {
                if (model.SelectedCustomerRoleIds.Contains(customerRole.Id))
                {
                    //new role
                    if (existingAclRecords.Count(acl => acl.CustomerRoleId == customerRole.Id) == 0)
                        await _aclService.InsertAclRecordAsync(product, customerRole.Id);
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
        protected virtual async Task SaveCategoryMappingsAsync(Product product, ProductModel model)
        {
            var existingProductCategories = await _categoryService.GetProductCategoriesByProductIdAsync(product.Id, true);

            //delete categories
            foreach (var existingProductCategory in existingProductCategories)
                if (!model.SelectedCategoryIds.Contains(existingProductCategory.CategoryId))
                    await _categoryService.DeleteProductCategoryAsync(existingProductCategory);

            //add categories
            foreach (var categoryId in model.SelectedCategoryIds)
            {
                if (_categoryService.FindProductCategory(existingProductCategories, product.Id, categoryId) == null)
                {
                    //find next display order
                    var displayOrder = 1;
                    var existingCategoryMapping = await _categoryService.GetProductCategoriesByCategoryIdAsync(categoryId, showHidden: true);
                    if (existingCategoryMapping.Any())
                        displayOrder = existingCategoryMapping.Max(x => x.DisplayOrder) + 1;
                    await _categoryService.InsertProductCategoryAsync(new ProductCategory
                    {
                        ProductId = product.Id,
                        CategoryId = categoryId,
                        DisplayOrder = displayOrder
                    });
                }
            }
        }

        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task SaveManufacturerMappingsAsync(Product product, ProductModel model)
        {
            var existingProductManufacturers = await _manufacturerService.GetProductManufacturersByProductIdAsync(product.Id, true);

            //delete manufacturers
            foreach (var existingProductManufacturer in existingProductManufacturers)
                if (!model.SelectedManufacturerIds.Contains(existingProductManufacturer.ManufacturerId))
                    await _manufacturerService.DeleteProductManufacturerAsync(existingProductManufacturer);

            //add manufacturers
            foreach (var manufacturerId in model.SelectedManufacturerIds)
            {
                if (_manufacturerService.FindProductManufacturer(existingProductManufacturers, product.Id, manufacturerId) == null)
                {
                    //find next display order
                    var displayOrder = 1;
                    var existingManufacturerMapping = await _manufacturerService.GetProductManufacturersByManufacturerIdAsync(manufacturerId, showHidden: true);
                    if (existingManufacturerMapping.Any())
                        displayOrder = existingManufacturerMapping.Max(x => x.DisplayOrder) + 1;
                    await _manufacturerService.InsertProductManufacturerAsync(new ProductManufacturer
                    {
                        ProductId = product.Id,
                        ManufacturerId = manufacturerId,
                        DisplayOrder = displayOrder
                    });
                }
            }
        }

        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task SaveDiscountMappingsAsync(Product product, ProductModel model)
        {
            var allDiscounts = await _discountService.GetAllDiscountsAsync(DiscountType.AssignedToSkus, showHidden: true);

            foreach (var discount in allDiscounts)
            {
                if (model.SelectedDiscountIds != null && model.SelectedDiscountIds.Contains(discount.Id))
                {
                    //new discount
                    if (await _productService.GetDiscountAppliedToProductAsync(product.Id, discount.Id) is null)
                        await _productService.InsertDiscountProductMappingAsync(new DiscountProductMapping { EntityId = product.Id, DiscountId = discount.Id });
                }
                else
                {
                    //remove discount
                    if (await _productService.GetDiscountAppliedToProductAsync(product.Id, discount.Id) is DiscountProductMapping discountProductMapping)
                        await _productService.DeleteDiscountProductMappingAsync(discountProductMapping);
                }
            }

            await _productService.UpdateProductAsync(product);
            await _productService.UpdateHasDiscountsAppliedAsync(product);
        }

        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task<string> GetAttributesXmlForProductAttributeCombinationAsync(IFormCollection form, List<string> warnings, int productId)
        {
            var attributesXml = string.Empty;

            //get product attribute mappings (exclude non-combinable attributes)
            var attributes = (await _productAttributeService.GetProductAttributeMappingsByProductIdAsync(productId))
                .Where(productAttributeMapping => !productAttributeMapping.IsNonCombinable()).ToList();

            foreach (var attribute in attributes)
            {
                var controlId = $"{SiteGeekCatalogDefaults.ProductAttributePrefix}{attribute.Id}";
                StringValues ctrlAttributes;

                switch (attribute.AttributeControlType)
                {
                    case AttributeControlType.DropdownList:
                    case AttributeControlType.RadioList:
                    case AttributeControlType.ColorSquares:
                    case AttributeControlType.ImageSquares:
                        ctrlAttributes = form[controlId];
                        if (!string.IsNullOrEmpty(ctrlAttributes))
                        {
                            var selectedAttributeId = int.Parse(ctrlAttributes);
                            if (selectedAttributeId > 0)
                                attributesXml = Domain.Extensions.Catalog.ProductAttributeParserExtensions.AddProductAttribute(attributesXml,
                                    attribute, selectedAttributeId.ToString());
                        }

                        break;
                    case AttributeControlType.Checkboxes:
                        var cblAttributes = form[controlId].ToString();
                        if (!string.IsNullOrEmpty(cblAttributes))
                        {
                            foreach (var item in cblAttributes.Split(new[] { ',' },
                                StringSplitOptions.RemoveEmptyEntries))
                            {
                                var selectedAttributeId = int.Parse(item);
                                if (selectedAttributeId > 0)
                                    attributesXml = Domain.Extensions.Catalog.ProductAttributeParserExtensions.AddProductAttribute(attributesXml,
                                        attribute, selectedAttributeId.ToString());
                            }
                        }

                        break;
                    case AttributeControlType.ReadonlyCheckboxes:
                        //load read-only (already server-side selected) values
                        var attributeValues = await _productAttributeService.GetProductAttributeValuesAsync(attribute.Id);
                        foreach (var selectedAttributeId in attributeValues
                            .Where(v => v.IsPreSelected)
                            .Select(v => v.Id)
                            .ToList())
                        {
                            attributesXml = Domain.Extensions.Catalog.ProductAttributeParserExtensions.AddProductAttribute(attributesXml,
                                attribute, selectedAttributeId.ToString());
                        }

                        break;
                    case AttributeControlType.TextBox:
                    case AttributeControlType.MultilineTextbox:
                        ctrlAttributes = form[controlId];
                        if (!string.IsNullOrEmpty(ctrlAttributes))
                        {
                            var enteredText = ctrlAttributes.ToString().Trim();
                            attributesXml = Domain.Extensions.Catalog.ProductAttributeParserExtensions.AddProductAttribute(attributesXml,
                                attribute, enteredText);
                        }

                        break;
                    case AttributeControlType.Datepicker:
                        var date = form[controlId + "_day"];
                        var month = form[controlId + "_month"];
                        var year = form[controlId + "_year"];
                        DateTime? selectedDate = null;
                        try
                        {
                            selectedDate = new DateTime(int.Parse(year), int.Parse(month), int.Parse(date));
                        }
                        catch
                        {
                            //ignore any exception
                        }

                        if (selectedDate.HasValue)
                        {
                            attributesXml = Domain.Extensions.Catalog.ProductAttributeParserExtensions.AddProductAttribute(attributesXml,
                                attribute, selectedDate.Value.ToString("D"));
                        }

                        break;
                    case AttributeControlType.FileUpload:
                        var httpPostedFile = Request.Form.Files[controlId];
                        if (!string.IsNullOrEmpty(httpPostedFile?.FileName))
                        {
                            var fileSizeOk = true;
                            if (attribute.ValidationFileMaximumSize.HasValue)
                            {
                                //compare in bytes
                                var maxFileSizeBytes = attribute.ValidationFileMaximumSize.Value * 1024;
                                if (httpPostedFile.Length > maxFileSizeBytes)
                                {
                                    warnings.Add(string.Format(
                                        await _localizationService.GetResourceAsync("ShoppingCart.MaximumUploadedFileSize"),
                                        attribute.ValidationFileMaximumSize.Value));
                                    fileSizeOk = false;
                                }
                            }

                            if (fileSizeOk)
                            {
                                //save an uploaded file
                                var download = new Download
                                {
                                    DownloadGuid = Guid.NewGuid(),
                                    UseDownloadUrl = false,
                                    DownloadUrl = string.Empty,
                                    DownloadBinary = await _downloadService.GetDownloadBitsAsync(httpPostedFile),
                                    ContentType = httpPostedFile.ContentType,
                                    Filename = _fileProvider.GetFileNameWithoutExtension(httpPostedFile.FileName),
                                    Extension = _fileProvider.GetFileExtension(httpPostedFile.FileName),
                                    IsNew = true
                                };
                                await _downloadService.InsertDownloadAsync(download);

                                //save attribute
                                attributesXml = Domain.Extensions.Catalog.ProductAttributeParserExtensions.AddProductAttribute(attributesXml,
                                    attribute, download.DownloadGuid.ToString());
                            }
                        }

                        break;
                    default:
                        break;
                }
            }

            //validate conditional attributes (if specified)
            foreach (var attribute in attributes)
            {
                var conditionMet = await ProductAttributeParserExtensions.IsConditionMetAsync(attribute, attributesXml);
                if (conditionMet.HasValue && !conditionMet.Value)
                {
                    attributesXml = Domain.Extensions.Catalog.ProductAttributeParserExtensions.RemoveProductAttribute(attributesXml, attribute);
                }
            }
            //attributesXml = ProductAttributeParserExtensions.AddCombinationGaId(attributesXml,Convert.ToInt32(form["GaId"]));
            return attributesXml;
        }

        protected virtual string[] ParseProductTags(string productTags)
        {
            var result = new List<string>();
            if (string.IsNullOrWhiteSpace(productTags))
                return result.ToArray();

            var values = productTags.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var val in values)
                if (!string.IsNullOrEmpty(val.Trim()))
                    result.Add(val.Trim());

            return result.ToArray();
        }

        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task SaveProductWarehouseInventoryAsync(Product product, ProductModel model)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            if (model.ManageInventoryMethodId != (int)ManageInventoryMethod.ManageStock)
                return;

            if (!model.UseMultipleWarehouses)
                return;

            var warehouses = await _shippingService.GetAllWarehousesAsync();

            var formData = Request.Form.ToDictionary(x => x.Key, x => x.Value.ToString());

            foreach (var warehouse in warehouses)
            {
                //parse stock quantity
                var stockQuantity = 0;
                foreach (var formKey in formData.Keys)
                {
                    if (!formKey.Equals($"warehouse_qty_{warehouse.Id}", StringComparison.InvariantCultureIgnoreCase))
                        continue;

                    int.TryParse(formData[formKey], out stockQuantity);
                    break;
                }

                //parse reserved quantity
                var reservedQuantity = 0;
                foreach (var formKey in formData.Keys)
                    if (formKey.Equals($"warehouse_reserved_{warehouse.Id}", StringComparison.InvariantCultureIgnoreCase))
                    {
                        int.TryParse(formData[formKey], out reservedQuantity);
                        break;
                    }

                //parse "used" field
                var used = false;
                foreach (var formKey in formData.Keys)
                    if (formKey.Equals($"warehouse_used_{warehouse.Id}", StringComparison.InvariantCultureIgnoreCase))
                    {
                        int.TryParse(formData[formKey], out var tmp);
                        used = tmp == warehouse.Id;
                        break;
                    }

                //quantity change history message
                var message = $"{await _localizationService.GetResourceAsync("Admin.StockQuantityHistory.Messages.MultipleWarehouses")} {await _localizationService.GetResourceAsync("Admin.StockQuantityHistory.Messages.Edit")}";

                var existingPwI = (await _productService.GetAllProductWarehouseInventoryRecordsAsync(product.Id)).FirstOrDefault(x => x.WarehouseId == warehouse.Id);
                if (existingPwI != null)
                {
                    if (used)
                    {
                        var previousStockQuantity = existingPwI.StockQuantity;

                        //update existing record
                        existingPwI.StockQuantity = stockQuantity;
                        existingPwI.ReservedQuantity = reservedQuantity;
                        await _productService.UpdateProductWarehouseInventoryAsync(existingPwI);

                        //quantity change history
                        await _productService.AddStockQuantityHistoryEntryAsync(product, existingPwI.StockQuantity - previousStockQuantity, existingPwI.StockQuantity,
                            existingPwI.WarehouseId, message);
                    }
                    else
                    {
                        //delete. no need to store record for qty 0
                        await _productService.DeleteProductWarehouseInventoryAsync(existingPwI);

                        //quantity change history
                        await _productService.AddStockQuantityHistoryEntryAsync(product, -existingPwI.StockQuantity, 0, existingPwI.WarehouseId, message);
                    }
                }
                else
                {
                    if (!used)
                        continue;

                    //no need to insert a record for qty 0
                    existingPwI = new ProductWarehouseInventory
                    {
                        WarehouseId = warehouse.Id,
                        ProductId = product.Id,
                        StockQuantity = stockQuantity,
                        ReservedQuantity = reservedQuantity
                    };

                    await _productService.InsertProductWarehouseInventoryAsync(existingPwI);

                    //quantity change history
                    await _productService.AddStockQuantityHistoryEntryAsync(product, existingPwI.StockQuantity, existingPwI.StockQuantity,
                        existingPwI.WarehouseId, message);
                }
            }
        }

        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task SaveConditionAttributesAsync(ProductAttributeMapping productAttributeMapping,
            ProductAttributeConditionModel model, IFormCollection form)
        {
            string attributesXml = null;
            if (model.EnableCondition)
            {
                var attribute = await _productAttributeService.GetProductAttributeMappingByIdAsync(model.SelectedProductAttributeId);
                if (attribute != null)
                {
                    var controlId = $"{SiteGeekCatalogDefaults.ProductAttributePrefix}{attribute.Id}";
                    switch (attribute.AttributeControlType)
                    {
                        case AttributeControlType.DropdownList:
                        case AttributeControlType.RadioList:
                        case AttributeControlType.ColorSquares:
                        case AttributeControlType.ImageSquares:
                            var ctrlAttributes = form[controlId];
                            if (!StringValues.IsNullOrEmpty(ctrlAttributes))
                            {
                                var selectedAttributeId = int.Parse(ctrlAttributes);
                                //for conditions we should empty values save even when nothing is selected
                                //otherwise "attributesXml" will be empty
                                //hence we won't be able to find a selected attribute
                                attributesXml = Domain.Extensions.Catalog.ProductAttributeParserExtensions.AddProductAttribute(null, attribute,
                                    selectedAttributeId > 0 ? selectedAttributeId.ToString() : string.Empty);
                            }
                            else
                            {
                                //for conditions we should empty values save even when nothing is selected
                                //otherwise "attributesXml" will be empty
                                //hence we won't be able to find a selected attribute
                                attributesXml = Domain.Extensions.Catalog.ProductAttributeParserExtensions.AddProductAttribute(null,
                                    attribute, string.Empty);
                            }

                            break;
                        case AttributeControlType.Checkboxes:
                            var cblAttributes = form[controlId];
                            if (!StringValues.IsNullOrEmpty(cblAttributes))
                            {
                                var anyValueSelected = false;
                                foreach (var item in cblAttributes.ToString()
                                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                                {
                                    var selectedAttributeId = int.Parse(item);
                                    if (selectedAttributeId <= 0)
                                        continue;

                                    attributesXml = Domain.Extensions.Catalog.ProductAttributeParserExtensions.AddProductAttribute(attributesXml,
                                        attribute, selectedAttributeId.ToString());
                                    anyValueSelected = true;
                                }

                                if (!anyValueSelected)
                                {
                                    //for conditions we should save empty values even when nothing is selected
                                    //otherwise "attributesXml" will be empty
                                    //hence we won't be able to find a selected attribute
                                    attributesXml = Domain.Extensions.Catalog.ProductAttributeParserExtensions.AddProductAttribute(null,
                                        attribute, string.Empty);
                                }
                            }
                            else
                            {
                                //for conditions we should save empty values even when nothing is selected
                                //otherwise "attributesXml" will be empty
                                //hence we won't be able to find a selected attribute
                                attributesXml = Domain.Extensions.Catalog.ProductAttributeParserExtensions.AddProductAttribute(null,
                                    attribute, string.Empty);
                            }

                            break;
                        case AttributeControlType.ReadonlyCheckboxes:
                        case AttributeControlType.TextBox:
                        case AttributeControlType.MultilineTextbox:
                        case AttributeControlType.Datepicker:
                        case AttributeControlType.FileUpload:
                        default:
                            //these attribute types are supported as conditions
                            break;
                    }
                }
            }

            productAttributeMapping.ConditionAttributeXml = attributesXml ?? string.Empty;
            await _productAttributeService.UpdateProductAttributeMappingAsync(productAttributeMapping);
        }

        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task GenerateAttributeCombinationsAsync(Product product, IList<int> allowedAttributeIds = null)
        {
            var allAttributesXml = await ProductAttributeParserExtensions.GenerateAllCombinationsAsync(product, true, allowedAttributeIds);
            foreach (var attributesXml in allAttributesXml)
            {
                var existingCombination = await ProductAttributeParserExtensions.FindProductAttributeCombinationAsync(product, attributesXml);

                //already exists?
                if (existingCombination != null)
                    continue;

                //new one
                var warnings = new List<string>();
                warnings.AddRange(await _shoppingCartService.GetShoppingCartItemAttributeWarningsAsync(await _workContext.GetCurrentCustomerAsync(),
                    ShoppingCartType.ShoppingCart, product, 1, attributesXml, true, true));
                if (warnings.Count != 0)
                    continue;

                //save combination
                var combination = new ProductAttributeCombination
                {
                    ProductId = product.Id,
                    AttributesXml = attributesXml,
                    StockQuantity = 0,
                    AllowOutOfStockOrders = false,
                    Sku = null,
                    ManufacturerPartNumber = null,
                    Gtin = null,
                    OverriddenPrice = null,
                    NotifyAdminForQuantityBelow = 1,
                    PictureId = 0
                };
                await _productAttributeService.InsertProductAttributeCombinationAsync(combination);
            }
        }

        #endregion

        #region Methods

        #region Product list / create / edit / delete

        public virtual IActionResult Index()
        {
            return RedirectToAction("List");
        }

        public virtual async Task<IActionResult> List()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //prepare model
            var model = await _productModelFactory.PrepareProductSearchModelAsync(new ProductSearchModel());

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> ProductList(ProductSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _productModelFactory.PrepareProductListModelAsync(searchModel);

            return Json(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> ProductCombinationsList(ProductSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return await AccessDeniedDataTablesJson();

            var _searchModel = new ProductAttributeCombinationSearchModel()
            {
                ProductId = 0,
                AvailablePageSizes = searchModel.AvailablePageSizes,
                CombinationProductNameSearch = searchModel.SearchProductName,
                CustomProperties = searchModel.CustomProperties,
                Draw = searchModel.Draw,
                Length = searchModel.Length,
                Start = searchModel.Start,
                PriceStatusId = searchModel.SearchIncludePriceStatusId,
                QuantityStatusId = searchModel.SearchIncludeStockQuantityStatusId
            };

            //prepare model
            var model = await _productModelFactory.PrepareCombinationsByIdProductListModelAsync(_searchModel, null);

            return Json(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> FestivalList(FestivalProductSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _productFestivalModelFactory.PrepareFestivalProductModelAsync(searchModel);

            return Json(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> CombinationProductList(ProductAttributeCombinationSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return await AccessDeniedDataTablesJson();
            var product = await _productService.GetProductByIdAsync(searchModel.ProductId);
            //prepare model

            var model = await _productModelFactory.PrepareCombinationsByIdProductListModelAsync(searchModel, product);

            return Json(model);
        }

        [HttpPost, ActionName("List")]
        [FormValueRequired("go-to-product-by-sku")]
        public virtual async Task<IActionResult> GoToSku(ProductSearchModel searchModel)
        {
            //try to load a product entity, if not found, then try to load a product attribute combination
            var productId = (await _productService.GetProductBySkuAsync(searchModel.GoDirectlyToSku))?.Id
                ?? (await _productAttributeService.GetProductAttributeCombinationBySkuAsync(searchModel.GoDirectlyToSku))?.ProductId;

            if (productId != null)
                return RedirectToAction("Edit", "Product", new { id = productId });

            //not found
            return await List();
        }

        public virtual async Task<IActionResult> Create(bool showtour = false)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //validate maximum number of products per vendor
            if (_vendorSettings.MaximumProductNumber > 0 && await _workContext.GetCurrentVendorAsync() != null
                && await _productService.GetNumberOfProductsByVendorIdAsync((await _workContext.GetCurrentVendorAsync()).Id) >= _vendorSettings.MaximumProductNumber)
            {
                _notificationService.ErrorNotification(string.Format(await _localizationService.GetResourceAsync("Admin.Catalog.Products.ExceededMaximumNumber"),
                    _vendorSettings.MaximumProductNumber));
                return RedirectToAction("List");
            }

            //prepare model
            var model = await _productModelFactory.PrepareProductModelAsync(new ProductModel(), null);

            //show configuration tour
            if (showtour)
            {
                var hideCard = await _genericAttributeService.GetAttributeAsync<bool>(await _workContext.GetCurrentCustomerAsync(), SiteGeekCustomerDefaults.HideConfigurationStepsAttribute);

                var closeCard = await _genericAttributeService.GetAttributeAsync<bool>(await _workContext.GetCurrentCustomerAsync(), SiteGeekCustomerDefaults.CloseConfigurationStepsAttribute);

                if (!hideCard && !closeCard)
                    ViewBag.ShowTour = true;
            }

            return View(model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        public virtual async Task<IActionResult> Create(ProductModel model, bool continueEditing)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //validate maximum number of products per vendor
            if (_vendorSettings.MaximumProductNumber > 0 && await _workContext.GetCurrentVendorAsync() != null
                && await _productService.GetNumberOfProductsByVendorIdAsync((await _workContext.GetCurrentVendorAsync()).Id) >= _vendorSettings.MaximumProductNumber)
            {
                _notificationService.ErrorNotification(string.Format(await _localizationService.GetResourceAsync("Admin.Catalog.Products.ExceededMaximumNumber"),
                    _vendorSettings.MaximumProductNumber));
                return RedirectToAction("List");
            }
            if (model.Price > 0 && model.OldPrice > 0 && model.Price == model.OldPrice)
            {
                _notificationService.ErrorNotification(await _localizationService.GetResourceAsync("admin.product.error.oldpriceequalsprice"));
                model = await _productModelFactory.PrepareProductModelAsync(model, null, true);
                return View(model);
            }
            if (model.OldPrice > 0 && model.OldPrice < model.Price)
            {
                _notificationService.ErrorNotification(await _localizationService.GetResourceAsync("admin.product.error.oldpricelowerprice"));
                model = await _productModelFactory.PrepareProductModelAsync(model, null, true);
                return View(model);
            }
            ModelState.Remove("GuarantyId");
            if (ModelState.IsValid)
            {
                //a vendor should have access only to his products
                if (await _workContext.GetCurrentVendorAsync() != null)
                    model.VendorId = (await _workContext.GetCurrentVendorAsync()).Id;

                //vendors cannot edit "Show on home page" property
                if (await _workContext.GetCurrentVendorAsync() != null && model.ShowOnHomepage)
                    model.ShowOnHomepage = false;

                //product
                var product = model.ToEntity<Product>();
                product.CreatedOnUtc = DateTime.UtcNow;
                product.UpdatedOnUtc = DateTime.UtcNow;
                product.Color = model.Color;
                product.AllowBackInStockSubscriptions = true;

                //check product bundle to set the price manually
                //set product bundle forced
                var bundleProductTemplate = (await _productTemplateService.GetAllProductTemplatesAsync()).Where(pt => pt.Name.ToLower() == "bundle product").FirstOrDefault();
                if (bundleProductTemplate != null && bundleProductTemplate.Id == model.ProductTemplateId)
                {
                    product.Forced = true;
                    product.Price = 0;
                }

                await _productService.InsertProductAsync(product);

                //search engine name
                model.SeName = await _urlRecordService.ValidateSeNameAsync(product, model.SeName, product.Name, true);
                await _urlRecordService.SaveSlugAsync(product, model.SeName, 0);

                //locales
                await UpdateLocalesAsync(product, model);
                product.MetaDescription = string.IsNullOrEmpty(product.MetaDescription) ?
                    product.ShortDescription :
                    product.MetaDescription;

                product.MetaTitle = string.IsNullOrEmpty(product.MetaTitle) ?
                    product.MetaTitle :
                    product.MetaTitle;



                //categories
                await SaveCategoryMappingsAsync(product, model);

                //manufacturers
                await SaveManufacturerMappingsAsync(product, model);

                //ACL (customer roles)
                await SaveProductAclAsync(product, model);

                //stores
                await _productService.UpdateProductStoreMappingsAsync(product, model.SelectedStoreIds);

                //discounts
                await SaveDiscountMappingsAsync(product, model);

                //tags
                await _productTagService.UpdateProductTagsAsync(product, ParseProductTags(model.ProductTags));

                //warehouses
                await SaveProductWarehouseInventoryAsync(product, model);

                //quantity change history
                await _productService.AddStockQuantityHistoryEntryAsync(product, product.StockQuantity, product.StockQuantity, product.WarehouseId,
                    await _localizationService.GetResourceAsync("Admin.StockQuantityHistory.Messages.Edit"));

                //activity log
                await _customerActivityService.InsertActivityAsync("AddNewProduct",
                    string.Format(await _localizationService.GetResourceAsync("ActivityLog.AddNewProduct"), product.Name), product);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Catalog.Products.Added"));

                if (!continueEditing)
                    return RedirectToAction("List");

                return RedirectToAction("Edit", new { id = product.Id });
            }

            //prepare model
            model = await _productModelFactory.PrepareProductModelAsync(model, null, true);

            //if we got this far, something failed, redisplay form 
            return View(model);
        }

        public virtual async Task<IActionResult> Edit(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();
            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null || product.Deleted)
                return RedirectToAction("List");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                return RedirectToAction("List");

            //prepare model
            var model = await _productModelFactory.PrepareProductModelAsync(null, product);

            return View(model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        public virtual async Task<IActionResult> Edit(ProductModel model, bool continueEditing)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(model.Id);

            string lastName = product.Name;
            decimal lastPrice = product.Price;
            bool lastPublished = product.Published;
            int lastStockQuantity = product.StockQuantity;
            string lastProductName = product.Name;
            string lastShortDescription = product.ShortDescription;
            string lastFullDescription = product.FullDescription;
            string lastSku = product.Sku;
            int? lastGuaranty = product.GuarantyId;
            string lastColor = product.Color;
            string lastManufacturerPartNumber = product.ManufacturerPartNumber;
            decimal lastOldPrice = product.OldPrice;
            bool lastDisableBuyButton = product.DisableBuyButton;
            bool lastDisableWishlistButton = product.DisableWishlistButton;
            decimal lastOrderMinimumQuantity = product.OrderMinimumQuantity;
            decimal lastOrderMaximumQuantity = product.OrderMaximumQuantity;
            bool lastDisplayStockAvailability = product.DisplayStockAvailability;
            bool lastIsShipEnabled = product.IsShipEnabled;
            bool lastIsFreeShipping = product.IsFreeShipping;
            int lastManageInventoryMethodId = product.ManageInventoryMethodId;
            string lastMetaTitle = product.MetaTitle;
            string lastMetaKeywords = product.MetaKeywords;
            string lastMetaDescription = product.MetaDescription;
            DateTime? lastAvailableEndDateTimeUtc = product.AvailableEndDateTimeUtc;

            IList<int> lastCategoryIds = (await _categoryService.GetProductCategoriesByProductIdAsync(product.Id, true))
            .Select(productCategory => productCategory.CategoryId).ToList();

            IList<int> lastManufactureIds = (await _manufacturerService.GetProductManufacturersByProductIdAsync(product.Id, true))
                        .Select(productManufacturer => productManufacturer.ManufacturerId).ToList();

            string lastSeName = await _urlRecordService.GetSeNameAsync
                (product, 0, true, false);

            //var test = await _urlRecordService.GetSeNameAsync(product, 0, true, false);


            if (product == null || product.Deleted)
                return RedirectToAction("List");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                return RedirectToAction("List");

            //check product bundle to set the price manually
            //set product bundle forced
            //if ((await _productTemplateService.GetAllProductTemplatesAsync()).Where(pt => pt.Name.ToLower() == "bundle product").FirstOrDefault().Id == model.ProductTemplateId)
            //{
            //    product.Forced = true;
            //    (model.OldPrice, model.Price, _, _) = await _priceCalculationService.GetFinalPriceAsync(product, await _workContext.GetCurrentCustomerAsync());
            //    model.StockQuantity = await _productService.GetTotalStockQuantityAsync(product);
            //}
            //else
            //{
            //    product.Forced = false;
            //}
            //check if the product quantity has been changed while we were editing the product
            //and if it has been changed then we show error notification
            //and redirect on the editing page without data saving

            //if (product.StockQuantity != model.LastStockQuantity)
            //{
            //    _notificationService.ErrorNotification(await _localizationService.GetResourceAsync("Admin.Catalog.Products.Fields.StockQuantity.ChangedWarning"));
            //    return RedirectToAction("Edit", new { id = product.Id });
            //}

            //if (model.OldPrice > 0 && model.OldPrice < model.Price)
            //{
            //    _notificationService.ErrorNotification(await _localizationService.GetResourceAsync("admin.product.error.oldpricelowerprice"));
            //    return RedirectToAction("Edit", new { id = product.Id });
            //}

            ModelState.Remove(nameof(model.GuarantyId));
            if (ModelState.IsValid)
            {
                //a vendor should have access only to his products
                if (await _workContext.GetCurrentVendorAsync() != null)
                    model.VendorId = (await _workContext.GetCurrentVendorAsync()).Id;

                //we do not validate maximum number of products per vendor when editing existing products (only during creation of new products)
                //vendors cannot edit "Show on home page" property
                if (await _workContext.GetCurrentVendorAsync() != null && model.ShowOnHomepage != product.ShowOnHomepage)
                    model.ShowOnHomepage = product.ShowOnHomepage;

                //some previously used values
                var prevTotalStockQuantity = await _productService.GetTotalStockQuantityAsync(product);
                var prevDownloadId = product.DownloadId;
                var prevSampleDownloadId = product.SampleDownloadId;
                var previousStockQuantity = product.StockQuantity;
                var previousWarehouseId = product.WarehouseId;
                var previousProductType = product.ProductType;
                var existingRequiredProductIds = product.RequiredProductIds;

                //product
                product = model.ToEntity(product);

                // For bundle (grouped) products, bundle item IDs are managed live via the
                // AssociatedProducts popup/grid in RequiredProductIds; never let a stale hidden
                // form value overwrite them on main product save.
                if (product.ProductType == ProductType.GroupedProduct)
                {
                    product.RequiredProductIds = existingRequiredProductIds ?? string.Empty;
                    product.RequireOtherProducts = false;
                }

                //manage inventory for combinated products
                var combinations = await _productAttributeService.GetAllProductAttributeCombinationsAsync(product.Id);
                if (combinations.Any())
                    product.ManageInventoryMethod = ManageInventoryMethod.ManageStockByAttributes;
                product.UpdatedOnUtc = DateTime.UtcNow;
                await _productService.UpdateProductAsync(product);

                //remove associated products when switching from Bundle (Grouped) back to Simple
                if (previousProductType == ProductType.GroupedProduct && product.ProductType == ProductType.SimpleProduct)
                {
                    var storeId = (await _storeContext.GetCurrentStoreAsync())?.Id ?? 0;
                    var vendorId = (await _workContext.GetCurrentVendorAsync())?.Id ?? 0;

                    var associatedProducts = await _productService.GetAssociatedProductsAsync(product.Id, storeId, vendorId, showHidden: true);
                    foreach (var associatedProduct in associatedProducts)
                    {
                        associatedProduct.ParentGroupedProductId = 0;
                        await _productService.UpdateProductAsync(associatedProduct);
                    }

                    if (!product.RequireOtherProducts && !string.IsNullOrWhiteSpace(product.RequiredProductIds))
                    {
                        product.RequiredProductIds = string.Empty;
                        await _productService.UpdateProductAsync(product);
                    }
                }

                //search engine name
                model.SeName = await _urlRecordService.ValidateSeNameAsync(product, model.SeName, product.Name, true);
                await _urlRecordService.SaveSlugAsync(product, model.SeName, 0);

                //locales
                await UpdateLocalesAsync(product, model);
                product.MetaDescription = string.IsNullOrEmpty(product.MetaDescription) ?
                    product.ShortDescription :
                    product.MetaDescription;

                product.MetaTitle = string.IsNullOrEmpty(product.MetaTitle) ?
                    product.Name :
                    product.MetaTitle;


                //tags
                await _productTagService.UpdateProductTagsAsync(product, ParseProductTags(model.ProductTags));

                //warehouses
                await SaveProductWarehouseInventoryAsync(product, model);

                //categories
                await SaveCategoryMappingsAsync(product, model);

                //manufacturers
                await SaveManufacturerMappingsAsync(product, model);

                //ACL (customer roles)
                await SaveProductAclAsync(product, model);

                //stores
                await _productService.UpdateProductStoreMappingsAsync(product, model.SelectedStoreIds);

                //discounts
                await SaveDiscountMappingsAsync(product, model);

                //picture seo names
                await UpdatePictureSeoNamesAsync(product);

                //back in stock notifications
                if (product.BackorderMode == BackorderMode.NoBackorders
                    && product.AllowBackInStockSubscriptions
                    && await _productService.GetTotalStockQuantityAsync(product) > 0
                    && prevTotalStockQuantity <= 0
                    && product.Published
                    && !product.DisableBuyButton
                    && !product.Deleted)
                {
                    await _backInStockSubscriptionService.SendNotificationsToSubscribersAsync(product);
                }

                //delete an old "download" file (if deleted or updated)
                if (prevDownloadId > 0 && prevDownloadId != product.DownloadId)
                {
                    var prevDownload = await _downloadService.GetDownloadByIdAsync(prevDownloadId);
                    if (prevDownload != null)
                        await _downloadService.DeleteDownloadAsync(prevDownload);
                }

                //delete an old "sample download" file (if deleted or updated)
                if (prevSampleDownloadId > 0 && prevSampleDownloadId != product.SampleDownloadId)
                {
                    var prevSampleDownload = await _downloadService.GetDownloadByIdAsync(prevSampleDownloadId);
                    if (prevSampleDownload != null)
                        await _downloadService.DeleteDownloadAsync(prevSampleDownload);
                }

                //quantity change history
                if (previousWarehouseId != product.WarehouseId)
                {
                    //warehouse is changed 
                    //compose a message
                    var oldWarehouseMessage = string.Empty;
                    if (previousWarehouseId > 0)
                    {
                        var oldWarehouse = await _shippingService.GetWarehouseByIdAsync(previousWarehouseId);
                        if (oldWarehouse != null)
                            oldWarehouseMessage = string.Format(await _localizationService.GetResourceAsync("Admin.StockQuantityHistory.Messages.EditWarehouse.Old"), oldWarehouse.Name);
                    }

                    var newWarehouseMessage = string.Empty;
                    if (product.WarehouseId > 0)
                    {
                        var newWarehouse = await _shippingService.GetWarehouseByIdAsync(product.WarehouseId);
                        if (newWarehouse != null)
                            newWarehouseMessage = string.Format(await _localizationService.GetResourceAsync("Admin.StockQuantityHistory.Messages.EditWarehouse.New"), newWarehouse.Name);
                    }

                    var message = string.Format(await _localizationService.GetResourceAsync("Admin.StockQuantityHistory.Messages.EditWarehouse"), oldWarehouseMessage, newWarehouseMessage);

                    //record history
                    await _productService.AddStockQuantityHistoryEntryAsync(product, -previousStockQuantity, 0, previousWarehouseId, message);
                    await _productService.AddStockQuantityHistoryEntryAsync(product, product.StockQuantity, product.StockQuantity, product.WarehouseId, message);
                }
                else
                {
                    await _productService.AddStockQuantityHistoryEntryAsync(product, product.StockQuantity - previousStockQuantity, product.StockQuantity,
                        product.WarehouseId, await _localizationService.GetResourceAsync("Admin.StockQuantityHistory.Messages.Edit"));
                }

                if (model.IsFreeShipping != product.IsFreeShipping)
                {
                    var childs = await _productService.SearchProductsByParentId(product.Id);
                    foreach (var p in childs)
                    {
                        p.IsFreeShipping = model.IsFreeShipping;
                        await _productService.UpdateProductAsync(p);
                    }
                }

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Catalog.Products.Updated"));

                if (!continueEditing)
                    return RedirectToAction("List");

                HttpContext.Response.Headers.Add("Clear-Site-Data", "cache");
                return RedirectToAction("Edit", new { id = product.Id });
            }

            //prepare model
            model = await _productModelFactory.PrepareProductModelAsync(model, product, true);

            //if we got this far, something failed, redisplay form
            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> UpdatePriceAdjustmen(ProductAttributeValueModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //try to get a product attribute value with the specified id
            var productAttributeValue = await _productAttributeService.GetProductAttributeValueByIdAsync(model.Id);
            if (productAttributeValue == null)
                return RedirectToAction("List", "Product");
            var priceAdjusment = productAttributeValue.PriceAdjustment;

            //try to get a product attribute mapping with the specified id
            var productAttributeMapping = await _productAttributeService.GetProductAttributeMappingByIdAsync(productAttributeValue.ProductAttributeMappingId);
            if (productAttributeMapping == null)
                return RedirectToAction("List", "Product");

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(productAttributeMapping.ProductId)
                ?? throw new ArgumentException("No product found with the specified id");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                return RedirectToAction("List", "Product");


            productAttributeValue = model.ToEntity(productAttributeValue);
            var attributeValue = await _productAttributeService.GetProductAttributeValueByIdNoCashingAsync(productAttributeValue.Id);
            attributeValue.PriceAdjustment = decimal.Parse(model.PriceAdjustmentStr);
            await _productAttributeService.UpdateProductAttributeValueAsync(attributeValue);

            var thisProduct = await _productService.GetProductByIdAsync(attributeValue.AssociatedProductId);

            if (thisProduct != null)
            {
                thisProduct.Price = attributeValue.PriceAdjustment;
                await _productService.UpdateProductAsync(thisProduct);

                await _productService.UpdateCombinationsBasedOnSingleValue(
                    productAttributeMapping.ProductId, model.ProductAttributeMappingId, thisProduct,
                    model.IsPublished, model.Quantity);
            }

            //activity log
            if (priceAdjusment != decimal.Parse(model.PriceAdjustmentStr))
                await _customerActivityService.InsertActivityAsync("UpdatePriceAdjustment",
                    string.Format(await _localizationService.GetResourceAsync
                    ("ActivityLog.UpdatePriceAdjustment"),
                    $"{product.Name} و آیدی {product.Id}", priceAdjusment,
                    decimal.Parse(model.PriceAdjustmentStr)), product);

            //await UpdateLocalesAsync(attributeValue, model);

            ViewBag.RefreshPage = true;
            return new NullJsonResult();
        }

        [HttpPost]
        public virtual async Task<IActionResult> Delete(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null)
                return RedirectToAction("List");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                return RedirectToAction("List");

            // Detach any legacy child products pointing to this bundle before deleting it
            if (product.ProductType == ProductType.GroupedProduct)
            {
                var associatedProducts = await _productService.GetAssociatedProductsAsync(product.Id, showHidden: true);
                foreach (var associatedProduct in associatedProducts)
                {
                    associatedProduct.ParentGroupedProductId = 0;
                    await _productService.UpdateProductAsync(associatedProduct);
                }
            }

            await _productService.DeleteProductAsync(product);

            #region delete combination
            //var combination = await _productAttributeService.GetAllProductAttributeCombinationsAsync(product.Id);
            //if (combination.Any())
            //{
            //    await _productAttributeService.DeleteProductAttributeCombinationsAsync(combination);
            //}
            //activity log
            #endregion

            await _customerActivityService.InsertActivityAsync("DeleteProduct",
                string.Format(await _localizationService.GetResourceAsync("ActivityLog.DeleteProduct"), product.Name), product);

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Catalog.Products.Deleted"));

            return RedirectToAction("List");
        }

        [HttpPost]
        public virtual async Task<IActionResult> DeleteSelected(ICollection<int> selectedIds)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            if (selectedIds != null)
            {
                var products = await (await _productService.GetProductsByIdsAsync(selectedIds.ToArray()))
                       .WhereAwait(async p => await _workContext.GetCurrentVendorAsync() == null || p.VendorId == (await _workContext.GetCurrentVendorAsync()).Id).ToListAsync();
                foreach (var groupedProd in products.Where(p => p.ProductType == ProductType.GroupedProduct))
                {
                    var associatedProducts = await _productService.GetAssociatedProductsAsync(groupedProd.Id, showHidden: true);
                    foreach (var associatedProduct in associatedProducts)
                    {
                        associatedProduct.ParentGroupedProductId = 0;
                        await _productService.UpdateProductAsync(associatedProduct);
                    }
                }
                await _productService.DeleteProductsAsync(products);
                foreach (var product in products)
                {
                    //activity log
                    await _customerActivityService.InsertActivityAsync("DeleteProduct",
                        string.Format(await _localizationService.GetResourceAsync("ActivityLog.DeleteProduct"), product.Name), product);
                }
            }

            return Json(new { Result = true });
        }
        [HttpPost]
        public virtual async Task<IActionResult> DisableBuyButtonSelected
            (ICollection<int> selectedIds, bool disabled)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            if (selectedIds != null)
            {
                //var products = await (await _productService.GetProductsByIdsAsync(selectedIds.ToArray()))
                //       .WhereAwait(async p => await _workContext.GetCurrentVendorAsync() == null || p.VendorId == (await _workContext.GetCurrentVendorAsync()).Id).ToListAsync();
                await _productService.DisableBuyButtonProductsAsync(selectedIds, disabled);
            }

            return Json(new { Result = true });
        }

        [HttpPost]
        public virtual async Task<IActionResult> CopyProduct(ProductModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            var copyModel = model.CopyProductModel;
            try
            {
                var originalProduct = await _productService.GetProductByIdAsync(copyModel.Id);

                //a vendor should have access only to his products
                if (await _workContext.GetCurrentVendorAsync() != null && originalProduct.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                    return RedirectToAction("List");

                var newProduct = await _copyProductService.CopyProductAsync(originalProduct, copyModel.Name, copyModel.Published, copyModel.CopyImages);

                //activity log
                await _customerActivityService.InsertActivityAsync("CopyProduct",
                    string.Format(await _localizationService.GetResourceAsync("ActivityLog.CopyProduct"), originalProduct.Name), originalProduct);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Catalog.Products.Copied"));

                return RedirectToAction("Edit", new { id = newProduct.Id });
            }
            catch (Exception exc)
            {
                _notificationService.ErrorNotification(exc.Message);
                return RedirectToAction("Edit", new { id = copyModel.Id });
            }
        }

        public virtual async Task<Product> CopyBasedProduct(int productID, string name, string garantyName)
        {
            try
            {
                var originalProduct = await _productService.GetProductByIdAsync(productID);
                name = originalProduct.Name + " - " + name;
                if (!string.IsNullOrEmpty(garantyName))
                    name = name + " - " + garantyName;
                var newProduct = await _copyProductService.CopyProductAsync(originalProduct, name, false, false, false);
                newProduct.ParentGroupedProductId = productID;
                newProduct.ProductType = ProductType.SimpleProduct;
                newProduct.DisableBuyButton = false;
                await _productService.UpdateProductAsync(newProduct);
                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Catalog.ProductSpec.Copied"));
                return newProduct;
            }
            catch (Exception exc)
            {
                _notificationService.ErrorNotification(exc.Message);
                return null;
            }
        }

        //action displaying notification (warning) to a store owner that entered SKU already exists
        public virtual async Task<IActionResult> SkuReservedWarning(int productId, string sku)
        {
            string message;

            //check whether product with passed SKU already exists
            var productBySku = await _productService.GetProductBySkuAsync(sku);
            if (productBySku != null)
            {
                if (productBySku.Id == productId)
                    return Json(new { Result = string.Empty });

                message = string.Format(await _localizationService.GetResourceAsync("Admin.Catalog.Products.Fields.Sku.Reserved"), productBySku.Name);
                return Json(new { Result = message });
            }

            //check whether combination with passed SKU already exists
            var combinationBySku = await _productAttributeService.GetProductAttributeCombinationBySkuAsync(sku);
            if (combinationBySku == null)
                return Json(new { Result = string.Empty });

            message = string.Format(await _localizationService.GetResourceAsync("Admin.Catalog.Products.ProductAttributes.AttributeCombinations.Fields.Sku.Reserved"),
                (await _productService.GetProductByIdAsync(combinationBySku.ProductId))?.Name);

            return Json(new { Result = message });
        }

        [HttpPost]
        public virtual async Task<IActionResult> ProductPriceAndStockQuantityUpdate(ProductModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            if (await _productAttributeService.IsAnyAttributeByProductId(model.Id))
            {
                //_notificationService.ErrorNotification("IsAttributes");
                return new NullJsonResult();
            }

            var product = await _productService.GetProductByIdAsync(model.Id);

            product.Price = model.Price;
            product.StockQuantity = model.StockQuantity == 0 ?
                int.Parse(model.StockQuantityStr) :
                model.StockQuantity;

            await _productService.UpdateProductAsync(product);

            return new NullJsonResult();
        }

        #endregion

        #region Required products

        [HttpPost]
        public virtual async Task<IActionResult> LoadProductFriendlyNames(string productIds)
        {
            var result = string.Empty;

            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return Json(new { Text = result });

            if (string.IsNullOrWhiteSpace(productIds))
                return Json(new { Text = result });

            var ids = new List<int>();
            var rangeArray = productIds
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .ToList();

            foreach (var str1 in rangeArray)
            {
                if (int.TryParse(str1, out var tmp1))
                    ids.Add(tmp1);
            }

            var products = await _productService.GetProductsByIdsAsync(ids.ToArray());
            for (var i = 0; i <= products.Count - 1; i++)
            {
                result += products[i].Name;
                if (i != products.Count - 1)
                    result += ", ";
            }

            return Json(new { Text = result });
        }

        public virtual async Task<IActionResult> RequiredProductAddPopup()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //prepare model
            var model = await _productModelFactory.PrepareAddRequiredProductSearchModelAsync(new AddRequiredProductSearchModel());

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> RequiredProductAddPopupList(AddRequiredProductSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _productModelFactory.PrepareAddRequiredProductListModelAsync(searchModel);

            return Json(model);
        }

        #endregion

        #region Related products

        [HttpPost]
        public virtual async Task<IActionResult> RelatedProductList(RelatedProductSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return await AccessDeniedDataTablesJson();

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(searchModel.ProductId)
                ?? throw new ArgumentException("No product found with the specified id");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                return Content("This is not your product");

            //prepare model
            var model = await _productModelFactory.PrepareRelatedProductListModelAsync(searchModel, product);

            return Json(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> GiftProductList(GiftProductSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return await AccessDeniedDataTablesJson();

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(searchModel.ProductId)
                ?? throw new ArgumentException("No product found with the specified id");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                return Content("This is not your product");

            //prepare model
            var model = await _productModelFactory.PrepareGiftProductListModelAsync(searchModel, product);

            return Json(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> RelatedProductUpdate(RelatedProductModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //try to get a related product with the specified id
            var relatedProduct = await _productService.GetRelatedProductByIdAsync(model.Id)
                ?? throw new ArgumentException("No related product found with the specified id");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null)
            {
                var product = await _productService.GetProductByIdAsync(relatedProduct.ProductId1);
                if (product != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                    return Content("This is not your product");
            }

            relatedProduct.DisplayOrder = model.DisplayOrder;
            await _productService.UpdateRelatedProductAsync(relatedProduct);

            return new NullJsonResult();
        }

        [HttpPost]
        public virtual async Task<IActionResult> ProductAttributeCombinationUpdate(ProductAttributeCombinationModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //try to get a combination with the specified id
            var combination = await _productAttributeService.GetProductAttributeCombinationByIdAsync(model.Id);
            if (combination == null)
                return RedirectToAction("List", "Product");

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(combination.ProductId);
            if (product == null)
                return RedirectToAction("List", "Product");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                return RedirectToAction("List", "Product");

            //attributes
            var warnings = new List<string>();

            if (!warnings.Any() && ModelState.IsValid)
            {
                var previousStockQuantity = combination.StockQuantity;

                combination.StockQuantity = model.StockQuantityStr == 0 ? model.StockQuantity : model.StockQuantityStr;
                combination.OverriddenPrice = (model.Price == 0 || model.Price == null) ? model.OverriddenPrice : model.Price;
                combination.OldPrice = model.OldPrice;
                await _productAttributeService.UpdateProductAttributeCombinationAsync(combination);

                //quantity change history
                await _productService.AddStockQuantityHistoryEntryAsync(product, combination.StockQuantity - previousStockQuantity, combination.StockQuantity,
                    message: await _localizationService.GetResourceAsync("Admin.StockQuantityHistory.Messages.Combination.Edit"), combinationId: combination.Id);

                return new NullJsonResult();
            }

            //prepare model
            model = await _productModelFactory.PrepareProductAttributeCombinationModelAsync(model, product, combination, true);
            model.Warnings = warnings;

            //if we got this far, something failed, redisplay form
            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> GiftProductUpdate(GiftProductModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //try to get a Gift product with the specified id
            var giftProduct = await _productService.GetGiftProductByIdAsync(model.Id)
                ?? throw new ArgumentException("No Gift product found with the specified id");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null)
            {
                var product = await _productService.GetProductByIdAsync(giftProduct.ProductId1);
                if (product != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                    return Content("This is not your product");
            }

            giftProduct.DisplayOrder = model.DisplayOrder;
            await _productService.UpdateGiftProductAsync(giftProduct);

            return new NullJsonResult();
        }

        [HttpPost]
        public virtual async Task<IActionResult> GiftProductDelete(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //try to get a related product with the specified id
            var giftProduct = await _productService.GetGiftProductByIdAsync(id)
                ?? throw new ArgumentException("No related product found with the specified id");

            var productId = giftProduct.ProductId1;

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null)
            {
                var product = await _productService.GetProductByIdAsync(productId);
                if (product != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                    return Content("This is not your product");
            }

            await _productService.DeleteGiftProductAsync(giftProduct);

            var product1 = await _productService.GetProductByIdAsync(giftProduct.ProductId1);
            var product2 = await _productService.GetProductByIdAsync(giftProduct.ProductId2);

            await _customerActivityService.InsertActivityAsync("DeleteGiftProduct",
                string.Format(await _localizationService.GetResourceAsync
                ("ActivityLog.DeleteGiftProduct"), product2.Name), product1);



            return new NullJsonResult();
        }

        [HttpPost]
        public virtual async Task<IActionResult> RelatedProductDelete(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //try to get a related product with the specified id
            var relatedProduct = await _productService.GetRelatedProductByIdAsync(id)
                ?? throw new ArgumentException("No related product found with the specified id");

            var productId = relatedProduct.ProductId1;

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null)
            {
                var product = await _productService.GetProductByIdAsync(productId);
                if (product != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                    return Content("This is not your product");
            }

            await _productService.DeleteRelatedProductAsync(relatedProduct);

            var product1 = await _productService.GetProductByIdAsync(relatedProduct.ProductId1);
            var product2 = await _productService.GetProductByIdAsync(relatedProduct.ProductId2);

            await _customerActivityService.InsertActivityAsync("DeleteRelatedProduct",
                string.Format(await _localizationService.GetResourceAsync
                ("ActivityLog.DeleteRelatedProduct"), product2.Name), product1);

            return new NullJsonResult();
        }

        public virtual async Task<IActionResult> RelatedProductAddPopup(int productId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //prepare model
            var model = await _productModelFactory.PrepareAddRelatedProductSearchModelAsync(new AddRelatedProductSearchModel());

            return View(model);
        }

        public virtual async Task<IActionResult> GiftProductAddPopup(int productId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //prepare model
            var model = await _productModelFactory.PrepareAddGiftProductSearchModelAsync(new AddGiftProductSearchModel());

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> RelatedProductAddPopupList(AddRelatedProductSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _productModelFactory.PrepareAddRelatedProductListModelAsync(searchModel);

            return Json(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> GiftProductAddPopupList(AddGiftProductSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _productModelFactory.PrepareAddGiftProductListModelAsync(searchModel);

            return Json(model);
        }

        [HttpPost]
        [FormValueRequired("save")]
        public virtual async Task<IActionResult> RelatedProductAddPopup(AddRelatedProductModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            var selectedProducts = await _productService.GetProductsByIdsAsync(model.SelectedProductIds.ToArray());
            if (selectedProducts.Any())
            {
                var existingRelatedProducts = await _productService.GetRelatedProductsByProductId1Async(model.ProductId, showHidden: true);
                foreach (var product in selectedProducts)
                {
                    //a vendor should have access only to his products
                    if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                        continue;

                    if (_productService.FindRelatedProduct(existingRelatedProducts, model.ProductId, product.Id) != null)
                        continue;

                    await _productService.InsertRelatedProductAsync(new RelatedProduct
                    {
                        ProductId1 = model.ProductId,
                        ProductId2 = product.Id,
                        DisplayOrder = 1
                    });

                    var productName1 = await _productService.GetProductByIdAsync(model.ProductId);
                    await _customerActivityService.InsertActivityAsync("AddRelatedProduct",
                        string.Format(await _localizationService.GetResourceAsync
                        ("ActivityLog.AddRelatedProduct"), product.Name), productName1);
                }
            }

            ViewBag.RefreshPage = true;

            return View(new AddRelatedProductSearchModel());
        }

        [HttpPost]
        [FormValueRequired("save")]
        public virtual async Task<IActionResult> GiftProductAddPopup(AddGiftProductModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            var selectedIds = model.SelectedProductIds?.ToArray() ?? Array.Empty<int>();
            var selectedProducts = selectedIds.Length > 0
                ? await _productService.GetProductsByIdsAsync(selectedIds)
                : new List<Product>();
            if (selectedProducts.Any())
            {
                var existingGiftProducts = await _productService.GetGiftProductsByProductId1Async(model.ProductId, showHidden: true);
                var productName1 = await _productService.GetProductByIdAsync(model.ProductId);
                var activityTemplate = await _localizationService.GetResourceAsync("ActivityLog.AddGiftToProduct");
                foreach (var product in selectedProducts)
                {
                    //a vendor should have access only to his products
                    if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                        continue;

                    if (_productService.FindGiftProduct(existingGiftProducts, model.ProductId, product.Id) != null)
                        continue;

                    await _productService.InsertGiftProductAsync(new GiftProduct
                    {
                        ProductId1 = model.ProductId,
                        ProductId2 = product.Id,
                        DisplayOrder = 1
                    });

                    var comment = !string.IsNullOrEmpty(activityTemplate) && activityTemplate.Contains("{0}")
                        ? string.Format(activityTemplate, product.Name)
                        : $"محصول هدیه '{product.Name}' اضافه شد";
                    await _customerActivityService.InsertActivityAsync("AddGiftToProduct", comment, productName1);
                }
            }

            ViewBag.RefreshPage = true;

            return View(new AddGiftProductSearchModel());
        }

        #endregion

        #region Cross-sell products

        [HttpPost]
        public virtual async Task<IActionResult> CrossSellProductList(CrossSellProductSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return await AccessDeniedDataTablesJson();

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(searchModel.ProductId)
                ?? throw new ArgumentException("No product found with the specified id");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                return Content("This is not your product");

            //prepare model
            var model = await _productModelFactory.PrepareCrossSellProductListModelAsync(searchModel, product);

            return Json(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> CrossSellProductDelete(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //try to get a cross-sell product with the specified id
            var crossSellProduct = await _productService.GetCrossSellProductByIdAsync(id)
                ?? throw new ArgumentException("No cross-sell product found with the specified id");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null)
            {
                var product = await _productService.GetProductByIdAsync(crossSellProduct.ProductId1);
                if (product != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                    return Content("This is not your product");
            }

            await _productService.DeleteCrossSellProductAsync(crossSellProduct);

            return new NullJsonResult();
        }

        public virtual async Task<IActionResult> CrossSellProductAddPopup(int productId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //prepare model
            var model = await _productModelFactory.PrepareAddCrossSellProductSearchModelAsync(new AddCrossSellProductSearchModel());

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> CrossSellProductAddPopupList(AddCrossSellProductSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _productModelFactory.PrepareAddCrossSellProductListModelAsync(searchModel);

            return Json(model);
        }

        [HttpPost]
        [FormValueRequired("save")]
        public virtual async Task<IActionResult> CrossSellProductAddPopup(AddCrossSellProductModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            var selectedProducts = await _productService.GetProductsByIdsAsync(model.SelectedProductIds.ToArray());
            if (selectedProducts.Any())
            {
                var existingCrossSellProducts = await _productService.GetCrossSellProductsByProductId1Async(model.ProductId, showHidden: true);
                foreach (var product in selectedProducts)
                {
                    //a vendor should have access only to his products
                    if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                        continue;

                    if (_productService.FindCrossSellProduct(existingCrossSellProducts, model.ProductId, product.Id) != null)
                        continue;

                    await _productService.InsertCrossSellProductAsync(new CrossSellProduct
                    {
                        ProductId1 = model.ProductId,
                        ProductId2 = product.Id
                    });
                }
            }

            ViewBag.RefreshPage = true;

            return View(new AddCrossSellProductSearchModel());
        }

        #endregion

        #region Associated products

        private async Task<List<int>> GetOrderedBundleChildIdsAsync(Product bundleProduct)
        {
            var orderedIds = new List<int>();
            if (bundleProduct == null)
                return orderedIds;

            // 1. Primary many-to-many ordered list stored on bundle.RequiredProductIds
            if (!string.IsNullOrWhiteSpace(bundleProduct.RequiredProductIds))
            {
                foreach (var part in bundleProduct.RequiredProductIds.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                {
                    if (int.TryParse(part, out var pid) && pid > 0 && pid != bundleProduct.Id && !orderedIds.Contains(pid))
                        orderedIds.Add(pid);
                }
            }

            // 2. Backwards-compatible legacy children pointing via ParentGroupedProductId
            var legacyChildren = await _productService.GetAssociatedProductsAsync(
                parentGroupedProductId: bundleProduct.Id,
                vendorId: (await _workContext.GetCurrentVendorAsync())?.Id ?? 0,
                showHidden: true);
            foreach (var child in legacyChildren)
            {
                if (child.Id != bundleProduct.Id && !orderedIds.Contains(child.Id))
                    orderedIds.Add(child.Id);
            }

            return orderedIds;
        }

        [HttpPost]
        public virtual async Task<IActionResult> AssociatedProductList(AssociatedProductSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return await AccessDeniedDataTablesJson();

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(searchModel.ProductId)
                ?? throw new ArgumentException("No product found with the specified id");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                return Content("This is not your product");

            //prepare model
            var model = await _productModelFactory.PrepareAssociatedProductListModelAsync(searchModel, product);

            return Json(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> AssociatedProductUpdate(AssociatedProductModel model, int productId = 0)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //try to get an associated product with the specified id
            var associatedProduct = await _productService.GetProductByIdAsync(model.Id)
                ?? throw new ArgumentException("No associated product found with the specified id");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && associatedProduct.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                return Content("This is not your product");

            if (productId > 0)
            {
                var bundle = await _productService.GetProductByIdAsync(productId);
                if (bundle != null && !bundle.Deleted)
                {
                    if (await _workContext.GetCurrentVendorAsync() != null && bundle.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                        return Content("This is not your product");

                    var orderedIds = await GetOrderedBundleChildIdsAsync(bundle);
                    orderedIds.Remove(model.Id);
                    var targetIdx = Math.Clamp(model.DisplayOrder - 1, 0, orderedIds.Count);
                    orderedIds.Insert(targetIdx, model.Id);

                    bundle.RequiredProductIds = string.Join(",", orderedIds);
                    bundle.RequireOtherProducts = false;
                    bundle.UpdatedOnUtc = DateTime.UtcNow;
                    await _productService.UpdateProductAsync(bundle);

                    // Clear legacy ParentGroupedProductId so standalone child product is never locked to a single bundle
                    if (associatedProduct.ParentGroupedProductId == productId)
                    {
                        associatedProduct.ParentGroupedProductId = 0;
                        await _productService.UpdateProductAsync(associatedProduct);
                    }

                    return new NullJsonResult();
                }
            }

            associatedProduct.DisplayOrder = model.DisplayOrder;
            await _productService.UpdateProductAsync(associatedProduct);

            return new NullJsonResult();
        }

        [HttpPost]
        public virtual async Task<IActionResult> AssociatedProductDelete(int id, int productId = 0)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //try to get an associated product with the specified id
            var product = await _productService.GetProductByIdAsync(id)
                ?? throw new ArgumentException("No associated product found with the specified id");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                return Content("This is not your product");

            if (productId > 0)
            {
                var bundle = await _productService.GetProductByIdAsync(productId);
                if (bundle != null && !bundle.Deleted)
                {
                    var orderedIds = await GetOrderedBundleChildIdsAsync(bundle);
                    orderedIds.Remove(id);
                    bundle.RequiredProductIds = string.Join(",", orderedIds);
                    bundle.RequireOtherProducts = false;
                    bundle.UpdatedOnUtc = DateTime.UtcNow;
                    await _productService.UpdateProductAsync(bundle);
                }
            }

            if (product.ParentGroupedProductId > 0 && (productId == 0 || product.ParentGroupedProductId == productId))
            {
                product.ParentGroupedProductId = 0;
                await _productService.UpdateProductAsync(product);
            }

            return new NullJsonResult();
        }

        public virtual async Task<IActionResult> AssociatedProductAddPopup(int productId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //prepare model
            var searchModel = new AddAssociatedProductSearchModel { ProductId = productId };
            var model = await _productModelFactory.PrepareAddAssociatedProductSearchModelAsync(searchModel);

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> AssociatedProductAddPopupList(AddAssociatedProductSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _productModelFactory.PrepareAddAssociatedProductListModelAsync(searchModel);

            return Json(model);
        }

        [HttpPost]
        [FormValueRequired("save")]
        public virtual async Task<IActionResult> AssociatedProductAddPopup(AddAssociatedProductModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            var bundle = await _productService.GetProductByIdAsync(model.ProductId);
            if (bundle == null || bundle.Deleted)
                return RedirectToAction("List");

            var currentVendor = await _workContext.GetCurrentVendorAsync();
            if (currentVendor != null && bundle.VendorId != currentVendor.Id)
                return Content("This is not your product");

            var selectedIds = model.SelectedProductIds ?? new List<int>();
            var selectedProducts = selectedIds.Any()
                ? await _productService.GetProductsByIdsAsync(selectedIds.Distinct().ToArray())
                : new List<Product>();

            var tryToAddSelfGroupedProduct = selectedProducts.Any(p => p.Id == model.ProductId);
            var tryToAddNestedBundle = selectedProducts.Any(p => p.Id != model.ProductId && p.ProductType == ProductType.GroupedProduct);

            var orderedIds = await GetOrderedBundleChildIdsAsync(bundle);
            var modified = false;

            foreach (var product in selectedProducts)
            {
                if (product.Id == model.ProductId)
                    continue;

                // Never allow nesting a bundle inside another bundle
                if (product.ProductType == ProductType.GroupedProduct)
                    continue;

                // a vendor should have access only to his products
                if (currentVendor != null && product.VendorId != currentVendor.Id)
                    continue;

                if (!orderedIds.Contains(product.Id))
                {
                    orderedIds.Add(product.Id);
                    modified = true;
                }
            }

            if (modified || !string.Equals(bundle.RequiredProductIds ?? string.Empty, string.Join(",", orderedIds), StringComparison.Ordinal))
            {
                bundle.RequiredProductIds = string.Join(",", orderedIds);
                bundle.RequireOtherProducts = false;
                bundle.UpdatedOnUtc = DateTime.UtcNow;
                await _productService.UpdateProductAsync(bundle);
            }

            if (tryToAddSelfGroupedProduct || tryToAddNestedBundle)
            {
                if (tryToAddSelfGroupedProduct)
                    _notificationService.WarningNotification(await _localizationService.GetResourceAsync("Admin.Catalog.Products.AssociatedProducts.TryToAddSelfGroupedProduct"));
                if (tryToAddNestedBundle)
                    _notificationService.WarningNotification("نمی‌توانید یک محصول باندل دیگر را داخل باندل اضافه کنید؛ فقط محصولات ساده مجاز هستند.");

                var addAssociatedProductSearchModel = await _productModelFactory.PrepareAddAssociatedProductSearchModelAsync(new AddAssociatedProductSearchModel { ProductId = model.ProductId });

                ViewBag.RefreshPage = true;
                ViewBag.ClosePage = false;

                return View(addAssociatedProductSearchModel);
            }

            ViewBag.RefreshPage = true;
            ViewBag.ClosePage = true;

            return View(new AddAssociatedProductSearchModel { ProductId = model.ProductId });
        }

        [HttpPost]
        public virtual async Task<IActionResult> AssociatedProductAddAjax(int productId, int[] selectedProductIds)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return Json(new { success = false, message = "شما مجوز لازم برای ویرایش محصولات را ندارید." });

            var bundle = await _productService.GetProductByIdAsync(productId);
            if (bundle == null || bundle.Deleted)
                return Json(new { success = false, message = "محصول باندل مورد نظر یافت نشد." });

            var currentVendor = await _workContext.GetCurrentVendorAsync();
            if (currentVendor != null && bundle.VendorId != currentVendor.Id)
                return Json(new { success = false, message = "این محصول متعلق به شما نیست." });

            var ids = (selectedProductIds ?? Array.Empty<int>()).Where(id => id > 0).Distinct().ToArray();
            if (ids.Length == 0)
                return Json(new { success = false, message = "لطفاً حداقل یک محصول انتخاب کنید." });

            var selectedProducts = await _productService.GetProductsByIdsAsync(ids);
            var orderedIds = await GetOrderedBundleChildIdsAsync(bundle);
            var addedCount = 0;
            var skippedNested = false;

            foreach (var product in selectedProducts)
            {
                if (product == null || product.Deleted || product.Id == productId)
                    continue;

                if (product.ProductType == ProductType.GroupedProduct)
                {
                    skippedNested = true;
                    continue;
                }

                if (currentVendor != null && product.VendorId != currentVendor.Id)
                    continue;

                if (!orderedIds.Contains(product.Id))
                {
                    orderedIds.Add(product.Id);
                    addedCount++;
                }
            }

            bundle.RequiredProductIds = string.Join(",", orderedIds);
            bundle.RequireOtherProducts = false;
            bundle.UpdatedOnUtc = DateTime.UtcNow;
            await _productService.UpdateProductAsync(bundle);

            var warning = skippedNested
                ? "محصولات باندل دیگر نادیده گرفته شدند؛ فقط محصولات ساده می‌توانند عضو باندل شوند."
                : null;

            return Json(new { success = true, addedCount, totalCount = orderedIds.Count, warning });
        }

        #endregion

        #region Product pictures

        [HttpPost]
        [IgnoreAntiforgeryToken]
        //[CheckPermission(SharedKernel.Security.StandardPermission.Catalog.PRODUCTS_CREATE_EDIT_DELETE)]
        public virtual async Task<IActionResult> ProductPictureAdd(int productId, IFormCollection form)
        {
            if (productId == 0)
                throw new ArgumentException();

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(productId)
                ?? throw new ArgumentException("No product found with the specified id");

            var files = form.Files.ToList();
            if (!files.Any())
                return Json(new { success = false });

            //a vendor should have access only to his products
            var currentVendor = await _workContext.GetCurrentVendorAsync();
            if (currentVendor != null && product.VendorId != currentVendor.Id)
                return RedirectToAction("List");
            try
            {
                foreach (var file in files)
                {
                    //insert picture
                    var picture = await _pictureService.InsertPictureAsync(file);

                    await _pictureService.SetSeoFilenameAsync(picture.Id, await _pictureService.GetPictureSeNameAsync(product.Name));

                    await _productService.InsertProductPictureAsync(new ProductPicture
                    {
                        PictureId = picture.Id,
                        ProductId = product.Id,
                        DisplayOrder = 0
                    });
                }
            }
            catch (Exception exc)
            {
                return Json(new
                {
                    success = false,
                    message = $"{await _localizationService.GetResourceAsync("Admin.Catalog.Products.Multimedia.Pictures.Alert.PictureAdd")} {exc.Message}",
                });
            }

            return Json(new { success = true });
        }

        [HttpPost]
        public virtual async Task<IActionResult> ProductPictureList(ProductPictureSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return await AccessDeniedDataTablesJson();

            // Handle new product scenario (ProductId = 0)
            if (searchModel.ProductId == 0)
            {
                var emptyPictures = new PagedList<ProductPicture>(new List<ProductPicture>(), searchModel.Page - 1, searchModel.PageSize);
                var emptyList = new List<ProductPictureModel>();
                var emptyModel = await new ProductPictureListModel().PrepareToGridAsync(searchModel, emptyPictures, () =>
                    emptyList.SelectAwait(async item => await Task.FromResult(item)));
                return Json(emptyModel);
            }

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(searchModel.ProductId)
                ?? throw new ArgumentException("No product found with the specified id");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                return Content("This is not your product");

            //prepare model
            var model = await _productModelFactory.PrepareProductPictureListModelAsync(searchModel, product);

            return Json(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> ProductPictureUpdate(ProductPictureModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //try to get a product picture with the specified id
            var productPicture = await _productService.GetProductPictureByIdAsync(model.Id)
                ?? throw new ArgumentException("No product picture found with the specified id");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null)
            {
                var product = await _productService.GetProductByIdAsync(productPicture.ProductId);
                if (product != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                    return Content("This is not your product");
            }

            //try to get a picture with the specified id
            var picture = await _pictureService.GetPictureByIdAsync(productPicture.PictureId)
                ?? throw new ArgumentException("No picture found with the specified id");

            await _pictureService.UpdatePictureAsync(picture.Id,
                await _pictureService.LoadPictureBinaryAsync(picture),
                picture.MimeType,
                picture.SeoFilename,
                model.OverrideAltAttribute,
                model.OverrideTitleAttribute);

            productPicture.DisplayOrder = model.DisplayOrder;
            await _productService.UpdateProductPictureAsync(productPicture);

            return new NullJsonResult();
        }

        [HttpPost]
        public virtual async Task<IActionResult> ProductPictureDelete(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //try to get a product picture with the specified id
            var productPicture = await _productService.GetProductPictureByIdAsync(id)
                ?? throw new ArgumentException("No product picture found with the specified id");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null)
            {
                var product = await _productService.GetProductByIdAsync(productPicture.ProductId);
                if (product != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                    return Content("This is not your product");
            }

            var pictureId = productPicture.PictureId;
            await _productService.DeleteProductPictureAsync(productPicture);

            //try to get a picture with the specified id
            var picture = await _pictureService.GetPictureByIdAsync(pictureId)
                ?? throw new ArgumentException("No picture found with the specified id");

            await _pictureService.DeletePictureAsync(picture);

            return new NullJsonResult();
        }

        #endregion

        #region Product specification attributes

        [HttpPost]
        public virtual async Task<IActionResult> ProductSpecAttributeColorAdd(int productId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            var product = await _productService.GetProductByIdAsync(productId);
            if (product == null)
            {
                _notificationService.ErrorNotification("No product found with the specified id");
                return RedirectToAction("List");
            }

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
            {
                return RedirectToAction("List");
            }

            //insert color spec
            await _productAttributeService.InsertProductAttributeMappingAsync(new ProductAttributeMapping()
            {
                AttributeControlType = AttributeControlType.ColorSquares,
                DisplayOrder = 1,
                IsRequired = false,
                ProductAttributeId = 1,
                ProductId = productId
            });

            //select an appropriate card
            SaveSelectedCardName("product-specification-attributes");
            return RedirectToAction("Edit", new { id = productId });
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        public virtual async Task<IActionResult> ProductSpecificationAttributeAdd(AddSpecificationAttributeModel model, bool continueEditing)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            var product = await _productService.GetProductByIdAsync(model.ProductId);
            if (product == null)
            {
                _notificationService.ErrorNotification("No product found with the specified id");
                return RedirectToAction("List");
            }

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
            {
                return RedirectToAction("List");
            }

            //we allow filtering only for "Option" attribute type
            if (model.AttributeTypeId != (int)SpecificationAttributeType.Option)
                model.AllowFiltering = false;

            //we don't allow CustomValue for "Option" attribute type
            if (model.AttributeTypeId == (int)SpecificationAttributeType.Option)
                model.ValueRaw = null;

            //store raw html if field allow this
            if (model.AttributeTypeId == (int)SpecificationAttributeType.CustomText
                || model.AttributeTypeId == (int)SpecificationAttributeType.Hyperlink)
                model.ValueRaw = model.Value;

            var psa = model.ToEntity<ProductSpecificationAttribute>();
            psa.CustomValue = model.ValueRaw;
            psa.Highlight = model.Highlight;
            await _specificationAttributeService.InsertProductSpecificationAttributeAsync(psa);

            switch (psa.AttributeType)
            {
                case SpecificationAttributeType.CustomText:
                    foreach (var localized in model.Locales)
                    {
                        await _localizedEntityService.SaveLocalizedValueAsync(psa,
                            x => x.CustomValue,
                            localized.Value,
                            localized.LanguageId);
                    }

                    break;
                case SpecificationAttributeType.CustomHtmlText:
                    foreach (var localized in model.Locales)
                    {
                        await _localizedEntityService.SaveLocalizedValueAsync(psa,
                            x => x.CustomValue,
                            localized.ValueRaw,
                            localized.LanguageId);
                    }

                    break;
                case SpecificationAttributeType.Option:
                    break;
                case SpecificationAttributeType.Hyperlink:
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            if (continueEditing)
                return RedirectToAction("ProductSpecAttributeAddOrEdit",
                    new { productId = psa.ProductId, specificationId = psa.Id });

            //select an appropriate card
            SaveSelectedCardName("product-specification-attributes");
            return RedirectToAction("Edit", new { id = model.ProductId });
        }

        [HttpPost]
        public virtual async Task<IActionResult> ProductSpecAttrList(ProductSpecificationAttributeSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return await AccessDeniedDataTablesJson();

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(searchModel.ProductId)
                ?? throw new ArgumentException("No product found with the specified id");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                return Content("This is not your product");

            //prepare model
            var model = await _productModelFactory.PrepareProductSpecificationAttributeListModelAsync(searchModel, product);

            return Json(model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        public virtual async Task<IActionResult> ProductSpecAttrUpdate(AddSpecificationAttributeModel model, bool continueEditing)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //try to get a product specification attribute with the specified id
            var psa = await _specificationAttributeService.GetProductSpecificationAttributeByIdAsync(model.SpecificationId);
            if (psa == null)
            {
                //select an appropriate card
                SaveSelectedCardName("product-specification-attributes");
                _notificationService.ErrorNotification("No product specification attribute found with the specified id");

                return RedirectToAction("Edit", new { id = model.ProductId });
            }

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null
                && (await _productService.GetProductByIdAsync(psa.ProductId)).VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
            {
                _notificationService.ErrorNotification("This is not your product");

                return RedirectToAction("List");
            }

            //we allow filtering and change option only for "Option" attribute type
            //save localized values for CustomHtmlText and CustomText
            switch (model.AttributeTypeId)
            {
                case (int)SpecificationAttributeType.Option:
                    psa.AllowFiltering = model.AllowFiltering;
                    psa.SpecificationAttributeOptionId = model.SpecificationAttributeOptionId;

                    break;
                case (int)SpecificationAttributeType.CustomHtmlText:
                    psa.CustomValue = model.ValueRaw;
                    foreach (var localized in model.Locales)
                    {
                        await _localizedEntityService.SaveLocalizedValueAsync(psa,
                            x => x.CustomValue,
                            localized.ValueRaw,
                            localized.LanguageId);
                    }

                    break;
                case (int)SpecificationAttributeType.CustomText:
                    psa.CustomValue = model.Value;
                    foreach (var localized in model.Locales)
                    {
                        await _localizedEntityService.SaveLocalizedValueAsync(psa,
                            x => x.CustomValue,
                            localized.Value,
                            localized.LanguageId);
                    }

                    break;
                default:
                    psa.CustomValue = model.Value;

                    break;
            }

            psa.ShowOnProductPage = model.ShowOnProductPage;
            psa.DisplayOrder = model.DisplayOrder;
            psa.Highlight = model.Highlight;
            await _specificationAttributeService.UpdateProductSpecificationAttributeAsync(psa);

            if (continueEditing)
            {
                return RedirectToAction("ProductSpecAttributeAddOrEdit",
                    new { productId = psa.ProductId, specificationId = model.SpecificationId });
            }

            //select an appropriate card
            SaveSelectedCardName("product-specification-attributes");

            return RedirectToAction("Edit", new { id = psa.ProductId });
        }

        public virtual async Task<IActionResult> ProductSpecAttributeAddOrEdit(int productId, int? specificationId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            if (await _productService.GetProductByIdAsync(productId) == null)
            {
                _notificationService.ErrorNotification("No product found with the specified id");
                return RedirectToAction("List");
            }

            //try to get a product specification attribute with the specified id
            try
            {
                var model = await _productModelFactory.PrepareAddSpecificationAttributeModelAsync(productId, specificationId);
                return View(model);
            }
            catch (Exception ex)
            {
                await _notificationService.ErrorNotificationAsync(ex);

                //select an appropriate card
                SaveSelectedCardName("product-specification-attributes");
                return RedirectToAction("Edit", new { id = productId });
            }
        }

        public virtual async Task<bool> ProductSpecAttributeLoadDefaults(int productId)
        {
            try
            {
                var specificationAttributes = await _attributeCategoryService.GetSpecificationAttributeCategoryByPrductId(productId);
                if (specificationAttributes.Any())
                {
                    var productSpecefications = await _specificationAttributeService.GetProductSpecificationAttributesAsync(productId);
                    foreach (var productSpecefication in productSpecefications)
                    {
                        await _specificationAttributeService.DeleteProductSpecificationAttributeAsync(productSpecefication);
                    }
                }
                foreach (var attribute in specificationAttributes)
                {
                    await CheckSpecificationOptionsByProduct(attribute, productId);
                }
                return true;
            }
            catch (Exception ex)
            {
                await _notificationService.ErrorNotificationAsync(ex);

                //select an appropriate card
                SaveSelectedCardName("product-specification-attributes");
                return false;
            }
        }
        private async Task CheckSpecificationOptionsByProduct(SpecificationAttribute attribute, int productId)
        {
            var option = await _specificationAttributeService.GetSpecificationAttributeOptionsBySpecificationAttributeAsync(attribute.Id);
            if (option.Count == 0)
            {
                SpecificationAttributeOption newOptionProp = new SpecificationAttributeOption()
                {
                    Name = "مقدار",
                    ColorSquaresRgb = "",
                    SpecificationAttributeId = attribute.Id
                };
                await _specificationAttributeService.InsertSpecificationAttributeOptionAsync(newOptionProp);
                await CheckSpecificationOptionsByProduct(attribute, productId);
            }
            else
            {
                await _specificationAttributeService.InsertProductSpecificationAttributeAsync(new ProductSpecificationAttribute()
                {
                    AllowFiltering = (option.Count >= 2 ? true : false),
                    AttributeType = (option.Count >= 2 ? SpecificationAttributeType.Option : SpecificationAttributeType.CustomText),
                    CustomValue = (option.Count >= 2 ? " " : null),
                    DisplayOrder = 0,
                    ShowOnProductPage = true,
                    SpecificationAttributeOptionId = option.FirstOrDefault().Id,
                    ProductId = productId
                });
            }
        }

        [HttpPost]
        public virtual async Task<IActionResult> ProductSpecAttrDelete(AddSpecificationAttributeModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //try to get a product specification attribute with the specified id
            var psa = await _specificationAttributeService.GetProductSpecificationAttributeByIdAsync(model.SpecificationId);
            if (psa == null)
            {
                //select an appropriate card
                SaveSelectedCardName("product-specification-attributes");
                _notificationService.ErrorNotification("No product specification attribute found with the specified id");
                return RedirectToAction("Edit", new { id = model.ProductId });
            }

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && (await _productService.GetProductByIdAsync(psa.ProductId)).VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
            {
                _notificationService.ErrorNotification("This is not your product");
                return RedirectToAction("List", new { id = model.ProductId });
            }

            await _specificationAttributeService.DeleteProductSpecificationAttributeAsync(psa);

            //select an appropriate card
            SaveSelectedCardName("product-specification-attributes");

            return RedirectToAction("Edit", new { id = psa.ProductId });
        }

        #endregion

        #region Product tags

        public virtual async Task<IActionResult> ProductTags()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProductTags))
                return AccessDeniedView();

            //prepare model
            var model = await _productModelFactory.PrepareProductTagSearchModelAsync(new ProductTagSearchModel());

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> ProductTags(ProductTagSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProductTags))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _productModelFactory.PrepareProductTagListModelAsync(searchModel);

            return Json(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> ProductTagDelete(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProductTags))
                return AccessDeniedView();

            //try to get a product tag with the specified id
            var tag = await _productTagService.GetProductTagByIdAsync(id)
                ?? throw new ArgumentException("No product tag found with the specified id");

            await _productTagService.DeleteProductTagAsync(tag);

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Catalog.ProductTags.Deleted"));

            return RedirectToAction("ProductTags");
        }

        [HttpPost]
        public virtual async Task<IActionResult> ProductTagsDelete(ICollection<int> selectedIds)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProductTags))
                return AccessDeniedView();

            if (selectedIds != null)
            {
                var tags = await _productTagService.GetProductTagsByIdsAsync(selectedIds.ToArray());
                await _productTagService.DeleteProductTagsAsync(tags);
            }

            return Json(new { Result = true });
        }

        public virtual async Task<IActionResult> EditProductTag(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProductTags))
                return AccessDeniedView();

            //try to get a product tag with the specified id
            var productTag = await _productTagService.GetProductTagByIdAsync(id);
            if (productTag == null)
                return RedirectToAction("List");

            //prepare tag model
            var model = await _productModelFactory.PrepareProductTagModelAsync(null, productTag);

            return View(model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        public virtual async Task<IActionResult> EditProductTag(ProductTagModel model, bool continueEditing)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProductTags))
                return AccessDeniedView();

            //try to get a product tag with the specified id
            var productTag = await _productTagService.GetProductTagByIdAsync(model.Id);
            if (productTag == null)
                return RedirectToAction("List");

            if (ModelState.IsValid)
            {
                productTag.Name = model.Name;
                await _productTagService.UpdateProductTagAsync(productTag);

                //locales
                await UpdateLocalesAsync(productTag, model);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Catalog.ProductTags.Updated"));

                return continueEditing ? RedirectToAction("EditProductTag", new { id = productTag.Id }) : RedirectToAction("ProductTags");
            }

            //prepare model
            model = await _productModelFactory.PrepareProductTagModelAsync(model, productTag, true);

            //if we got this far, something failed, redisplay form
            return View(model);
        }

        #endregion

        #region Purchased with order

        [HttpPost]
        public virtual async Task<IActionResult> PurchasedWithOrders(ProductOrderSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return await AccessDeniedDataTablesJson();

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(searchModel.ProductId)
                ?? throw new ArgumentException("No product found with the specified id");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                return Content("This is not your product");

            //prepare model
            var model = await _productModelFactory.PrepareProductOrderListModelAsync(searchModel, product);

            return Json(model);
        }

        #endregion

        #region Export / Import

        [HttpPost, ActionName("DownloadCatalogPDF")]
        [FormValueRequired("download-catalog-pdf")]
        public virtual async Task<IActionResult> DownloadCatalogAsPdf(ProductSearchModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null)
            {
                model.SearchVendorId = (await _workContext.GetCurrentVendorAsync()).Id;
            }

            var categoryIds = new List<int> { model.SearchCategoryId };
            //include subcategories
            if (model.SearchIncludeSubCategories && model.SearchCategoryId > 0)
                categoryIds.AddRange(await _categoryService.GetChildCategoryIdsAsync(parentCategoryId: model.SearchCategoryId, showHidden: true));

            //0 - all (according to "ShowHidden" parameter)
            //1 - published only
            //2 - unpublished only
            bool? overridePublished = null;
            if (model.SearchPublishedId == 1)
                overridePublished = true;
            else if (model.SearchPublishedId == 2)
                overridePublished = false;

            var products = await _productService.SearchProductsAsync(0,
                categoryIds: categoryIds,
                manufacturerIds: new List<int> { model.SearchManufacturerId },
                storeId: model.SearchStoreId,
                vendorId: model.SearchVendorId,
                warehouseId: model.SearchWarehouseId,
                productType: model.SearchProductTypeId > 0 ? (ProductType?)model.SearchProductTypeId : null,
                keywords: model.SearchProductName,
                showHidden: true,
                overridePublished: overridePublished);

            try
            {
                byte[] bytes;
                await using (var stream = new MemoryStream())
                {
                    await _pdfService.PrintProductsToPdfAsync(stream, products);
                    bytes = stream.ToArray();
                }

                return File(bytes, MimeTypes.ApplicationPdf, "pdfcatalog.pdf");
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);
                return RedirectToAction("List");
            }
        }

        [HttpPost, ActionName("ExportToXml")]
        [FormValueRequired("exportxml-all")]
        public virtual async Task<IActionResult> ExportXmlAll(ProductSearchModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null)
            {
                model.SearchVendorId = (await _workContext.GetCurrentVendorAsync()).Id;
            }

            var categoryIds = new List<int> { model.SearchCategoryId };
            //include subcategories
            if (model.SearchIncludeSubCategories && model.SearchCategoryId > 0)
                categoryIds.AddRange(await _categoryService.GetChildCategoryIdsAsync(parentCategoryId: model.SearchCategoryId, showHidden: true));

            //0 - all (according to "ShowHidden" parameter)
            //1 - published only
            //2 - unpublished only
            bool? overridePublished = null;
            if (model.SearchPublishedId == 1)
                overridePublished = true;
            else if (model.SearchPublishedId == 2)
                overridePublished = false;

            var products = await _productService.SearchProductsAsync(0,
                categoryIds: categoryIds,
                manufacturerIds: new List<int> { model.SearchManufacturerId },
                storeId: model.SearchStoreId,
                vendorId: model.SearchVendorId,
                warehouseId: model.SearchWarehouseId,
                productType: model.SearchProductTypeId > 0 ? (ProductType?)model.SearchProductTypeId : null,
                keywords: model.SearchProductName,
                showHidden: true,
                overridePublished: overridePublished);

            try
            {
                var xml = await _exportManager.ExportProductsToXmlAsync(products);

                return File(Encoding.UTF8.GetBytes(xml), MimeTypes.ApplicationXml, "products.xml");
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);
                return RedirectToAction("List");
            }
        }

        [HttpPost]
        public virtual async Task<IActionResult> ExportXmlSelected(string selectedIds)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            var products = new List<Product>();
            if (selectedIds != null)
            {
                var ids = selectedIds
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => Convert.ToInt32(x))
                    .ToArray();
                products.AddRange(await _productService.GetProductsByIdsAsync(ids));
            }
            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null)
            {
                products = await products.WhereAwait(async p => p.VendorId == (await _workContext.GetCurrentVendorAsync()).Id).ToListAsync();
            }

            try
            {
                var xml = await _exportManager.ExportProductsToXmlAsync(products);
                return File(Encoding.UTF8.GetBytes(xml), MimeTypes.ApplicationXml, "products.xml");
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);
                return RedirectToAction("List");
            }
        }

        [HttpPost, ActionName("ExportToExcel")]
        [FormValueRequired("exportexcel-all")]
        public virtual async Task<IActionResult> ExportExcelAll(ProductSearchModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null)
            {
                model.SearchVendorId = (await _workContext.GetCurrentVendorAsync()).Id;
            }

            var categoryIds = new List<int> { model.SearchCategoryId };
            //include subcategories
            if (model.SearchIncludeSubCategories && model.SearchCategoryId > 0)
                categoryIds.AddRange(await _categoryService.GetChildCategoryIdsAsync(parentCategoryId: model.SearchCategoryId, showHidden: true));

            //0 - all (according to "ShowHidden" parameter)
            //1 - published only
            //2 - unpublished only
            bool? overridePublished = null;
            if (model.SearchPublishedId == 1)
                overridePublished = true;
            else if (model.SearchPublishedId == 2)
                overridePublished = false;

            var products = await _productService.SearchProductsAsync(0,
                categoryIds: categoryIds,
                manufacturerIds: new List<int> { model.SearchManufacturerId },
                storeId: model.SearchStoreId,
                vendorId: model.SearchVendorId,
                warehouseId: model.SearchWarehouseId,
                productType: model.SearchProductTypeId > 0 ? (ProductType?)model.SearchProductTypeId : null,
                keywords: model.SearchProductName,
                showHidden: true,
                overridePublished: overridePublished);

            try
            {
                var universalExcel = HttpContext.RequestServices.GetRequiredService<IAdminUniversalExcelService>();
                var bytes = await universalExcel.ExportProductsFullAsync(products);

                return File(bytes, MimeTypes.TextXlsx, "products.xlsx");
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);

                return RedirectToAction("List");
            }
        }

        [HttpPost]
        public virtual async Task<IActionResult> ExportExcelSelected(string selectedIds)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            var products = new List<Product>();
            if (selectedIds != null)
            {
                var ids = selectedIds
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => Convert.ToInt32(x))
                    .ToArray();
                products.AddRange(await _productService.GetProductsByIdsAsync(ids));
            }
            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null)
            {
                products = await products.WhereAwait(async p => p.VendorId == (await _workContext.GetCurrentVendorAsync()).Id).ToListAsync();
            }

            try
            {
                var universalExcel = HttpContext.RequestServices.GetRequiredService<IAdminUniversalExcelService>();
                var bytes = await universalExcel.ExportProductsFullAsync(products);

                return File(bytes, MimeTypes.TextXlsx, "products.xlsx");
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);
                return RedirectToAction("List");
            }
        }

        [HttpPost]
        [RequestSizeLimit(52_428_800)]
        [RequestFormLimits(MultipartBodyLengthLimit = 52_428_800)]
        public virtual async Task<IActionResult> ImportExcel(IFormFile importexcelfile)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            if (await _workContext.GetCurrentVendorAsync() != null && !_vendorSettings.AllowVendorsToImportProducts)
                //a vendor can not import products
                return AccessDeniedView();

            var isAjax = string.Equals(Request.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.OrdinalIgnoreCase);

            try
            {
                var (excelStream, prepError) = await AdminExcelController.PrepareUploadedExcelStreamAsync(importexcelfile);
                if (excelStream == null)
                {
                    var msg = prepError ?? await _localizationService.GetResourceAsync("Admin.Common.UploadFile");
                    if (isAjax)
                        return Json(new ExcelImportReport { EntityKey = "product", EntityTitle = "محصولات", Success = false, Message = msg });

                    _notificationService.ErrorNotification(msg);
                    return RedirectToAction("List");
                }

                await using (excelStream)
                {
                    var universalExcel = HttpContext.RequestServices.GetRequiredService<IAdminUniversalExcelService>();
                    var report = await universalExcel.ImportProductsFullAsync(excelStream);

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
            }
            catch (Exception exc)
            {
                if (isAjax)
                    return Json(new ExcelImportReport { EntityKey = "product", EntityTitle = "محصولات", Success = false, Message = exc.Message });

                await _notificationService.ErrorNotificationAsync(exc);
                return RedirectToAction("List");
            }
        }

        #region Import excel price file
        [HttpPost]
        [RequestSizeLimit(52_428_800)]
        [RequestFormLimits(MultipartBodyLengthLimit = 52_428_800)]
        public virtual async Task<IActionResult> UpdatetExcelPrice(IFormFile importpriceexcelfile)
        {
            var errorMessage = new List<string>();
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            if (await _workContext.GetCurrentVendorAsync() != null && !_vendorSettings.AllowVendorsToImportProducts)
                //a vendor can not import products
                return AccessDeniedView();

            try
            {
                var (excelStream, prepError) = await AdminExcelController.PrepareUploadedExcelStreamAsync(importpriceexcelfile);
                if (excelStream == null)
                {
                    _notificationService.ErrorNotification(prepError ?? await _localizationService.GetResourceAsync("Admin.Common.UploadFile"));
                    return RedirectToAction("List");
                }

                await using (excelStream)
                {
                    // Check whether the file matches the legacy fixed 10-column price template or a universal/flexible Excel file
                    var useLegacy10Col = false;
                    try
                    {
                        using var probePkg = new OfficeOpenXml.ExcelPackage(excelStream);
                        var probeWs = probePkg.Workbook.Worksheets.FirstOrDefault();
                        if (probeWs?.Dimension != null && probeWs.Dimension.Columns == 10)
                        {
                            var h1 = Convert.ToString(probeWs.Cells[1, 1].Value)?.Trim() ?? string.Empty;
                            if (h1.Equals("ProductId", StringComparison.OrdinalIgnoreCase))
                                useLegacy10Col = true;
                        }
                    }
                    catch
                    {
                        useLegacy10Col = false;
                    }

                    excelStream.Position = 0;

                    if (useLegacy10Col)
                    {
                        var result = await _importManager.UpdateProductsPriceFromXlsxAsync(excelStream);
                        foreach (var item in result)
                            errorMessage.Add(item.Trim());

                        _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Catalog.Products.Price.Updated"));
                        if (errorMessage.Count > 0)
                        {
                            string errorString = string.Join(",", errorMessage);
                            _notificationService.ErrorNotification(
                                $"{await _localizationService.GetResourceAsync("Admin.Products.Excel.Price.ProductExceptions")} : {errorString}");
                        }
                        return RedirectToAction("List");
                    }

                    // Flexible / Universal Excel (e.g. exported products.xlsx or any subset of columns like SKU + Price)
                    var universalExcel = HttpContext.RequestServices.GetRequiredService<IAdminUniversalExcelService>();
                    var report = await universalExcel.ImportProductsFullAsync(excelStream);
                    TempData["DaitechExcelImportReport"] = JsonConvert.SerializeObject(report);

                    if (report.ErrorCount == 0 && report.SuccessCount > 0)
                        _notificationService.SuccessNotification(report.Message);
                    else if (report.SuccessCount > 0)
                        _notificationService.WarningNotification(report.Message);
                    else
                        _notificationService.ErrorNotification(report.Message);

                    return RedirectToAction("List");
                }
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);

                return RedirectToAction("List");
            }
        }

        [HttpPost, ActionName("ExportPriceToExcel")]
        [FormValueRequired("exportpriceexcel-all")]
        public virtual async Task<IActionResult> ExportPriceExcelAll(ProductSearchModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null)
            {
                model.SearchVendorId = (await _workContext.GetCurrentVendorAsync()).Id;
            }

            var categoryIds = new List<int> { model.SearchCategoryId };
            //include subcategories
            if (model.SearchIncludeSubCategories && model.SearchCategoryId > 0)
                categoryIds.AddRange(await _categoryService.GetChildCategoryIdsAsync(parentCategoryId: model.SearchCategoryId, showHidden: true));

            var products = await _productService.SearchProductsAsync(0,
                categoryIds: categoryIds,
                manufacturerIds: new List<int> { model.SearchManufacturerId },
                storeId: model.SearchStoreId,
                vendorId: model.SearchVendorId,
                warehouseId: model.SearchWarehouseId,
                productType: model.SearchProductTypeId > 0 ? (ProductType?)model.SearchProductTypeId : null,
                keywords: model.SearchProductName,
                showHidden: false,
                overridePublished: null,
                hasparent: true);

            var ids = products.Select(x => x.Id).ToList();

            foreach (var id in ids)
            {
                var productAttributeCombinations = (await _productAttributeService
                    .GetAllProductAttributeCombinationsAsync(id));

                if (productAttributeCombinations.Any())
                {
                    products.Remove(products.FirstOrDefault(x => x.Id == id));

                    foreach (var productAttributeCombination in productAttributeCombinations)
                    {
                        var xmlAttributes = await ProductAttributeParserExtensions.ParseProductAttributeValuesAsync(productAttributeCombination.AttributesXml);
                        var combinationSkuProduct = await _productService.GetProductByIdAsync(productAttributeCombination.ProductId);
                        string productName = combinationSkuProduct.Name;

                        foreach (var xmlAttribute in xmlAttributes)
                        {
                            productName = productName + " -- " + xmlAttribute.Name;
                        }

                        products.Add(new Product
                        {
                            Gtin = !string.IsNullOrEmpty(productAttributeCombination.Gtin) ? productAttributeCombination.Gtin : string.Empty,
                            StockQuantity = productAttributeCombination.StockQuantity,
                            Sku = !string.IsNullOrEmpty(productAttributeCombination.Sku) ? productAttributeCombination.Sku : string.Empty,
                            ManufacturerPartNumber = !string.IsNullOrEmpty(productAttributeCombination.ManufacturerPartNumber) ? productAttributeCombination.ManufacturerPartNumber : string.Empty,
                            Price = productAttributeCombination.OverriddenPrice ?? 0,
                            OldPrice = productAttributeCombination.OldPrice ?? 0,
                            DisplayOrder = productAttributeCombination.Id,
                            Name = productName
                        });
                    }
                }
            }

            try
            {
                var bytes = await _exportManager.ExportProductsPriceToXlsxAsync(products);

                return File(bytes, MimeTypes.TextXlsx, "products.xlsx");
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
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            var products = new List<Product>();
            if (selectedIds != null)
            {
                List<string> lstIds = selectedIds.Split(',').ToList();
                var ids = lstIds.Select(x => Convert.ToInt32(x)).ToList();

                foreach (var id in lstIds.Select(x => Convert.ToInt32(x)))
                {
                    var productAttributeCombinations = (await _productAttributeService
                        .GetAllProductAttributeCombinationsAsync(id));

                    if (productAttributeCombinations.Any())
                    {
                        ids.Remove(id);
                        foreach (var productAttributeCombination in productAttributeCombinations)
                        {
                            var xmlAttributes = await ProductAttributeParserExtensions.ParseProductAttributeValuesAsync(productAttributeCombination.AttributesXml);
                            var combinationSkuProduct = await _productService.GetProductByIdAsync(productAttributeCombination.ProductId);
                            string productName = combinationSkuProduct.Name;

                            foreach (var xmlAttribute in xmlAttributes)
                            {
                                productName = productName + " -- " + xmlAttribute.Name;
                            }

                            products.Add(new Product
                            {
                                Gtin = productAttributeCombination.Gtin.HasValue() ?
                                productAttributeCombination.Gtin : string.Empty,

                                StockQuantity = productAttributeCombination.StockQuantity != 0 ?
                                productAttributeCombination.StockQuantity : 0,

                                Sku = productAttributeCombination.Sku.HasValue() ?
                                productAttributeCombination.Sku : string.Empty,

                                ManufacturerPartNumber = productAttributeCombination.ManufacturerPartNumber.HasValue() ?
                                productAttributeCombination.Gtin : string.Empty,

                                Price = productAttributeCombination.OverriddenPrice.HasValue ?
                                productAttributeCombination.OverriddenPrice ?? 0 : 0,

                                OldPrice = productAttributeCombination.OldPrice.HasValue ?
                                productAttributeCombination.OldPrice ?? 0 : 0,

                                DisplayOrder = productAttributeCombination.DisplayOrder != 0 ?
                                productAttributeCombination.Id : 0,
                                Name = productName
                            });
                        }
                    }
                }

                var parentProduct = await _productService.GetProductsByIdsAsync(ids.ToArray());
                products.AddRange(parentProduct);
            }
            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null)
            {
                products = await products.WhereAwait(async p => p.VendorId == (await _workContext.GetCurrentVendorAsync()).Id).ToListAsync();
            }

            try
            {
                var bytes = await _exportManager.ExportProductsPriceToXlsxAsync(products);

                return File(bytes, MimeTypes.TextXlsx, "products.xlsx");
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);
                return RedirectToAction("List");
            }
        }
        #endregion

        #endregion

        #region Tier prices

        [HttpPost]
        public virtual async Task<IActionResult> TierPriceList(TierPriceSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return await AccessDeniedDataTablesJson();

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(searchModel.ProductId)
                ?? throw new ArgumentException("No product found with the specified id");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                return Content("This is not your product");

            //prepare model
            var model = await _productModelFactory.PrepareTierPriceListModelAsync(searchModel, product);

            return Json(model);
        }

        public virtual async Task<IActionResult> TierPriceCreatePopup(int productId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(productId)
                ?? throw new ArgumentException("No product found with the specified id");

            //prepare model
            var model = await _productModelFactory.PrepareTierPriceModelAsync(new TierPriceModel(), product, null);

            return View(model);
        }

        [HttpPost]
        [FormValueRequired("save")]
        public virtual async Task<IActionResult> TierPriceCreatePopup(TierPriceModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(model.ProductId)
                ?? throw new ArgumentException("No product found with the specified id");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                return RedirectToAction("List", "Product");

            if (ModelState.IsValid)
            {
                //fill entity from model
                var tierPrice = model.ToEntity<TierPrice>();
                tierPrice.ProductId = product.Id;
                tierPrice.CustomerRoleId = model.CustomerRoleId > 0 ? model.CustomerRoleId : (int?)null;

                await _productService.InsertTierPriceAsync(tierPrice);

                //update "HasTierPrices" property
                await _productService.UpdateHasTierPricesPropertyAsync(product);

                await _customerActivityService.InsertActivityAsync("TierPriceAdd",
                    string.Format(await _localizationService.GetResourceAsync
                    ("ActivityLog.TirePrice.Add"),
                    await TirePriceLogStringValue(tierPrice))
                    , tierPrice);

                ViewBag.RefreshPage = true;

                return View(model);
            }

            //prepare model
            model = await _productModelFactory.PrepareTierPriceModelAsync(model, product, null, true);

            //if we got this far, something failed, redisplay form
            return View(model);
        }

        public virtual async Task<IActionResult> TierPriceEditPopup(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //try to get a tier price with the specified id
            var tierPrice = await _productService.GetTierPriceByIdAsync(id);
            if (tierPrice == null)
                return RedirectToAction("List", "Product");

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(tierPrice.ProductId)
                ?? throw new ArgumentException("No product found with the specified id");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                return RedirectToAction("List", "Product");

            //prepare model
            var model = await _productModelFactory.PrepareTierPriceModelAsync(null, product, tierPrice);

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> TierPriceEditPopup(TierPriceModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //try to get a tier price with the specified id
            var tierPrice = await _productService.GetTierPriceByIdAsync(model.Id);
            if (tierPrice == null)
                return RedirectToAction("List", "Product");

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(tierPrice.ProductId)
                ?? throw new ArgumentException("No product found with the specified id");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                return RedirectToAction("List", "Product");

            if (ModelState.IsValid)
            {
                //fill entity from model
                var lastPrice = tierPrice.Price;
                var lastQuantity = tierPrice.Quantity;
                var lastCustomerRoleId = tierPrice.CustomerRoleId;

                tierPrice = model.ToEntity(tierPrice);
                tierPrice.CustomerRoleId = model.CustomerRoleId > 0 ? model.CustomerRoleId : (int?)null;
                await _productService.UpdateTierPriceAsync(tierPrice);

                await _customerActivityService.InsertActivityAsync("TierPriceEdit",
                    string.Format(await _localizationService.GetResourceAsync
                    ("ActivityLog.TirePrice.Edit"),
                    await TirePriceLogStringValue
                    (tierPrice, lastPrice, lastQuantity, lastCustomerRoleId))
                    , tierPrice);

                ViewBag.RefreshPage = true;

                return View(model);
            }

            //prepare model
            model = await _productModelFactory.PrepareTierPriceModelAsync(model, product, tierPrice, true);

            //if we got this far, something failed, redisplay form
            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> TierPriceDelete(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //try to get a tier price with the specified id
            var tierPrice = await _productService.GetTierPriceByIdAsync(id)
                ?? throw new ArgumentException("No tier price found with the specified id");

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(tierPrice.ProductId)
                ?? throw new ArgumentException("No product found with the specified id");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                return Content("This is not your product");

            await _productService.DeleteTierPriceAsync(tierPrice);

            //update "HasTierPrices" property
            await _productService.UpdateHasTierPricesPropertyAsync(product);

            return new NullJsonResult();
        }

        private async Task<string> TirePriceLogStringValue(TierPrice currentTirePrice,
            decimal lastPrice,
            int lastQuantity,
            int? lastCustomerRoleId)
        {
            string strLog = "";

            if (currentTirePrice.Quantity != lastQuantity)
                strLog += $"{await _localizationService.GetResourceAsync("admin.catalog.products.fields.tirePrice.quantity")}" +
                    $" از : {(lastQuantity > 0 ? lastQuantity : "هیچ")}" +
                    $" به : {(currentTirePrice.Quantity > 0 ? currentTirePrice.Quantity : "هیچ")}";

            if (currentTirePrice.Price != lastPrice)
                strLog += $"{await _localizationService.GetResourceAsync("admin.catalog.products.fields.tirePrice.price")}" +
                    $" از : {(lastPrice > 0 ? lastPrice : "هیچ")}" +
                    $" به : {(currentTirePrice.Price > 0 ? currentTirePrice.Price : "هیچ")}";

            var lastCustomerRoleName = lastCustomerRoleId.HasValue
                        ? (await _customerService.GetCustomerRoleByIdAsync(lastCustomerRoleId.Value))?.Name
                        : await _localizationService.GetResourceAsync("Admin.Catalog.Products.TierPrices.Fields.CustomerRole.All");

            var currentCustomerRoleName = currentTirePrice.CustomerRoleId.HasValue
                        ? (await _customerService.GetCustomerRoleByIdAsync(currentTirePrice.CustomerRoleId.Value))?.Name
                        : await _localizationService.GetResourceAsync("Admin.Catalog.Products.TierPrices.Fields.CustomerRole.All");

            if (currentTirePrice.CustomerRoleId != lastCustomerRoleId)
                strLog += $"{await _localizationService.GetResourceAsync("admin.catalog.products.fields.tirePrice.customerRoleId")}" +
                    $" از : {(lastCustomerRoleId > 0 ? lastCustomerRoleName : "هیچ")}" +
                    $" به : {(currentTirePrice.CustomerRoleId > 0 ? currentCustomerRoleName : "هیچ")}";

            return strLog;
        }

        private async Task<string> TirePriceLogStringValue(TierPrice currentTirePrice)
        {
            string strLog = "";

            if (currentTirePrice.Quantity > 0)
                strLog += $"{await _localizationService.GetResourceAsync("admin.catalog.products.fields.tirePrice.quantity")}" +
                    $" : {(currentTirePrice.Quantity > 0 ? currentTirePrice.Quantity : "هیچ")}";

            if (currentTirePrice.Price > 0)
                strLog += $"{await _localizationService.GetResourceAsync("admin.catalog.products.fields.tirePrice.price")}" +
                    $" : {(currentTirePrice.Price > 0 ? currentTirePrice.Price : "هیچ")}";

            var currentCustomerRoleName = currentTirePrice.CustomerRoleId.HasValue
                        ? (await _customerService.GetCustomerRoleByIdAsync(currentTirePrice.CustomerRoleId.Value))?.Name
                        : await _localizationService.GetResourceAsync("Admin.Catalog.Products.TierPrices.Fields.CustomerRole.All");

            if (currentTirePrice.CustomerRoleId > 0)
                strLog += $"{await _localizationService.GetResourceAsync("admin.catalog.products.fields.tirePrice.customerRoleId")}" +
                    $" : {(currentTirePrice.CustomerRoleId > 0 ? currentCustomerRoleName : "هیچ")}";

            return strLog;
        }

        #endregion

        #region Product attributes

        [HttpPost]
        public virtual async Task<IActionResult> ProductAttributeMappingList(ProductAttributeMappingSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return await AccessDeniedDataTablesJson();

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(searchModel.ProductId)
                ?? throw new ArgumentException("No product found with the specified id");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                return Content("This is not your product");

            //prepare model
            var model = await _productModelFactory.PrepareProductAttributeMappingListModelAsync(searchModel, product);

            return Json(model);
        }

        public virtual async Task<IActionResult> ProductAttributeMappingCreate(int? productId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //validate productId
            if (!productId.HasValue || productId.Value <= 0)
            {
                _notificationService.ErrorNotification("Product ID is required");
                return RedirectToAction("List");
            }

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(productId.Value);
            if (product == null)
            {
                _notificationService.ErrorNotification("No product found with the specified id");
                return RedirectToAction("List");
            }

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
            {
                _notificationService.ErrorNotification(await _localizationService.GetResourceAsync("This is not your product"));
                return RedirectToAction("List");
            }

            //prepare model
            var model = await _productModelFactory.PrepareProductAttributeMappingModelAsync(new ProductAttributeMappingModel(), product, null);

            return View(model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        public virtual async Task<IActionResult> ProductAttributeMappingCreate(ProductAttributeMappingModel model, bool continueEditing)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(model.ProductId)
                ?? throw new ArgumentException("No product found with the specified id");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
            {
                _notificationService.ErrorNotification(await _localizationService.GetResourceAsync("This is not your product"));
                return RedirectToAction("List");
            }

            //ensure this attribute is not mapped yet
            if ((await _productAttributeService.GetProductAttributeMappingsByProductIdAsync(product.Id))
                .Any(x => x.ProductAttributeId == model.ProductAttributeId))
            {
                //redisplay form
                _notificationService.ErrorNotification(await _localizationService.GetResourceAsync("Admin.Catalog.Products.ProductAttributes.Attributes.AlreadyExists"));

                model = await _productModelFactory.PrepareProductAttributeMappingModelAsync(model, product, null, true);

                return View(model);
            }

            //insert mapping
            var productAttributeMapping = model.ToEntity<ProductAttributeMapping>();

            await _productAttributeService.InsertProductAttributeMappingAsync(productAttributeMapping);
            await UpdateLocalesAsync(productAttributeMapping, model);

            if (model.AddPredefinedValues)
            {
                //predefined values
                if (model.ProductAttributeId == await _settingService.GetSettingByKeyAsync<int?>("product.ga.attributeid"))
                {
                    var ga = await _guarantyService.GetChildGuarantiesAsync();
                    foreach (var item in ga)
                    {
                        var pav = new ProductAttributeValue
                        {
                            ProductAttributeMappingId = productAttributeMapping.Id,
                            AttributeValueType = AttributeValueType.Simple,
                            Name = item.Name ?? string.Empty,
                            PriceAdjustment = 0,
                            PriceAdjustmentUsePercentage = false,
                            WeightAdjustment = 0,
                            Cost = 0,
                            IsPreSelected = false,
                            DisplayOrder = 0
                        };
                        await _productAttributeService.InsertProductAttributeValueAsync(pav);
                    }
                }
                else
                {
                    var predefinedValues = await _productAttributeService.GetPredefinedProductAttributeValuesAsync(model.ProductAttributeId);
                    foreach (var predefinedValue in predefinedValues)
                    {
                        var pav = new ProductAttributeValue
                        {
                            ProductAttributeMappingId = productAttributeMapping.Id,
                            AttributeValueType = AttributeValueType.Simple,
                            Name = predefinedValue.Name ?? string.Empty,
                            ColorSquaresRgb = predefinedValue.ColorCode ?? string.Empty,
                            PriceAdjustment = predefinedValue.PriceAdjustment,
                            PriceAdjustmentUsePercentage = predefinedValue.PriceAdjustmentUsePercentage,
                            WeightAdjustment = predefinedValue.WeightAdjustment,
                            Cost = predefinedValue.Cost,
                            IsPreSelected = predefinedValue.IsPreSelected,
                            DisplayOrder = predefinedValue.DisplayOrder
                        };
                        await _productAttributeService.InsertProductAttributeValueAsync(pav);

                        //locales
                        var languages = await _languageService.GetAllLanguagesAsync(true);

                        //localization
                        foreach (var lang in languages)
                        {
                            var name = await _localizationService.GetLocalizedAsync(predefinedValue, x => x.Name, lang.Id, false, false);
                            if (!string.IsNullOrEmpty(name))
                                await _localizedEntityService.SaveLocalizedValueAsync(pav, x => x.Name, name, lang.Id);
                        }
                    }
                }
            }

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Catalog.Products.ProductAttributes.Attributes.Added"));

            if (!continueEditing)
            {
                //select an appropriate card
                SaveSelectedCardName("product-product-attributes");
                return RedirectToAction("Edit", new { id = product.Id });
            }

            return RedirectToAction("ProductAttributeMappingEdit", new { id = productAttributeMapping.Id });
        }

        public virtual async Task<IActionResult> ProductAttributeMappingEdit(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //try to get a product attribute mapping with the specified id
            var productAttributeMapping = await _productAttributeService.GetProductAttributeMappingByIdAsync(id)
                ?? throw new ArgumentException("No product attribute mapping found with the specified id");

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(productAttributeMapping.ProductId)
                ?? throw new ArgumentException("No product found with the specified id");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
            {
                _notificationService.ErrorNotification(await _localizationService.GetResourceAsync("This is not your product"));
                return RedirectToAction("List");
            }

            //prepare model
            var model = await _productModelFactory.PrepareProductAttributeMappingModelAsync(null, product, productAttributeMapping);

            return View(model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        public virtual async Task<IActionResult> ProductAttributeMappingEdit(ProductAttributeMappingModel model, bool continueEditing, IFormCollection form)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //try to get a product attribute mapping with the specified id
            var productAttributeMapping = await _productAttributeService.GetProductAttributeMappingByIdAsync(model.Id)
                ?? throw new ArgumentException("No product attribute mapping found with the specified id");

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(productAttributeMapping.ProductId)
                ?? throw new ArgumentException("No product found with the specified id");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
            {
                _notificationService.ErrorNotification(await _localizationService.GetResourceAsync("This is not your product"));
                return RedirectToAction("List");
            }

            //ensure this attribute is not mapped yet
            if ((await _productAttributeService.GetProductAttributeMappingsByProductIdAsync(product.Id))
                .Any(x => x.ProductAttributeId == model.ProductAttributeId && x.Id != productAttributeMapping.Id))
            {
                //redisplay form
                _notificationService.ErrorNotification(await _localizationService.GetResourceAsync("Admin.Catalog.Products.ProductAttributes.Attributes.AlreadyExists"));

                model = await _productModelFactory.PrepareProductAttributeMappingModelAsync(model, product, productAttributeMapping, true);

                return View(model);
            }
            if (model.AddPredefinedValues)
            {
                //predefined values
                if (model.ProductAttributeId == await _settingService.GetSettingByKeyAsync<int?>("product.ga.attributeid"))
                {
                    var ga = await _guarantyService.GetChildGuarantiesAsync();
                    foreach (var item in ga)
                    {
                        var pav = new ProductAttributeValue
                        {
                            ProductAttributeMappingId = productAttributeMapping.Id,
                            AttributeValueType = AttributeValueType.Simple,
                            Name = item.Name ?? string.Empty,
                            PriceAdjustment = 0,
                            PriceAdjustmentUsePercentage = false,
                            WeightAdjustment = 0,
                            Cost = 0,
                            IsPreSelected = false,
                            DisplayOrder = 0
                        };
                        await _productAttributeService.InsertProductAttributeValueAsync(pav);
                    }
                }
                else
                {
                    var predefinedValues = await _productAttributeService.GetPredefinedProductAttributeValuesAsync(model.ProductAttributeId);
                    foreach (var predefinedValue in predefinedValues)
                    {
                        var pav = new ProductAttributeValue
                        {
                            ProductAttributeMappingId = productAttributeMapping.Id,
                            AttributeValueType = AttributeValueType.Simple,
                            Name = predefinedValue.Name ?? string.Empty,
                            ColorSquaresRgb = predefinedValue.ColorCode ?? string.Empty,
                            PriceAdjustment = predefinedValue.PriceAdjustment,
                            PriceAdjustmentUsePercentage = predefinedValue.PriceAdjustmentUsePercentage,
                            WeightAdjustment = predefinedValue.WeightAdjustment,
                            Cost = predefinedValue.Cost,
                            IsPreSelected = predefinedValue.IsPreSelected,
                            DisplayOrder = predefinedValue.DisplayOrder
                        };
                        await _productAttributeService.InsertProductAttributeValueAsync(pav);

                        //locales
                        var languages = await _languageService.GetAllLanguagesAsync(true);

                        //localization
                        foreach (var lang in languages)
                        {
                            var name = await _localizationService.GetLocalizedAsync(predefinedValue, x => x.Name, lang.Id, false, false);
                            if (!string.IsNullOrEmpty(name))
                                await _localizedEntityService.SaveLocalizedValueAsync(pav, x => x.Name, name, lang.Id);
                        }
                    }
                }
            }

            //fill entity from model
            productAttributeMapping = model.ToEntity(productAttributeMapping);
            await _productAttributeService.UpdateProductAttributeMappingAsync(productAttributeMapping);

            await UpdateLocalesAsync(productAttributeMapping, model);

            await SaveConditionAttributesAsync(productAttributeMapping, model.ConditionModel, form);

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Catalog.Products.ProductAttributes.Attributes.Updated"));

            if (!continueEditing)
            {
                //select an appropriate card
                SaveSelectedCardName("product-product-attributes");
                return RedirectToAction("Edit", new { id = product.Id });
            }

            return RedirectToAction("ProductAttributeMappingEdit", new { id = productAttributeMapping.Id });
        }

        [HttpPost]
        public virtual async Task<IActionResult> ProductAttributeMappingDelete(string id)
        {
            var prm = id.Split(',');
            var inProductEdit = prm.Count() == 1 ? true : false;
            int attributeId = int.Parse(prm[0]);

            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //try to get a product attribute mapping with the specified id
            var productAttributeMapping = await _productAttributeService.GetProductAttributeMappingByIdAsync(attributeId)
                ?? throw new ArgumentException("No product attribute mapping found with the specified id");

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(productAttributeMapping.ProductId)
                ?? throw new ArgumentException("No product found with the specified id");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                return Content("This is not your product");

            //check if existed combinations contains the specified attribute
            var existedCombinations = await _productAttributeService.GetAllProductAttributeCombinationsAsync(product.Id);
            if (existedCombinations?.Any() == true)
            {
                foreach (var combination in existedCombinations)
                {
                    var mappings = await ProductAttributeParserExtensions
                        .ParseProductAttributeMappingsAsync(combination.AttributesXml);

                    if (mappings?.Any(m => m.Id == productAttributeMapping.Id) == true)
                    {
                        //_notificationService.ErrorNotification(
                        //        string.Format(await _localizationService.GetResourceAsync("Admin.Catalog.Products.ProductAttributes.Attributes.AlreadyExistsInCombination"),
                        //        await _productAttributeFormatter.FormatAttributesAsync(product, combination.AttributesXml, await _workContext.GetCurrentCustomerAsync(), ", ")));

                        if (inProductEdit)
                        {
                            return ErrorJson(await _localizationService.GetResourceAsync("Admin.Catalog.Products.ProductAttributes.Attributes.AlreadyExistsInCombination"));
                        }
                        else
                        {
                            return RedirectToAction("ProductAttributeMappingEdit", new { id = productAttributeMapping.Id });
                        }
                    }
                }
            }

            await _productAttributeService.DeleteProductAttributeMappingAsync(productAttributeMapping);


            await _customerActivityService.InsertActivityAsync("DeleteProductAttributeToProduct",
                string.Format(await _localizationService.GetResourceAsync
                ("ActivityLog.DeleteProductAttributeToProduct"), productAttributeMapping.TextPrompt), product);

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Catalog.Products.ProductAttributes.Attributes.Deleted"));

            //select an appropriate card
            SaveSelectedCardName("product-product-attributes");
            if (inProductEdit)
            {
                return new NullJsonResult();
            }
            else
                return RedirectToAction("Edit", new { id = productAttributeMapping.ProductId });
        }

        [HttpPost]
        public virtual async Task<IActionResult> ProductAttributeValueList(ProductAttributeValueSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return await AccessDeniedDataTablesJson();

            //try to get a product attribute mapping with the specified id
            var productAttributeMapping = await _productAttributeService.GetProductAttributeMappingByIdAsync(searchModel.ProductAttributeMappingId)
                ?? throw new ArgumentException("No product attribute mapping found with the specified id");

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(productAttributeMapping.ProductId)
                ?? throw new ArgumentException("No product found with the specified id");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                return Content("This is not your product");

            //prepare model
            var model = await _productModelFactory.PrepareProductAttributeValueListModelAsync(searchModel, productAttributeMapping);

            return Json(model);
        }

        public virtual async Task<IActionResult> ProductAttributeValueCreatePopup(int productAttributeMappingId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //try to get a product attribute mapping with the specified id
            var productAttributeMapping = await _productAttributeService.GetProductAttributeMappingByIdAsync(productAttributeMappingId)
                ?? throw new ArgumentException("No product attribute mapping found with the specified id");

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(productAttributeMapping.ProductId)
                ?? throw new ArgumentException("No product found with the specified id");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                return RedirectToAction("List", "Product");

            //prepare model
            var model = await _productModelFactory.PrepareProductAttributeValueModelAsync(new ProductAttributeValueModel(), productAttributeMapping, null);
            var attributeId = _productAttributeService.GetProductAttributeMappingByIdAsync(model.ProductAttributeMappingId).Result.ProductAttributeId;
            var predefinded = await _productAttributeService.GetPredefinedProductAttributeValuesAsync(attributeId);
            var colorList = new List<SelectListItem>();
            if (predefinded.Any())
            {
                foreach (var item in predefinded)
                {
                    colorList.Add(new SelectListItem()
                    {
                        Text = item.Name + "-" + item.ColorCode,
                        Value = item.ColorCode
                    });
                }
            }
            model.Colors = colorList;
            model.DisplayColorSquaresRgb = model.Colors.Any();
            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> ProductAttributeValueCreatePopup(ProductAttributeValueModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //try to get a product attribute mapping with the specified id
            var productAttributeMapping = await _productAttributeService.GetProductAttributeMappingByIdAsync(model.ProductAttributeMappingId);
            if (productAttributeMapping == null)
                return RedirectToAction("List", "Product");

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(productAttributeMapping.ProductId)
                ?? throw new ArgumentException("No product found with the specified id");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                return RedirectToAction("List", "Product");

            if (productAttributeMapping.AttributeControlType == AttributeControlType.ColorSquares)
            {
                //ensure valid color is chosen/entered
                if (string.IsNullOrEmpty(model.ColorSquaresRgb))
                    ModelState.AddModelError(string.Empty, "Color is required");
                try
                {
                    //ensure color is valid (can be instantiated)
                    System.Drawing.ColorTranslator.FromHtml(model.ColorSquaresRgb);
                }
                catch (Exception exc)
                {
                    ModelState.AddModelError(string.Empty, exc.Message);
                }
            }

            //ensure a picture is uploaded
            if (productAttributeMapping.AttributeControlType == AttributeControlType.ImageSquares && model.ImageSquaresPictureId == 0)
            {
                ModelState.AddModelError(string.Empty, "Image is required");
            }
            //if (model.AttributeValueTypeId == 10)
            //{
            //    var copyProduct = new Product();
            //    string garantyName = string.Empty;
            //    if (model.AssociatedProductId == 0)
            //    {
            //        if (model.GuarantyId.HasValue)
            //        {
            //            garantyName = _guarantyService.GetGuarantyByIdAsync(model.GuarantyId.Value).Result.Name;
            //        }
            //        copyProduct = await CopyBasedProduct(productAttributeMapping.ProductId, model.Name, garantyName);
            //    }
            //    else
            //        copyProduct = await _productService.GetProductByIdAsync(model.AssociatedProductId);

            //    copyProduct.ManufacturerPartNumber = model.TadbirCode;
            //    copyProduct.StockQuantity = model.Quantity;
            //    copyProduct.Price = model.PriceAdjustment > 0 ? model.PriceAdjustment : copyProduct.Price;
            //    copyProduct.VisibleIndividually = false;
            //    copyProduct.ManageInventoryMethod = ManageInventoryMethod.ManageStock;
            //    copyProduct.ProductCost = model.Cost;
            //    copyProduct.OldPrice = model.OldPriceAdjustment;
            //    copyProduct.GuarantyId = model.GuarantyId;
            //    copyProduct.Gtin = model.Gtin;
            //    copyProduct.ManufacturerPartNumber = model.TadbirCode;
            //    copyProduct.Published = model.IsPublished;
            //    await _productService.UpdateProductAsync(copyProduct);
            //    model.AssociatedProductId = copyProduct.Id;
            //    model.AssociatedProductName = copyProduct.Name;
            //    //fill entity from model
            //    var pav = model.ToEntity<ProductAttributeValue>();

            //    pav.Quantity = model.CustomerEntersQty ? 1 : model.Quantity;

            //    await _productAttributeService.InsertProductAttributeValueAsync(pav);

            //    await _customerActivityService.InsertActivityAsync
            //        ("AddProductAttribute",
            //        await AttributeLogStringValue(product, copyProduct, pav, garantyName, true)
            //        , product);

            //    await UpdateLocalesAsync(pav, model);

            //    if (model.IsPublished)
            //    {
            //        await _productAttributeService.InsertProductAttributeCombinationAsync(new ProductAttributeCombination()
            //        {
            //            AllowOutOfStockOrders = false,
            //            ManufacturerPartNumber = model.TadbirCode,
            //            PictureId = model.PictureId,
            //            OverriddenPrice = model.PriceAdjustment,
            //            ProductId = productAttributeMapping.ProductId,
            //            StockQuantity = model.Quantity
            //        });
            //        await _productService.UpdateBaseProductQuantityAndPrice(product.Id);
            //    }

            //    ViewBag.RefreshPage = true;

            //    return View(model);
            //}
            if (ModelState.IsValid)
            {
                //fill entity from model
                var pav = model.ToEntity<ProductAttributeValue>();

                pav.Quantity = model.CustomerEntersQty ? 1 : model.Quantity;
                await _productAttributeService.InsertProductAttributeValueAsync(pav);
                await UpdateLocalesAsync(pav, model);

                ViewBag.RefreshPage = true;

                return View(model);
            }

            //prepare model
            model = await _productModelFactory.PrepareProductAttributeValueModelAsync(model, productAttributeMapping, null, true);
            //if we got this far, something failed, redisplay form
            return View(model);
        }

        private async Task<string> AttributeLogStringValue(Product product, Product copyProduct, ProductAttributeValue pav, string garantyName, bool isCreate = false)
        {
            string strLog = $"نام محصول کانفیگ : {copyProduct.Name}";

            var oldGuarantyName = product.GuarantyId != null ? _guarantyService.GetGuarantyByIdAsync(product.GuarantyId.Value).Result.Name : "هیچ";

            if (product.ManufacturerPartNumber != copyProduct.ManufacturerPartNumber)
                strLog += $"{await _localizationService.GetResourceAsync("admin.catalog.products.fields.manufacturerpartnumber")}" +
                    $" از : {(!string.IsNullOrEmpty(product.ManufacturerPartNumber) ? product.ManufacturerPartNumber : "هیچ")}" +
                    $" به : {(!string.IsNullOrEmpty(copyProduct.ManufacturerPartNumber) ? copyProduct.ManufacturerPartNumber : "هیچ")}";

            if (product.Gtin != copyProduct.Gtin)
                strLog += $"{(!string.IsNullOrEmpty(strLog) ? "," : "")} " +
                    $"{await _localizationService.GetResourceAsync("admin.catalog.products.productattributes.attributes.values.fields.gtin")}" +
                    $" از : {(!string.IsNullOrEmpty(product.Gtin) ? product.Gtin : "هیچ")}" +
                    $" به : {(!string.IsNullOrEmpty(copyProduct.Gtin) ? copyProduct.Gtin : "هیچ")}";

            if (product.GuarantyId != copyProduct.GuarantyId)
                strLog += $"{(!string.IsNullOrEmpty(strLog) ? "," : "")} " +
                    $"{await _localizationService.GetResourceAsync("admin.catalog.guaranty")} " +
                    $"از : {oldGuarantyName}" +
                    $" به : {(!string.IsNullOrEmpty(garantyName) ? garantyName : "هیچ")}";

            if (product.StockQuantity != copyProduct.StockQuantity)
                strLog += $"{(!string.IsNullOrEmpty(strLog) ? "," : "")} " +
                    $"{await _localizationService.GetResourceAsync("admin.catalog.products.fields.stockquantity")}" +
                    $" از : {(product.StockQuantity > 0 ? product.StockQuantity : "هیچ")}" +
                    $" به : {(copyProduct.StockQuantity > 0 ? copyProduct.StockQuantity : "هیچ")}";

            if (product.Price != copyProduct.Price)
                strLog += $"{(!string.IsNullOrEmpty(strLog) ? "," : "")} " +
                    $"{await _localizationService.GetResourceAsync("admin.catalog.products.fields.price")} " +
                    $"از : {(product.Price > 0 ? product.Price : "هیچ")} " +
                    $"به : {(copyProduct.Price > 0 ? copyProduct.Price : "هیچ")}";

            if (product.OldPrice != copyProduct.OldPrice)
                strLog += $"{(!string.IsNullOrEmpty(strLog) ? "," : "")} " +
                    $"{await _localizationService.GetResourceAsync("admin.catalog.products.fields.oldprice")} " +
                    $"از : {(product.OldPrice > 0 ? product.OldPrice : "هیچ")} " +
                    $"به : {(copyProduct.OldPrice > 0 ? copyProduct.OldPrice : "هیچ")}";

            if (product.Published != copyProduct.Published)
                strLog += $"{(!string.IsNullOrEmpty(strLog) ? "," : "")} " +
                    $"{await _localizationService.GetResourceAsync("admin.catalog.attributes.productattributes.usedbyproducts.published")}" +
                    $" از : {(product.Published ? "بلی" : "خیر")}" +
                    $" به : {(copyProduct.Published ? "بلی" : "خیر")}";

            if (isCreate)
                strLog += $"{(!string.IsNullOrEmpty(strLog) ? "," : "")} " +
                $"{await _localizationService.GetResourceAsync("admin.catalog.products.fields.colors")} : {pav.Name}";

            strLog += $"{(!string.IsNullOrEmpty(strLog) ? "," : "")} " +
                $"{await _localizationService.GetResourceAsync("admin.address.addressattributes.values.fields.ispreselected	")} : {(pav.IsPreSelected ? "بلی" : "خیر")}";

            return strLog;
        }

        public virtual async Task<IActionResult> ProductAttributeValueEditPopup(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //try to get a product attribute value with the specified id
            var productAttributeValue = await _productAttributeService.GetProductAttributeValueByIdAsync(id);
            if (productAttributeValue == null)
                return RedirectToAction("List", "Product");

            //try to get a product attribute mapping with the specified id
            var productAttributeMapping = await _productAttributeService.GetProductAttributeMappingByIdAsync(productAttributeValue.ProductAttributeMappingId);
            if (productAttributeMapping == null)
                return RedirectToAction("List", "Product");

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(productAttributeMapping.ProductId)
                ?? throw new ArgumentException("No product found with the specified id");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                return RedirectToAction("List", "Product");

            //prepare model
            var model = await _productModelFactory.PrepareProductAttributeValueModelAsync(null, productAttributeMapping, productAttributeValue);

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> ProductAttributeValueEditPopup(ProductAttributeValueModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //try to get a product attribute value with the specified id
            var productAttributeValue = await _productAttributeService.GetProductAttributeValueByIdAsync(model.Id);
            if (productAttributeValue == null)
                return RedirectToAction("List", "Product");

            //try to get a product attribute mapping with the specified id
            var productAttributeMapping = await _productAttributeService.GetProductAttributeMappingByIdAsync(productAttributeValue.ProductAttributeMappingId);
            if (productAttributeMapping == null)
                return RedirectToAction("List", "Product");

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(productAttributeMapping.ProductId)
                ?? throw new ArgumentException("No product found with the specified id");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                return RedirectToAction("List", "Product");

            if (productAttributeMapping.AttributeControlType == AttributeControlType.ColorSquares)
            {
                //ensure valid color is chosen/entered
                if (string.IsNullOrEmpty(model.ColorSquaresRgb))
                    ModelState.AddModelError(string.Empty, "Color is required");
                try
                {
                    //ensure color is valid (can be instantiated)
                    System.Drawing.ColorTranslator.FromHtml(model.ColorSquaresRgb);
                }
                catch (Exception exc)
                {
                    ModelState.AddModelError(string.Empty, exc.Message);
                }
            }

            //ensure a picture is uploaded
            if (productAttributeMapping.AttributeControlType == AttributeControlType.ImageSquares && model.ImageSquaresPictureId == 0)
            {
                ModelState.AddModelError(string.Empty, "Image is required");
            }

            ModelState.Remove(nameof(model.Name));
            ModelState.Remove(nameof(model.GuarantyId));
            ModelState.Remove(nameof(model.AssociatedProductId));
            if (ModelState.IsValid)
            {
                //fill entity from model
                model.AssociatedProductId = productAttributeValue.AssociatedProductId;
                productAttributeValue = model.ToEntity(productAttributeValue);
                productAttributeValue.Quantity = model.CustomerEntersQty ? 1 : model.Quantity;
                productAttributeValue.Name = model.Name ?? "";
                await _productAttributeService.UpdateProductAttributeValueAsync(productAttributeValue);


                await UpdateLocalesAsync(productAttributeValue, model);

                var thisProduct = await _productService.GetProductByIdAsync(model.AssociatedProductId);

                var currentProduct = new Product
                {
                    ManufacturerPartNumber = thisProduct.ManufacturerPartNumber,
                    Gtin = thisProduct.Gtin,
                    GuarantyId = thisProduct.GuarantyId,
                    StockQuantity = thisProduct.StockQuantity,
                    Price = thisProduct.Price,
                    OldPrice = thisProduct.OldPrice,
                    Published = thisProduct.Published,
                };

                if (thisProduct != null)
                {
                    thisProduct.Price = model.PriceAdjustment;
                    thisProduct.OldPrice = model.OldPriceAdjustment;
                    thisProduct.ProductCost = model.Cost;
                    thisProduct.Gtin = model.Gtin;
                    thisProduct.StockQuantity = model.Quantity;
                    thisProduct.GuarantyId = model.GuarantyId;
                    thisProduct.Sku = model.TadbirCode;
                    await _productService.UpdateProductAsync(thisProduct);

                    await _productService.UpdateCombinationsBasedOnSingleValue(
                        productAttributeMapping.ProductId, model.ProductAttributeMappingId, thisProduct,
                        model.IsPublished, model.Quantity);
                }

                var guaranty = await _guarantyService.GetGuarantyByIdAsync(model.GuarantyId ?? 0);
                await _customerActivityService.InsertActivityAsync("EditProductAttribute",
                    await AttributeLogStringValue
                    (currentProduct, thisProduct, productAttributeValue,
                    guaranty != null ? guaranty.Name : ""), product);

                ViewBag.RefreshPage = true;

                return View(model);
            }

            //prepare model
            model = await _productModelFactory.PrepareProductAttributeValueModelAsync(model, productAttributeMapping, productAttributeValue, true);

            //if we got this far, something failed, redisplay form
            return View(model);
        }


        [HttpPost]
        public virtual async Task<IActionResult> ProductAttributeValueDelete(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //try to get a product attribute value with the specified id
            var productAttributeValue = await _productAttributeService.GetProductAttributeValueByIdAsync(id)
                ?? throw new ArgumentException("No product attribute value found with the specified id");

            //try to get a product attribute mapping with the specified id
            var productAttributeMapping = await _productAttributeService.GetProductAttributeMappingByIdAsync(productAttributeValue.ProductAttributeMappingId)
                ?? throw new ArgumentException("No product attribute mapping found with the specified id");

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(productAttributeMapping.ProductId)
                ?? throw new ArgumentException("No product found with the specified id");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                return Content("This is not your product");
            var associatedProduct = await _productService.GetProductByIdAsync(productAttributeValue.AssociatedProductId);
            if (associatedProduct != null)
            {
                associatedProduct.Published = false;
                associatedProduct.Deleted = true;
                await _productService.UpdateProductAsync(associatedProduct);

                //remove combination
                var combination = (await _productAttributeService.GetAllProductAttributeCombinationsAsync(productAttributeMapping.ProductId))
                    .Where(c => c.ManufacturerPartNumber == associatedProduct.ManufacturerPartNumber);
                foreach (var item in combination)
                {
                    await _productAttributeService.DeleteProductAttributeCombinationAsync(item);
                }
            }

            await _productService.UpdateBaseProductQuantityAndPrice(product.Id);
            await _productAttributeService.DeleteProductAttributeValueAsync(productAttributeValue);

            await _customerActivityService.InsertActivityAsync("DeleteProductAttribute",
                    string.Format(await _localizationService.GetResourceAsync
                    ("ActivityLog.DeleteProductAttribute")
                    , ($"نام : {productAttributeValue.Name} - {product.Name}")),
                    product);

            return new NullJsonResult();
        }

        public virtual async Task<IActionResult> AssociateProductToAttributeValuePopup()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //prepare model
            var model = await _productModelFactory.PrepareAssociateProductToAttributeValueSearchModelAsync(new AssociateProductToAttributeValueSearchModel());

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> AssociateProductToAttributeValuePopupList(AssociateProductToAttributeValueSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _productModelFactory.PrepareAssociateProductToAttributeValueListModelAsync(searchModel);

            return Json(model);
        }

        [HttpPost]
        [FormValueRequired("save")]
        public virtual async Task<IActionResult> AssociateProductToAttributeValuePopup([Bind(Prefix = nameof(AssociateProductToAttributeValueModel))] AssociateProductToAttributeValueModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //try to get a product with the specified id
            var associatedProduct = await _productService.GetProductByIdAsync(model.AssociatedToProductId);
            if (associatedProduct == null)
                return Content("Cannot load a product");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && associatedProduct.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                return Content("This is not your product");

            ViewBag.RefreshPage = true;
            ViewBag.productId = associatedProduct.Id;
            ViewBag.productName = associatedProduct.Name;

            return View(new AssociateProductToAttributeValueSearchModel());
        }

        //action displaying notification (warning) to a store owner when associating some product
        public virtual async Task<IActionResult> AssociatedProductGetWarnings(int productId)
        {
            var associatedProduct = await _productService.GetProductByIdAsync(productId);
            if (associatedProduct == null)
                return Json(new { Result = string.Empty });

            //attributes
            if (await _productAttributeService.GetProductAttributeMappingsByProductIdAsync(associatedProduct.Id) is IList<ProductAttributeMapping> mapping && mapping.Any())
            {
                if (mapping.Any(attribute => attribute.IsRequired))
                    return Json(new { Result = await _localizationService.GetResourceAsync("Admin.Catalog.Products.ProductAttributes.Attributes.Values.Fields.AssociatedProduct.HasRequiredAttributes") });

                return Json(new { Result = await _localizationService.GetResourceAsync("Admin.Catalog.Products.ProductAttributes.Attributes.Values.Fields.AssociatedProduct.HasAttributes") });
            }

            //gift card
            if (associatedProduct.IsGiftCard)
            {
                return Json(new { Result = await _localizationService.GetResourceAsync("Admin.Catalog.Products.ProductAttributes.Attributes.Values.Fields.AssociatedProduct.GiftCard") });
            }

            //downloadable product
            if (associatedProduct.IsDownload)
            {
                return Json(new { Result = await _localizationService.GetResourceAsync("Admin.Catalog.Products.ProductAttributes.Attributes.Values.Fields.AssociatedProduct.Downloadable") });
            }

            return Json(new { Result = string.Empty });
        }

        #endregion

        #region Product attribute combinations

        [HttpPost]
        public virtual async Task<IActionResult> ProductAttributeCombinationList(ProductAttributeCombinationSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return await AccessDeniedDataTablesJson();

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(searchModel.ProductId)
                ?? throw new ArgumentException("No product found with the specified id");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                return Content("This is not your product");

            //prepare model
            var model = await _productModelFactory.PrepareProductAttributeCombinationListModelAsync(searchModel, product);

            return Json(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> ProductAttributeCombinationDelete(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //try to get a combination with the specified id
            var combination = await _productAttributeService.GetProductAttributeCombinationByIdAsync(id)
                ?? throw new ArgumentException("No product attribute combination found with the specified id");

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(combination.ProductId)
                ?? throw new ArgumentException("No product found with the specified id");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                return Content("This is not your product");

            //Try to get festival item of the current combination -> in order to delete the related festival item
            var festivalItem = await _festivalService.GetFestivalItemByItemIdAndItemName(combination.Id, "Combination");

            if (festivalItem is not null)
            {
                //Delete the festival item
                await _festivalService.DeleteFestivalItemAsync(festivalItem);
            }

            await _productAttributeService.DeleteProductAttributeCombinationAsync(combination);

            return new NullJsonResult();
        }

        public virtual async Task<IActionResult> ProductAttributeCombinationCreatePopup(int productId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(productId);
            if (product == null)
                return RedirectToAction("List", "Product");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                return RedirectToAction("List", "Product");

            //prepare model
            var model = await _productModelFactory.PrepareProductAttributeCombinationModelAsync(new ProductAttributeCombinationModel(), product, null);

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> ProductAttributeCombinationCreatePopup(int productId, ProductAttributeCombinationModel model, IFormCollection form)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(productId);
            if (product == null)
                return RedirectToAction("List", "Product");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                return RedirectToAction("List", "Product");

            //attributes
            var warnings = new List<string>();
            var attributesXml = await GetAttributesXmlForProductAttributeCombinationAsync(form, warnings, product.Id);
            //check whether the attribute value is specified
            if (string.IsNullOrEmpty(attributesXml))
                warnings.Add(await _localizationService.GetResourceAsync("Admin.Catalog.Products.ProductAttributes.AttributeCombinations.Alert.FailedValue"));

            warnings.AddRange(await _shoppingCartService.GetShoppingCartItemAttributeWarningsAsync(await _workContext.GetCurrentCustomerAsync(),
                ShoppingCartType.ShoppingCart, product, 1, attributesXml, true));

            //check whether the same attribute combination already exists
            var existingCombination = await ProductAttributeParserExtensions.FindProductAttributeCombinationAsync(product, attributesXml);
            if (existingCombination != null)
                warnings.Add(await _localizationService.GetResourceAsync("Admin.Catalog.Products.ProductAttributes.AttributeCombinations.AlreadyExists"));

            if (!warnings.Any())
            {
                //save combination
                var combination = model.ToEntity<ProductAttributeCombination>();

                //fill attributes
                combination.AttributesXml = attributesXml;

                await _productAttributeService.InsertProductAttributeCombinationAsync(combination);

                //quantity change history
                await _productService.AddStockQuantityHistoryEntryAsync(product, combination.StockQuantity, combination.StockQuantity,
                    message: await _localizationService.GetResourceAsync("Admin.StockQuantityHistory.Messages.Combination.Edit"), combinationId: combination.Id);

                ViewBag.RefreshPage = true;

                return View(model);
            }

            //prepare model
            model = await _productModelFactory.PrepareProductAttributeCombinationModelAsync(model, product, null, true);
            model.Warnings = warnings;

            //if we got this far, something failed, redisplay form
            return View(model);
        }

        public virtual async Task<IActionResult> ProductAttributeCombinationGeneratePopup(int productId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(productId);
            if (product == null)
                return RedirectToAction("List", "Product");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                return RedirectToAction("List", "Product");

            //prepare model
            var model = await _productModelFactory.PrepareProductAttributeCombinationModelAsync(new ProductAttributeCombinationModel(), product, null);

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> ProductAttributeCombinationGeneratePopup(IFormCollection form, ProductAttributeCombinationModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(model.ProductId);
            if (product == null)
                return RedirectToAction("List", "Product");

            var allowedAttributeIds = form.Keys.Where(key => key.Contains("attribute_value_"))
                .Select(key => int.TryParse(form[key], out var id) ? id : 0).Where(id => id > 0).ToList();

            var requiredAttributeNames = await (await _productAttributeService.GetProductAttributeMappingsByProductIdAsync(product.Id))
                .Where(pam => pam.IsRequired)
                .Where(pam => !pam.IsNonCombinable())
                .WhereAwait(async pam => !(await _productAttributeService.GetProductAttributeValuesAsync(pam.Id)).Any(v => allowedAttributeIds.Any(id => id == v.Id)))
                .SelectAwait(async pam => (await _productAttributeService.GetProductAttributeByIdAsync(pam.ProductAttributeId)).Name).ToListAsync();

            if (requiredAttributeNames.Any())
            {
                model = await _productModelFactory.PrepareProductAttributeCombinationModelAsync(model, product, null, true);
                model.ProductAttributes.SelectMany(pa => pa.Values)
                    .Where(v => allowedAttributeIds.Any(id => id == v.Id))
                    .ToList().ForEach(v => v.Checked = "checked");

                model.Warnings.Add(string.Format(await _localizationService.GetResourceAsync("Admin.Catalog.Products.ProductAttributes.AttributeCombinations.SelectRequiredAttributes"), string.Join(", ", requiredAttributeNames)));

                return View(model);
            }

            await GenerateAttributeCombinationsAsync(product, allowedAttributeIds);

            ViewBag.RefreshPage = true;

            return View(new ProductAttributeCombinationModel());
        }

        public virtual async Task<IActionResult> ProductAttributeCombinationEditPopup(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //try to get a combination with the specified id
            var combination = await _productAttributeService.GetProductAttributeCombinationByIdAsync(id);
            if (combination == null)
                return RedirectToAction("List", "Product");

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(combination.ProductId);
            if (product == null)
                return RedirectToAction("List", "Product");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                return RedirectToAction("List", "Product");

            //prepare model
            var model = await _productModelFactory.PrepareProductAttributeCombinationModelAsync(null, product, combination);

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> ProductAttributeCombinationEditPopup(ProductAttributeCombinationModel model, IFormCollection form)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //try to get a combination with the specified id
            var combination = await _productAttributeService.GetProductAttributeCombinationByIdAsync(model.Id);
            if (combination == null)
                return RedirectToAction("List", "Product");

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(combination.ProductId);
            if (product == null)
                return RedirectToAction("List", "Product");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                return RedirectToAction("List", "Product");

            //attributes
            var warnings = new List<string>();
            var attributesXml = await GetAttributesXmlForProductAttributeCombinationAsync(form, warnings, product.Id);

            //check whether the attribute value is specified
            if (string.IsNullOrEmpty(attributesXml))
                warnings.Add(await _localizationService.GetResourceAsync("Admin.Catalog.Products.ProductAttributes.AttributeCombinations.Alert.FailedValue"));

            warnings.AddRange(await _shoppingCartService.GetShoppingCartItemAttributeWarningsAsync(await _workContext.GetCurrentCustomerAsync(),
                ShoppingCartType.ShoppingCart, product, 1, attributesXml, true));

            //check whether the same attribute combination already exists
            var existingCombination = await ProductAttributeParserExtensions.FindProductAttributeCombinationAsync(product, attributesXml);
            if (existingCombination != null && existingCombination.Id != model.Id && existingCombination.AttributesXml.Equals(attributesXml))
                warnings.Add(await _localizationService.GetResourceAsync("Admin.Catalog.Products.ProductAttributes.AttributeCombinations.AlreadyExists"));

            if (!warnings.Any() && ModelState.IsValid)
            {
                var previousStockQuantity = combination.StockQuantity;

                //save combination
                //fill entity from model
                combination = model.ToEntity(combination);
                combination.AttributesXml = attributesXml;

                await _productAttributeService.UpdateProductAttributeCombinationAsync(combination);

                //quantity change history
                await _productService.AddStockQuantityHistoryEntryAsync(product, combination.StockQuantity - previousStockQuantity, combination.StockQuantity,
                    message: await _localizationService.GetResourceAsync("Admin.StockQuantityHistory.Messages.Combination.Edit"), combinationId: combination.Id);

                ViewBag.RefreshPage = true;

                return View(model);
            }

            //prepare model
            model = await _productModelFactory.PrepareProductAttributeCombinationModelAsync(model, product, combination, true);
            model.Warnings = warnings;

            //if we got this far, something failed, redisplay form
            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> GenerateAllAttributeCombinations(int productId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(productId)
                ?? throw new ArgumentException("No product found with the specified id");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                return Content("This is not your product");

            await GenerateAttributeCombinationsAsync(product);

            return Json(new { Success = true });
        }

        #endregion

        #region Product editor settings

        [HttpPost]
        public virtual async Task<IActionResult> SaveProductEditorSettings(ProductModel model, string returnUrl = "")
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //vendors cannot manage these settings
            if (await _workContext.GetCurrentVendorAsync() != null)
                return RedirectToAction("List");

            var productEditorSettings = await _settingService.LoadSettingAsync<ProductEditorSettings>();
            productEditorSettings = model.ProductEditorSettingsModel.ToSettings(productEditorSettings);
            await _settingService.SaveSettingAsync(productEditorSettings);

            //product list
            if (string.IsNullOrEmpty(returnUrl))
                return RedirectToAction("List");

            //prevent open redirection attack
            if (!Url.IsLocalUrl(returnUrl))
                return RedirectToAction("List");

            return Redirect(returnUrl);
        }

        #endregion

        #region Stock quantity history

        [HttpPost]
        public virtual async Task<IActionResult> StockQuantityHistory(StockQuantityHistorySearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return await AccessDeniedDataTablesJson();

            var product = await _productService.GetProductByIdAsync(searchModel.ProductId)
                ?? throw new ArgumentException("No product found with the specified id");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && product.VendorId != (await _workContext.GetCurrentVendorAsync()).Id)
                return Content("This is not your product");

            //prepare model
            var model = await _productModelFactory.PrepareStockQuantityHistoryListModelAsync(searchModel, product);

            return Json(model);
        }

        #endregion

        #region Product Festival

        [HttpPost]
        public virtual async Task<IActionResult> CreateFestivalForProduct(int productId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            var product = await _productService.GetProductByIdAsync(productId);

            if (product == null)
                return BadRequest($"There is no product with id of {productId}");

            if (product.FestivalId != null)
                return BadRequest($"Product with id of {productId} already has a festival");

            var festival = new Festival();

            //prepare festival
            festival.StartDate = DateTime.UtcNow;
            festival.EndDate = DateTime.UtcNow.AddYears(5);

            festival.Name = "Festival_For_Product_Id_" + productId;
            festival.ProductFestival = true;
            festival.Published = true;

            await _festivalService.InsertAsync(festival);

            //update product
            product.FestivalId = festival.Id;

            await _productService.UpdateProductAsync(product);

            return Ok();
        }

        [HttpPost]
        public virtual async Task<IActionResult> DeleteFestivalForProduct(int productId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            var product = await _productService.GetProductByIdAsync(productId);

            if (product == null)
                return BadRequest($"There is no product with id of {productId}");

            if (product.FestivalId == null)
                return BadRequest($"Product with id of {productId} does not have a festival");

            if (product.FestivalId is int festivalId)
            {
                var festival = await _festivalService.GetFestivalByIdAsync(festivalId);
                if (festival != null)
                {
                    await _festivalService.DeleteFestivalAsync(festival);
                    await _festivalService.DeleteBulkFestivalItemsAsync(x => x.FestivalId == festival.Id);
                }
            }

            //update product
            product.FestivalId = null;

            await _productService.UpdateProductAsync(product);

            return Ok();
        }

        #endregion

        #region Product Customer Recommendation

        [HttpPost]
        public virtual async Task<IActionResult> ProductCustomerRecommendations(ProductCustomerRecommendationSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return await AccessDeniedDataTablesJson();

            //Try to get a customer with the specified id
            var product = await _productService.GetProductByIdAsync(searchModel.ProductId);

            if (product is null)
                throw new ArgumentException("No Product found with the specified id");

            //Prepare model
            var model = await _productModelFactory.PrepareSpecificProductCustomerRecommendationsListModelAsync(searchModel);

            return Json(model);
        }

        #endregion

        #endregion
    }
}