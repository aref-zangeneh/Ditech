using Application.Configuration;
using Framework.Themes;
using SharedKernel.Helpers;
using SharedKernel.Infrastructure;

namespace Framework.UI.SevenBlades;

public class ThemeHelper
{
    private static readonly string DefaultThemeName = "DefaultClean";

    internal static IThemeContext ThemeContext => EngineContext.Current.Resolve<IThemeContext>();

    public static async Task<string> GetCurrentDesktopThemeAsync()
    {
        return await ThemeContext.GetWorkingThemeNameAsync();
    }

    public static async Task<string> GetCurrentAdminDesktopThemeAsync(int storeId)
    {
        return await EngineContext.Current.Resolve<ISettingService>()
            .GetSettingByKeyAsync<string>("storeinformationsettings.defaultstoretheme", null, storeId, true);
    }

    public static async Task<string> GetPluginThemeAsync(string pluginFolderName)
    {
        return await GetPluginThemeInternalAsync(pluginFolderName);
    }

    private static async Task<string> GetPluginThemeInternalAsync(string pluginFolderName)
    {
        var defaultFileProvider = CommonHelper.DefaultFileProvider;
        var text = defaultFileProvider.MapPath("~/Plugins/" + pluginFolderName + "/Themes/" +
                                               await ThemeContext.GetWorkingThemeNameAsync());
        if (text != null && System.IO.Directory.Exists(text)) return await ThemeContext.GetWorkingThemeNameAsync();
        return DefaultThemeName;
    }

    public static async Task<string> GetPluginViewPathAsync(string pluginFolderName, string viewPath)
    {
        return await GetPluginViewPathInternalAsync(pluginFolderName, viewPath);
    }

    private static async Task<string> GetPluginViewPathInternalAsync(string pluginFolderName, string view)
    {
        var text = "Themes/" + await ThemeContext.GetWorkingThemeNameAsync();
        var text2 = string.Format(view, text);
        var result = string.Format(view, string.Empty);
        var text3 = CommonHelper.DefaultFileProvider.MapPath("~/Plugins/" + pluginFolderName + "/" + text);
        if (text3 != null && System.IO.Directory.Exists(text3))
        {
            if (File.Exists(CommonHelper.DefaultFileProvider.MapPath(text2))) return text2;
            return result;
        }

        return result;
    }
}
