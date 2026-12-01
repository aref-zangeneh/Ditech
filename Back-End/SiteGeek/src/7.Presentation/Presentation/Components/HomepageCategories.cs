using Application.Catalog.Interfaces;
using Application.Configuration;
using Framework.Components;
using Microsoft.AspNetCore.Mvc;
using Presentation.Factories;

namespace Presentation.Components
{
    public class HomepageCategoriesViewComponent : SiteGeekViewComponent
    {
        private readonly ICatalogModelFactory _catalogModelFactory;
        private readonly ISettingService _settingService;
        private readonly ICategoryService _categoryService;

        public HomepageCategoriesViewComponent(ICatalogModelFactory catalogModelFactory, ISettingService settingService, ICategoryService categoryService)
        {
            _catalogModelFactory = catalogModelFactory;
            _settingService = settingService;
            _categoryService = categoryService;
        }

        /// <returns>A task that represents the asynchronous operation</returns>
        public async Task<IViewComponentResult> InvokeAsync(string section)
        {
            if (!string.IsNullOrEmpty(section))
            {
                var model = new List<Models.Catalog.CategoryModel>();
                var setting = await _settingService.GetSettingByKeyAsync<List<int>>("CustomeCategoryShortcut." + section);
                if (setting.Any())
                {
                    var category = await _categoryService.GetCategoriesByIdsAsync(setting.ToArray());
                    foreach (var item in category)
                    {
                        model.Add(await _catalogModelFactory.PrepareCategoryModelAsync(item, new Models.Catalog.CatalogProductsCommand()));
                    }
                    if (model.Any())
                        return View(model);
                }
            }
            return Content("");
        }
    }
}
