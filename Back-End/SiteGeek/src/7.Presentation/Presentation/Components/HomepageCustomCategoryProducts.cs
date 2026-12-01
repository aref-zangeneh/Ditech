using Application.Catalog.Interfaces;
using Application.Security;
using Application.Stores;
using Domain.Entities.Catalog;
using Framework.Components;
using Microsoft.AspNetCore.Mvc;
using Presentation.Factories;
using Presentation.Models.Catalog;

namespace Presentation.Components
{
    public class HomepageCustomCategoryProducts : SiteGeekViewComponent
    {
        private readonly IAclService _aclService;
        private readonly IProductModelFactory _productModelFactory;
        private readonly IProductService _productService;
        private readonly IStoreMappingService _storeMappingService;
        private readonly ICategoryService _categoryService;
        private readonly ICatalogModelFactory _catalogModelFactory;

        public HomepageCustomCategoryProducts(IAclService aclService,
            IProductModelFactory productModelFactory,
            IProductService productService,
            IStoreMappingService storeMappingService,
            ICategoryService categoryService,
            ICatalogModelFactory catalogModelFactory)
        {
            _aclService = aclService;
            _productModelFactory = productModelFactory;
            _productService = productService;
            _storeMappingService = storeMappingService;
            _categoryService = categoryService;
            _catalogModelFactory = catalogModelFactory;
        }

        /// <returns>A task that represents the asynchronous operation</returns>
        public async Task<IViewComponentResult> InvokeAsync(int categoryId = 0, int? productThumbPictureSize = 0)
        {
            var model = new List<Category>();
            if (categoryId == 0)
                model.AddRange(await _categoryService.GetAllCategoriesDisplayedOnHomepageAsync());
            else
            {
                var category = await _categoryService.GetCategoryByIdAsync(categoryId);
                if (category != null)
                    model.Add(category);
            }

            if (!model.Any())
                return Content("");


            var products = new List<CategoryProductOverviewModel>();
            foreach (var item in model)
            {
                var product = await _productModelFactory.PrepareProductCategoryOverviewModelsAsync(item, productThumbPictureSize);
                if (product != null)
                    products.Add(product);
            }
            if (!products.Any())
            {
                return Content("");
            }
            return View(products);
        }
    }
}