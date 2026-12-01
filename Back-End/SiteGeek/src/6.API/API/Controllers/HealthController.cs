using Domain.Entities.Catalog;
using Domain.Interfaces.Persistence;
using Microsoft.AspNetCore.Mvc;
using Persistence;

namespace API.Controllers;

[ApiController]
public class HealthController : ControllerBase
{
    private readonly IRepository<Product> _productRepository;

    public HealthController(IRepository<Product> productRepository)
    {
        _productRepository = productRepository;
    }

    [HttpGet("/health")]
    [HttpGet("/api/health")]
    public async Task<IActionResult> Get()
    {
        var dbInstalled = DataSettingsManager.IsDatabaseInstalled();
        int? productCount = null;
        string dbStatus = dbInstalled ? "connected" : "not_configured";

        if (dbInstalled)
        {
            try
            {
                var products = await _productRepository.GetAllAsync(q => q, includeDeleted: false);
                productCount = products.Count;
            }
            catch (Exception ex)
            {
                return StatusCode(503, new
                {
                    status = "unhealthy",
                    service = "SiteGeek.API",
                    database = "error",
                    error = ex.Message,
                    timestampUtc = DateTime.UtcNow
                });
            }
        }

        return Ok(new
        {
            status = "healthy",
            service = "SiteGeek.API",
            database = dbStatus,
            productCount,
            timestampUtc = DateTime.UtcNow
        });
    }
}
