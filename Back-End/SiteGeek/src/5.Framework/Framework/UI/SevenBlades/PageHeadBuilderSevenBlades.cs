using Application.Configuration;
using Application.Seo;
using Domain;
using Domain.Interfaces.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Routing;
using SharedKernel.Infrastructure;
using SharedKernel.Settings;
using SharedKernel.Settings.Common;
using SharedKernel.Settings.Seo;

namespace Framework.UI.SevenBlades;

public class PageHeadBuilderSevenBlades : PageHeadBuilder
{
    public PageHeadBuilderSevenBlades(AppSettings appSettings, CommonSettings commonSettings,
        IActionContextAccessor actionContextAccessor, IWebHostEnvironment webHostingEnvironment,
        ISiteGeekFileProvider fileProvider, IStaticCacheManager cacheManager, IUrlHelperFactory urlHelperFactory,
        IUrlRecordService urlRecordService, SeoSettings seoSettings)
        : base(appSettings, commonSettings, actionContextAccessor, fileProvider, cacheManager, urlHelperFactory,
            urlRecordService, webHostingEnvironment, seoSettings)
    {
    }

    public override string GenerateTitle(bool addDefaultTitle)
    {
        var id = EngineContext.Current.Resolve<IStoreContext>().GetCurrentStoreAsync().Result.Id;
        if (EngineContext.Current.Resolve<ISettingService>()
            .GetSettingByKeyAsync("smartseosettings.removedefaulttitle", false, id, true)
            .Result) return base.GenerateTitle(false);
        return base.GenerateTitle(addDefaultTitle);
    }
}
