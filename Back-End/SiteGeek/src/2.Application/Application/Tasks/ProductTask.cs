using Application.Catalog.Interfaces;
using Application.ScheduleTasks;

namespace Application.Tasks;
public class ProductTask : IScheduleTask
{
    private readonly IProductService _productService;

    public ProductTask(IProductService productService)
    {
        _productService = productService;
    }

    public async System.Threading.Tasks.Task ExecuteAsync()
    {
        await _productService.UpdateBaseProductPrice();
    }
}
