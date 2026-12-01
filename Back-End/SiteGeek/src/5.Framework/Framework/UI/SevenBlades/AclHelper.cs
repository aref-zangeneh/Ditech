using Application.Customers.Interfaces;
using Domain;
using Domain.Entities.Catalog;
using Domain.Entities.Security;
using Domain.Interfaces.Persistence;
using Framework.UI.SevenBlades.Interfaces;
using SharedKernel.Settings.Catalog;

namespace Framework.UI.SevenBlades;
public class AclHelper : IAclHelper
{
    private readonly IRepository<AclRecord> _aclRepository;
    private readonly CatalogSettings _catalogSettings;
    private readonly IRepository<Category> _categoryRepository;
    private readonly ICustomerService _customerService;
    private readonly IRepository<Manufacturer> _manufacturerRepository;
    private readonly IRepository<Product> _productRepository;
    private readonly IWorkContext _workContext;

    public AclHelper(IWorkContext workContext, IRepository<AclRecord> aclRepository,
        IRepository<Product> productRepository, IRepository<Manufacturer> manufacturerRepository,
        IRepository<Category> categoryRepository, CatalogSettings catalogSettings, ICustomerService customerService)
    {
        _workContext = workContext;
        _aclRepository = aclRepository;
        _productRepository = productRepository;
        _manufacturerRepository = manufacturerRepository;
        _categoryRepository = categoryRepository;
        _catalogSettings = catalogSettings;
        _customerService = customerService;
    }

    public async Task<IQueryable<Product>> GetAvailableProductsForCurrentCustomerAsync()
    {
        var customerService = _customerService;
        var allowedCustomerRolesIds =
            await customerService.GetCustomerRoleIdsAsync(await _workContext.GetCurrentCustomerAsync());
        var result = _productRepository.Table.Select(p => p);
        if (!_catalogSettings.IgnoreAcl)
            result = from p in _productRepository.Table
                     join acl in _aclRepository.Table on p.Id equals acl.EntityId into p_acl
                     from acl in p_acl.DefaultIfEmpty()
                     where !p.SubjectToAcl || (acl.EntityName == "Product" &&
                                               allowedCustomerRolesIds.Contains(acl.CustomerRoleId))
                     select p;
        return result;
    }

    public async Task<IQueryable<Manufacturer>> GetAvailableManufacturersForCurrentCustomerAsync()
    {
        var customerService = _customerService;
        var allowedCustomerRolesIds =
            await customerService.GetCustomerRoleIdsAsync(await _workContext.GetCurrentCustomerAsync());
        var result = _manufacturerRepository.Table.Select(m => m);
        if (!_catalogSettings.IgnoreAcl)
            result = from m in _manufacturerRepository.Table
                     join acl in _aclRepository.Table on m.Id equals acl.EntityId into m_acl
                     from acl in m_acl.DefaultIfEmpty()
                     where !m.SubjectToAcl || (acl.EntityName == "Manufacturer" &&
                                               allowedCustomerRolesIds.Contains(acl.CustomerRoleId))
                     select m;
        return result;
    }

    public async Task<IQueryable<Category>> GetAvailableCategoriesForCurrentCustomerAsync()
    {
        var customerService = _customerService;
        var allowedCustomerRolesIds =
            await customerService.GetCustomerRoleIdsAsync(await _workContext.GetCurrentCustomerAsync());
        var result = _categoryRepository.Table.Select(c => c);
        if (!_catalogSettings.IgnoreAcl)
            result = from c in _categoryRepository.Table
                     join acl in _aclRepository.Table on c.Id equals acl.EntityId into c_acl
                     from acl in c_acl.DefaultIfEmpty()
                     where !c.SubjectToAcl || (acl.EntityName == "Category" &&
                                               allowedCustomerRolesIds.Contains(acl.CustomerRoleId))
                     select c;
        return result;
    }

    public async Task<Dictionary<int, int>> GetCategoryAndParentCategoryIdsForCurrentCustomerAsync()
    {
        var customerService = _customerService;
        var allowedCustomerRolesIds =
            await customerService.GetCustomerRoleIdsAsync(await _workContext.GetCurrentCustomerAsync());
        var source = _categoryRepository.Table.Select(c => new
        {
            categoryId = c.Id,
            parentCategoryId = c.ParentCategoryId
        });
        if (!_catalogSettings.IgnoreAcl)
            source = from c in _categoryRepository.Table
                     join acl in _aclRepository.Table on c.Id equals acl.EntityId into c_acl
                     from acl in c_acl.DefaultIfEmpty()
                     where (c.ParentCategoryId > 0 && !c.SubjectToAcl) || (acl.EntityName == "Category" &&
                                                                           allowedCustomerRolesIds.Contains(
                                                                               acl.CustomerRoleId))
                     select new { categoryId = c.Id, parentCategoryId = c.ParentCategoryId };
        var list = source.ToList();
        var dictionary = new Dictionary<int, int>();
        foreach (var item in list)
            if (!dictionary.ContainsKey(item.categoryId))
                dictionary.Add(item.categoryId, item.parentCategoryId);
        return dictionary;
    }

    public async Task<string> GetAllowedCustomerRolesIdsAsync()
    {
        var customerService = _customerService;
        return string.Join(",",
            await customerService.GetCustomerRoleIdsAsync(await _workContext.GetCurrentCustomerAsync()));
    }
}
