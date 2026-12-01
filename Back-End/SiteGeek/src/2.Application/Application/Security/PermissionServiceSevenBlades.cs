using Application.Customers.Interfaces;
using Application.Localization.Interfaces;
using Domain;
using Domain.Entities.Customers;
using Domain.Entities.Security;
using Domain.Interfaces.Infrastructure;
using Domain.Interfaces.Persistence;
using SharedKernel.Extensions.Data;
using SharedKernel.Infrastructure;

namespace Application.Security
{
    public class PermissionServiceSevenBlades : PermissionService
    {
        private readonly IRepository<PermissionRecord> _permissionRecordRepository;

        public PermissionServiceSevenBlades(ICustomerService customerService, ILocalizationService localizationService,
            IRepository<CustomerRole> customerRoleRepository,
            IRepository<PermissionRecord> permissionRecordRepository,
            IRepository<PermissionRecordCustomerRoleMapping> permissionRecordCustomerRoleMappingRepository,
            IStaticCacheManager staticCacheManager, ITypeFinder typerFinder, IWorkContext workContext)
            : base(customerService, localizationService, customerRoleRepository, permissionRecordRepository,
                permissionRecordCustomerRoleMappingRepository, staticCacheManager, typerFinder, workContext)
        {
            _permissionRecordRepository = permissionRecordRepository;
        }

        public override async Task<IList<PermissionRecord>> GetAllPermissionRecordsAsync()
        {
            return await (from pr in _permissionRecordRepository.Table
                          where !pr.SystemName.Contains("SevenBlades")
                          orderby pr.Name
                          select pr).ToListAsync();
        }
    }
}