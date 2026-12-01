using Application.Catalog.Interfaces;
using Application.Seo;
using Application.Topics;
using Application.Vendors.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

//do not inherit it from BasePublicController. otherwise a lot of extra action filters will be called
//they can create guest account(s), etc
public partial class BackwardCompatibility2XController : Controller
{
    #region Fields

    private readonly ICategoryService _categoryService;
    private readonly IManufacturerService _manufacturerService;
    private readonly IProductTagService _productTagService;
    private readonly IProductService _productService;
    private readonly ITopicService _topicService;
    private readonly IUrlRecordService _urlRecordService;
    private readonly IVendorService _vendorService;

    #endregion

    #region Ctor

    public BackwardCompatibility2XController(ICategoryService categoryService,
        IManufacturerService manufacturerService,
        IProductTagService productTagService,
        IProductService productService,
        ITopicService topicService,
        IUrlRecordService urlRecordService,
        IVendorService vendorService)
    {
        _categoryService = categoryService;
        _manufacturerService = manufacturerService;
        _productTagService = productTagService;
        _productService = productService;
        _topicService = topicService;
        _urlRecordService = urlRecordService;
        _vendorService = vendorService;
    }

    #endregion

    #region Methods

    //in versions 2.00-2.65 we had ID in product URLs
    public virtual async Task<IActionResult> RedirectProductById(int productId)
    {
        var product = await _productService.GetProductByIdAsync(productId);
        if (product == null)
            return RedirectToRoutePermanent("Homepage");

        return RedirectToRoutePermanent("Product", new { SeName = await _urlRecordService.GetSeNameAsync(product) });
    }

    //in versions 2.00-2.65 we had ID in category URLs
    public virtual async Task<IActionResult> RedirectCategoryById(int categoryId)
    {
        var category = await _categoryService.GetCategoryByIdAsync(categoryId);
        if (category == null)
            return RedirectToRoutePermanent("Homepage");

        return RedirectToRoutePermanent("Category", new { SeName = await _urlRecordService.GetSeNameAsync(category) });
    }

    //in versions 2.00-2.65 we had ID in manufacturer URLs
    public virtual async Task<IActionResult> RedirectManufacturerById(int manufacturerId)
    {
        var manufacturer = await _manufacturerService.GetManufacturerByIdAsync(manufacturerId);
        if (manufacturer == null)
            return RedirectToRoutePermanent("Homepage");

        return RedirectToRoutePermanent("Manufacturer", new { SeName = await _urlRecordService.GetSeNameAsync(manufacturer) });
    }

    //in versions 2.00-3.20 we had SystemName in topic URLs
    public virtual async Task<IActionResult> RedirectTopicBySystemName(string systemName)
    {
        var topic = await _topicService.GetTopicBySystemNameAsync(systemName);
        if (topic == null)
            return RedirectToRoutePermanent("Homepage");

        return RedirectToRoutePermanent("Topic", new { SeName = await _urlRecordService.GetSeNameAsync(topic) });
    }

    //in versions 3.00-3.20 we had ID in vendor URLs
    public virtual async Task<IActionResult> RedirectVendorById(int vendorId)
    {
        var vendor = await _vendorService.GetVendorByIdAsync(vendorId);
        if (vendor == null)
            return RedirectToRoutePermanent("Homepage");

        return RedirectToRoutePermanent("Vendor", new { SeName = await _urlRecordService.GetSeNameAsync(vendor) });
    }

    //in versions 3.00-4.00 we had ID in product tag URLs
    public virtual async Task<IActionResult> RedirectProductTagById(int productTagId)
    {
        var productTag = await _productTagService.GetProductTagByIdAsync(productTagId);
        if (productTag == null)
            return RedirectToRoutePermanent("Homepage");

        return RedirectToRoutePermanent("ProductsByTag", new { SeName = await _urlRecordService.GetSeNameAsync(productTag) });
    }

    #endregion
}