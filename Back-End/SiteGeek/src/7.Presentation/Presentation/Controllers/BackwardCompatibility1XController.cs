using Application.Catalog.Interfaces;
using Application.Customers.Interfaces;
using Application.Seo;
using Application.Topics;
using Domain;
using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;

namespace Presentation.Controllers;

//do not inherit it from BasePublicController. otherwise a lot of extra action filters will be called
//they can create guest account(s), etc
public partial class BackwardCompatibility1XController : Controller
{
    #region Fields

    private readonly ICategoryService _categoryService;
    private readonly ICustomerService _customerService;
    private readonly IManufacturerService _manufacturerService;
    private readonly IProductService _productService;
    private readonly IProductTagService _productTagService;
    private readonly ITopicService _topicService;
    private readonly IUrlRecordService _urlRecordService;
    private readonly IWebHelper _webHelper;

    #endregion

    #region Ctor

    public BackwardCompatibility1XController(ICategoryService categoryService,
        ICustomerService customerService,
        IManufacturerService manufacturerService,
        IProductService productService,
        IProductTagService productTagService,
        ITopicService topicService,
        IUrlRecordService urlRecordService,
        IWebHelper webHelper)
    {
        _categoryService = categoryService;
        _customerService = customerService;
        _manufacturerService = manufacturerService;
        _productService = productService;
        _productTagService = productTagService;
        _topicService = topicService;
        _urlRecordService = urlRecordService;
        _webHelper = webHelper;
    }

    #endregion

    #region Methods

    //public async Task<IActionResult> UrlRedirect()
    //{
    //    var rawUrl = _webHelper.GetRawUrl(HttpContext.Request);
    //    var urls = await _urlRecordService.GetAllUrlRedirectsAsync();
    //    var targetUrl = urls.Where(c => WebUtility.UrlDecode(c.OldUrl) == WebUtility.UrlDecode(rawUrl));
    //    if (targetUrl.Any())
    //    {
    //        return RedirectPermanent(targetUrl.FirstOrDefault().NewUrl);
    //    }
    //    return RedirectToRoute("Homepage");
    //}
    public virtual async Task<IActionResult> GeneralRedirect()
    {
        // use Request.RawUrl, for instance to parse out what was invoked
        // this regex will extract anything between a "/" and a ".aspx"
        var regex = new Regex(@"(?<=/).+(?=\.aspx)", RegexOptions.Compiled);
        var rawUrl = _webHelper.GetRawUrl(HttpContext.Request);
        var aspxfileName = regex.Match(rawUrl).Value.ToLowerInvariant();

        switch (aspxfileName)
        {
            //URL without rewriting
            case "product":
                {
                    return await RedirectProduct(_webHelper.QueryString<string>("productid"), false);
                }
            case "category":
                {
                    return await RedirectCategory(_webHelper.QueryString<string>("categoryid"), false);
                }
            case "manufacturer":
                {
                    return await RedirectManufacturer(_webHelper.QueryString<string>("manufacturerid"), false);
                }
            case "producttag":
                {
                    return await RedirectProductTag(_webHelper.QueryString<string>("tagid"), false);
                }
            case "topic":
                {
                    return await RedirectTopic(_webHelper.QueryString<string>("topicid"), false);
                }
            case "profile":
                {
                    return await RedirectUserProfile(_webHelper.QueryString<string>("UserId"));
                }
            case "compareproducts":
                {
                    return RedirectToRoutePermanent("CompareProducts");
                }
            case "contactus":
                {
                    return RedirectToRoutePermanent("ContactUs");
                }
            case "passwordrecovery":
                {
                    return RedirectToRoutePermanent("PasswordRecovery");
                }
            case "login":
                {
                    return RedirectToRoutePermanent("Login");
                }
            case "register":
                {
                    return RedirectToRoutePermanent("Register");
                }
            case "newsarchive":
                {
                    return RedirectToRoutePermanent("NewsArchive");
                }
            case "search":
                {
                    return RedirectToRoutePermanent("ProductSearch");
                }
            case "sitemap":
                {
                    return RedirectToRoutePermanent("Sitemap");
                }
            case "recentlyaddedproducts":
                {
                    return RedirectToRoutePermanent("NewProducts");
                }
            case "shoppingcart":
                {
                    return RedirectToRoutePermanent("ShoppingCart");
                }
            case "wishlist":
                {
                    return RedirectToRoutePermanent("Wishlist");
                }
            case "CheckGiftCardBalance":
                {
                    return RedirectToRoutePermanent("CheckGiftCardBalance");
                }
            default:
                break;
        }

        //no permanent redirect in this case
        return RedirectToRoute("Homepage");
    }

