using Application.Tax.Interfaces;
using Framework.Models.Extensions;
using Presentation.Areas.Admin.Infrastructure.Mapper.Extensions;
using Presentation.Areas.Admin.Models.Tax;
using SharedKernel.Extensions.Data;
using SharedKernel.Settings.Tax;

namespace Presentation.Areas.Admin.Factories
{
    /// <summary>
    /// Represents the tax model factory implementation
    /// </summary>
    public partial class TaxModelFactory : ITaxModelFactory
    {
        #region Fields

        private readonly ITaxCategoryService _taxCategoryService;
        private readonly TaxSettings _taxSettings;

        #endregion

        #region Ctor

        public TaxModelFactory(
            ITaxCategoryService taxCategoryService,
            TaxSettings taxSettings)
        {
            _taxCategoryService = taxCategoryService;
            _taxSettings = taxSettings;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Prepare tax provider search model
        /// </summary>
        /// <param name="searchModel">Tax provider search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the ax provider search model
        /// </returns>
        public virtual Task<TaxProviderSearchModel> PrepareTaxProviderSearchModelAsync(TaxProviderSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            //prepare page parameters
            searchModel.SetGridPageSize();

            return Task.FromResult(searchModel);
        }

        /// <summary>
        /// Prepare paged tax provider list model
        /// </summary>
        /// <param name="searchModel">Tax provider search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the ax provider list model
        /// </returns>
        public virtual async Task<TaxProviderListModel> PrepareTaxProviderListModelAsync(TaxProviderSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            const string builtInSystemName = "Tax.FixedOrByCountryStateZip";
            var isPrimary = string.IsNullOrWhiteSpace(_taxSettings?.ActiveTaxProviderSystemName) ||
                            string.Equals(_taxSettings.ActiveTaxProviderSystemName, builtInSystemName, StringComparison.OrdinalIgnoreCase);

            var providers = new List<TaxProviderModel>
            {
                new TaxProviderModel
                {
                    FriendlyName = "مالیات بر ارزش افزوده (نرخ ثابت و بر اساس دسته‌بندی مالیاتی)",
                    SystemName = builtInSystemName,
                    IsPrimaryTaxProvider = isPrimary,
                    ConfigurationUrl = "/Admin/Tax/Categories"
                }
            }.ToPagedList(searchModel);

            var model = new TaxProviderListModel().PrepareToGrid(searchModel, providers, () => providers);
            return await Task.FromResult(model);
        }

        /// <summary>
        /// Prepare tax category search model
        /// </summary>
        /// <param name="searchModel">Tax category search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the ax category search model
        /// </returns>
        public virtual Task<TaxCategorySearchModel> PrepareTaxCategorySearchModelAsync(TaxCategorySearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            //prepare page parameters
            searchModel.SetGridPageSize();

            return Task.FromResult(searchModel);
        }

        /// <summary>
        /// Prepare paged tax category list model
        /// </summary>
        /// <param name="searchModel">Tax category search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the ax category list model
        /// </returns>
        public virtual async Task<TaxCategoryListModel> PrepareTaxCategoryListModelAsync(TaxCategorySearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            //get tax categories
            var taxCategories = (await _taxCategoryService.GetAllTaxCategoriesAsync()).ToPagedList(searchModel);

            //prepare grid model
            var model = new TaxCategoryListModel().PrepareToGrid(searchModel, taxCategories, () =>
            {
                //fill in model values from the entity
                return taxCategories.Select(taxCategory => taxCategory.ToModel<TaxCategoryModel>());
            });

            return model;
        }

        #endregion
    }
}