using Application.Localization.Interfaces;
using Application.Messages.Interfaces;
using Domain;
using Domain.Defaults;
using Domain.Entities.Guaranties;
using Domain.Entities.Logging;
using Domain.Interfaces.Infrastructure;
using Domain.Interfaces.Persistence;
using SharedKernel;
using SharedKernel.Extensions.Data;
using SharedKernel.Helpers;


namespace Application.Guaranties;

public class GuarantyService : IGuarantyService
{
    private readonly IRepository<Guaranty> _guarantyRepository;
    private readonly IRepository<ActivityLogType> _activityLogTypeRepository;
    private readonly IStaticCacheManager _staticCacheManager;
    private readonly INotificationService _notificationService;
    private readonly ILocalizationService _localizationService;
    private readonly IWorkContext _workContext;

    public GuarantyService(IRepository<Guaranty> guarantyRepository,
        IStaticCacheManager staticCacheManager, INotificationService notificationService,
        ILocalizationService localizationService, IWorkContext workContext, IRepository<ActivityLogType> activityLogTypeRepository)
    {
        _guarantyRepository = guarantyRepository;
        _staticCacheManager = staticCacheManager;
        _notificationService = notificationService;
        _localizationService = localizationService;
        _workContext = workContext;
        _activityLogTypeRepository = activityLogTypeRepository;
    }

    public async Task<Tuple<bool, string>> DeleteGuarantyAsync(Guaranty guaranty)
    {
        if (guaranty == null)
            throw new ArgumentNullException(nameof(guaranty));
        if (guaranty.ParentId == null)
        {
            var childGuaranty = await GetChildGuarantiesByParentIdAsync(guaranty.Id);
            foreach (var item in childGuaranty)
            {
                item.IsDeleted = true;
                await _guarantyRepository.UpdateAsync(childGuaranty);
            }
        }

        guaranty.IsDeleted = true;
        await _guarantyRepository.UpdateAsync(guaranty);


        await ClearCacheAsync();
        return new Tuple<bool, string>(true, "Admin.Configuration.Guaranties.Deleted");
    }

    public async Task<IList<Guaranty>> GetChildGuarantiesByParentIdAsync(int parentId)
    {
        return await _guarantyRepository.GetAllAsync(query =>
        {
            return from ea in query
                   where ea.ParentId == parentId && ea.ParentId != null
                   && !ea.IsDeleted
                   orderby ea.DisplayOrder, ea.ParentId
                   select ea;
        });
    }

    public async Task<IList<Guaranty>> GetChildGuarantiesAsync()
    {
        return await _guarantyRepository.GetAllAsync(query =>
        {
            return from ea in query
                   where ea.ParentId != null && !ea.IsDeleted
                   orderby ea.DisplayOrder, ea.ParentId
                   select ea;
        });
    }

    public async Task<IList<Guaranty>> GetParentGuarantiesAsync()
    {
        return await _guarantyRepository.GetAllAsync(query =>
        {
            return from ea in query
                   where ea.ParentId == null && !ea.IsDeleted
                   orderby ea.DisplayOrder
                   select ea;
        }, cache => default);
    }

    public async Task<Guaranty> GetGuarantyByIdAsync(int guarantyId)
    {
        return await _guarantyRepository.GetByIdAsync(guarantyId, cache => default);
    }

    public async Task<Guaranty> GetGuarantyByNameAsync(string guarantyName)
    {
        var query = from ga in _guarantyRepository.Table
                    where ga.Name == guarantyName &&
                          ga.IsDeleted == false
                    select ga;
        return await query.AnyAsync() ? query.FirstOrDefault() : new Guaranty();
    }


    public virtual async Task InsertGuarantyAsync(Guaranty guaranty)
    {
        if (guaranty == null)
            throw new ArgumentNullException(nameof(guaranty));

        guaranty.Name = CommonHelper.EnsureNotNull(guaranty.Name);
        guaranty.ParentId = guaranty.ParentId;
        guaranty.LogoId = guaranty.LogoId;
        await ClearCacheAsync();
        await _guarantyRepository.InsertAsync(guaranty);
    }

    public virtual async Task UpdateGuarantyAsync(Guaranty guaranty)
    {
        if (guaranty == null)
            throw new ArgumentNullException(nameof(guaranty));

        var activityLogTypeRecord = from activityLogType in _activityLogTypeRepository.Table
                                    where activityLogType.SystemKeyword.Contains("EditGuaranty")
                                    select activityLogType;

        if (!activityLogTypeRecord.Any())
            activityLogTypeRecord = from activityLogType in _activityLogTypeRepository.Table
                                    where activityLogType.SystemKeyword.Contains("PleaseDefineSystemKeywordForYourLogType")
                                    select activityLogType;

        var activityLogTypeId = activityLogTypeRecord.Select(al => al.Id).FirstOrDefault();
        guaranty.Name = CommonHelper.EnsureNotNull(guaranty.Name);
        guaranty.ParentId = guaranty.ParentId;
        guaranty.LogoId = guaranty.LogoId;
        var customer = await _workContext.GetCurrentCustomerAsync();
        await _guarantyRepository.UpdateAsync(guaranty, true);
        await ClearCacheAsync();
    }

    public virtual async Task ClearCacheAsync()
    {
        await _staticCacheManager.RemoveByPrefixAsync(SiteGeekEntityCacheDefaults<Guaranty>.Prefix);
    }

    public async Task<IPagedList<Guaranty>> SearchGuarantiesAsync(int pageIndex = 0, int pageSize = int.MaxValue,
        string name = "")
    {
        var guarantyQuery = _guarantyRepository.Table;
        guarantyQuery =
            from p in guarantyQuery
            where p.ParentId == null
            && !p.IsDeleted
            orderby p.DisplayOrder
            select p;

        if (!string.IsNullOrEmpty(name))
        {
            guarantyQuery =
                from p in guarantyQuery
                where p.Name.Contains(name)
                orderby p.DisplayOrder
                select p;

            guarantyQuery = guarantyQuery.GroupBy(item => item.Id)
                .SelectMany(x => x.Take(1));
        }

        return await guarantyQuery.ToPagedListAsync(pageIndex, pageSize);
    }

    public async Task<IList<Guaranty>> GetGuarantyByIdsAsync(int[] guarantyIds)
    {
        return await _guarantyRepository.GetByIdsAsync(guarantyIds, cache => default, false);
    }

    public async Task<IList<Guaranty>> GetAllGuaranties()
    {
        return await (from g in _guarantyRepository.Table
                      where !g.IsDeleted
                      orderby g.DisplayOrder, g.ParentId
                      select g).ToListAsync();
    }

}

