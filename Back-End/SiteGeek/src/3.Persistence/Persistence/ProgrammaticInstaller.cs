using Application.Stores;
using Domain.Interfaces.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using SharedKernel.Configuration;
using SharedKernel.Defaults;
using SharedKernel.Infrastructure;
using SharedKernel.Settings;
using System.Globalization;

namespace Persistence;

public class ProgrammaticInstaller
{
    public static async Task RunAsync(IServiceProvider services)
    {
        var installationService = services.GetRequiredService<IInstallationService>();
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

        // 4. Read admin credentials from environment variables
        var adminEmail = Environment.GetEnvironmentVariable("ADMIN_EMAIL");
        if (string.IsNullOrWhiteSpace(adminEmail))
            adminEmail = "admin@daitech.ir";

        var adminPassword = Environment.GetEnvironmentVariable("ADMIN_PASSWORD");
        if (string.IsNullOrWhiteSpace(adminPassword))
            adminPassword = "Daitech@Admin2026!";

        // 5. Call the core seeding logic
        var languagePackInfo = (DownloadUrl: string.Empty, Progress: 0);
        await installationService.InstallRequiredDataAsync(
            adminEmail,
            adminPassword,
            languagePackInfo,
            regionInfo,
            cultureInfo
        );

        // 6. Optionally install sample data unless disabled
        var installConfig = Singleton<AppSettings>.Instance?.Get<InstallationConfig>();
        if (installConfig == null || !installConfig.DisableSampleData)
        {
            await installationService.InstallSampleDataAsync(adminEmail);
        }
    }
}
