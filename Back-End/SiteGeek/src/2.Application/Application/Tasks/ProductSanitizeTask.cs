using Application.Catalog.Interfaces;
using Application.Localization.Interfaces;
using Application.Logging;
using Application.ScheduleTasks;
using Domain.Entities.Catalog;
using Domain.Entities.Logging.Enums;
using Domain.Interfaces.Persistence;

namespace Application.Tasks;
public partial class ProductSanitizeTask : IScheduleTask
{
    #region Fields

    private readonly ILogger _logger;
    private readonly IProductService _productService;
    private readonly IRepository<Product> _productRepository;
    private readonly IProductAttributeService _productAttributeService;
    private readonly ILocalizationService _localizationService;

    #endregion

    #region Ctor

    public ProductSanitizeTask(ILogger logger,
        IProductService productService,
        IRepository<Product> productRepository,
        IProductAttributeService productAttributeService,
        ILocalizationService localizationService)
    {
        _logger = logger;
        _productService = productService;
        _productRepository = productRepository;
        _productAttributeService = productAttributeService;
        _localizationService = localizationService;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Executes a task
    /// </summary>
    public virtual async System.Threading.Tasks.Task ExecuteAsync()
    {
        var products = _productRepository.Table;
        var productsList = products.ToList();

        foreach (var product in productsList)
        {
            var oldProduct = product;
            var stockQuantity = product.StockQuantity;
            var price = product.Price;
            var combinations = await _productAttributeService.GetAllProductAttributeCombinationsAsync(product.Id);
            var availableCombinations = combinations.Where(comb => comb.StockQuantity > 0 && comb.OverriddenPrice.HasValue && comb.OverriddenPrice.Value > 0);
            if (combinations.Any())
            {
                if (availableCombinations.Any())
                {
                    var targetCombination = availableCombinations.OrderBy(c => c.DisplayOrder).FirstOrDefault();
                    product.Price = targetCombination.OverriddenPrice.Value;
                    product.StockQuantity = targetCombination.StockQuantity;
                }
                else
                {
                    product.Price = 0;
                    product.StockQuantity = 0;
                }
                if (price != oldProduct.Price || stockQuantity != oldProduct.StockQuantity)
                {
                    try
                    {
                        if (product.Price == product.OldPrice)
                            product.OldPrice = 0;
                        await _productService.UpdateProductAsync(product);
                        await _logger.InsertLogAsync(LogLevel.Information, await _localizationService.GetResourceAsync("Admin.Task.Sanitize.ProductsPriceAndQuantity.Run"), null);
                    }
                    catch (Exception ex)
                    {
                        await _logger.InsertLogAsync(LogLevel.Error, await _localizationService.GetResourceAsync("Admin.Task.Sanitize.ProductsPriceAndQuantity.FailedToRun"), ex.StackTrace);
                    }

                }
            }
        }
    }

    #endregion
}