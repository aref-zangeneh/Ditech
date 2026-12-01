using Application.Catalog.Interfaces;
using Application.Guaranties;
using Application.Security;
using Framework.Components;
using Microsoft.AspNetCore.Mvc;
using Presentation.Areas.Admin.Factories;
using Presentation.Models.ShoppingCart;
using SharedKernel.Settings.Orders;

namespace Presentation.Components
{
    public class FlyoutShoppingCartViewComponent : SiteGeekViewComponent
    {
        private readonly IPermissionService _permissionService;
        private readonly IShoppingCartModelFactory _shoppingCartModelFactory;
        private readonly ShoppingCartSettings _shoppingCartSettings;
        private readonly IProductService _productService;
        private readonly IGuarantyService _guarantyService;
        private readonly IProductAttributeService _productAttributeService;

        public FlyoutShoppingCartViewComponent(IPermissionService permissionService,
            IShoppingCartModelFactory shoppingCartModelFactory,
            ShoppingCartSettings shoppingCartSettings,
            IProductService productService,
            IGuarantyService guarantyService,
            IProductAttributeService productAttributeService)
        {
            _permissionService = permissionService;
            _shoppingCartModelFactory = shoppingCartModelFactory;
            _shoppingCartSettings = shoppingCartSettings;
            _productService = productService;
            _guarantyService = guarantyService;
            _productAttributeService = productAttributeService;
        }

        /// <returns>A task that represents the asynchronous operation</returns>
        public async Task<IViewComponentResult> InvokeAsync()
        {
            if (!_shoppingCartSettings.MiniShoppingCartEnabled)
                return Content("");

            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.EnableShoppingCart))
                return Content("");

            //var model = await _shoppingCartModelFactory.PrepareMiniShoppingCartModelAsync();
            var model = new List<MiniShoppingCartModel>();
            //foreach (var item in model.Items)
            //{
            //    if (item.AttributeInfo.Count > 0)
            //    {
            //        var product = await _productService.GetProductByIdAsync(item.ProductId);
            //        if (product.GuarantyId != null)
            //            item.Guaranty = (await _guarantyService.GetGuarantyByIdAsync(product.GuarantyId.Value)).Name;
            //        if (!string.IsNullOrEmpty(product.Color))
            //        {
            //            var color = await _productAttributeService.SearchColorAsync(product.Color);
            //            if (color != null)
            //            {
            //                item.Color = new ProductDetailsModel.ColorModel()
            //                {
            //                    Name = color.Name,
            //                    Hex = color.ColorCode
            //                };

            //            }
            //        }
            //    }

            //}
            return View(model);
        }
    }
}
