using Application.Stores;
using Domain.Interfaces.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using SharedKernel.Defaults;
using SharedKernel.Infrastructure;
using System.Globalization;

namespace Persistence;
public class ProgrammaticInstaller
{
    public static async Task RunAsync(IServiceProvider services)
    {
        var installationService = services.GetRequiredService<IInstallationService>();
        var fileProvider = services.GetRequiredService<ISiteGeekFileProvider>();
        var storeService = services.GetRequiredService<IStoreService>();

        bool storesInstalled = storeService.GetAllStores().Any();

        if (storesInstalled)
            return;

        // 2. Initialize DB provider
        var dataConfig = DataSettingsManager.LoadSettings();
        var provider = DataProviderManager.GetDataProvider(dataConfig?.DataProvider ?? DataProviderType.SqlServer);
        provider.InitializeDatabase();

        // 3. Prepare culture & region
        var cultureInfo = new CultureInfo(SiteGeekCommonDefaults.DefaultLanguageCulture);
        var regionInfo = new RegionInfo(SiteGeekCommonDefaults.DefaultLanguageCulture);

        // 4. Call the core seeding logic
        var languagePackInfo = (DownloadUrl: string.Empty, Progress: 0);
        await installationService.InstallRequiredDataAsync(
            "mehdipourparsa@gmail.com",
            "Arsenal19866",
            languagePackInfo,
            regionInfo,
            cultureInfo
        );

        // 5. Install sample data
        await installationService.InstallSampleDataAsync("mehdipourparsa@gmail.com");
    }
}
