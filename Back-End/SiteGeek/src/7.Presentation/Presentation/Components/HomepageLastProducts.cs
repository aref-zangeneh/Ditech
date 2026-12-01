using Application.Catalog.Interfaces;
using Application.Security;
using Application.Stores;
using Domain.Entities.Catalog;
using Domain.Interfaces.Persistence;
using Framework.Components;
using Microsoft.AspNetCore.Mvc;
using Presentation.Factories;
using SharedKernel.Settings.Catalog;

namespace Presentation.Components
{
    public class HomepageLastProductsViewComponent : SiteGeekViewComponent
    {
        private readonly IAclService _aclService;
        private readonly IProductModelFactory _productModelFactory;
        private readonly IProductService _productService;
        private readonly IStoreMappingService _storeMappingService;
        private readonly CatalogSettings _catalogSettings;
        private readonly IRepository<Product> _repository;

        public HomepageLastProductsViewComponent(IAclService aclService,
            IProductModelFactory productModelFactory,
            IProductService productService,
            IStoreMappingService storeMappingService, CatalogSettings catalogSettings, IRepository<Product> repository)
        {
            _aclService = aclService;
            _productModelFactory = productModelFactory;
            _productService = productService;
            _storeMappingService = storeMappingService;
            _catalogSettings = catalogSettings;
            _repository = repository;
        }

        /// <returns>A task that represents the asynchronous operation</returns>
        public async Task<IViewComponentResult> InvokeAsync(int? productCount, int? productThumbPictureSize = 0)
        {
            var products = await _productService.LatestProductsForHomepageAsync();
            if (!products.Any())
                return Content("");

            var model = (await _productModelFactory.PrepareProductOverviewModelsAsync
                (products, preparePriceModel: true, preparePictureModel: true, productThumbPictureSize: productThumbPictureSize)).ToList();

            return View(model);
        }
    }
}