    public virtual async Task<IActionResult> RedirectProduct(string id, bool idIncludesSename = true)
    {
        //we can't use dash in MVC
        var productId = idIncludesSename ? Convert.ToInt32(id.Split(new[] { '-' })[0]) : Convert.ToInt32(id);
        var product = await _productService.GetProductByIdAsync(productId);
        if (product == null)
            return RedirectToRoutePermanent("Homepage");

        return RedirectToRoutePermanent("Product", new { SeName = await _urlRecordService.GetSeNameAsync(product) });
    }

    public virtual async Task<IActionResult> RedirectCategory(string id, bool idIncludesSename = true)
    {
        //we can't use dash in MVC
        var categoryid = idIncludesSename ? Convert.ToInt32(id.Split(new[] { '-' })[0]) : Convert.ToInt32(id);
        var category = await _categoryService.GetCategoryByIdAsync(categoryid);
        if (category == null)
            return RedirectToRoutePermanent("Homepage");

        return RedirectToRoutePermanent("Category", new { SeName = await _urlRecordService.GetSeNameAsync(category) });
    }

    public virtual async Task<IActionResult> RedirectManufacturer(string id, bool idIncludesSename = true)
    {
        //we can't use dash in MVC
        var manufacturerId = idIncludesSename ? Convert.ToInt32(id.Split(new[] { '-' })[0]) : Convert.ToInt32(id);
        var manufacturer = await _manufacturerService.GetManufacturerByIdAsync(manufacturerId);
        if (manufacturer == null)
            return RedirectToRoutePermanent("Homepage");

        return RedirectToRoutePermanent("Manufacturer", new { SeName = await _urlRecordService.GetSeNameAsync(manufacturer) });
    }

    public virtual async Task<IActionResult> RedirectProductTag(string id, bool idIncludesSename = true)
    {
        //we can't use dash in MVC
        var tagId = idIncludesSename ? Convert.ToInt32(id.Split(new[] { '-' })[0]) : Convert.ToInt32(id);
        var tag = await _productTagService.GetProductTagByIdAsync(tagId);
        if (tag == null)
            return RedirectToRoutePermanent("Homepage");

        return RedirectToRoutePermanent("ProductsByTag", new { productTagId = tag.Id });
    }

    public virtual async Task<IActionResult> RedirectTopic(string id, bool idIncludesSename = true)
    {
        //we can't use dash in MVC
        var topicId = idIncludesSename ? Convert.ToInt32(id.Split(new[] { '-' })[0]) : Convert.ToInt32(id);
        var topic = await _topicService.GetTopicByIdAsync(topicId);
        if (topic == null)
            return RedirectToRoutePermanent("Homepage");

        return RedirectToRoutePermanent("Topic", new { SeName = await _urlRecordService.GetSeNameAsync(topic) });
    }

    public virtual async Task<IActionResult> RedirectUserProfile(string id)
    {
        //we can't use dash in MVC
        var userId = Convert.ToInt32(id);
        var user = await _customerService.GetCustomerByIdAsync(userId);
        if (user == null)
            return RedirectToRoutePermanent("Homepage");

        return RedirectToRoutePermanent("CustomerProfile", new { id = user.Id });
    }

    #endregion
}