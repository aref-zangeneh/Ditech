using System.Text.Json;
using Application.Media.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using SharedKernel.Defaults;

namespace Presentation.Infrastructure.Media;

/// <summary>
/// Fallback implementation used when the RoxyFileman integration is not configured.
/// Responds with a consistent error payload so that dependent UI gracefully degrades.
/// </summary>
public sealed class DisabledRoxyFilemanService : IRoxyFilemanService
{
    private const string DisabledMessage = "RoxyFileman is not configured.";

    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<DisabledRoxyFilemanService> _logger;

    public DisabledRoxyFilemanService(
        IHttpContextAccessor httpContextAccessor,
        ILogger<DisabledRoxyFilemanService> logger)
    {
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    private HttpContext? CurrentContext => _httpContextAccessor.HttpContext;

    private Task WriteDisabledResponseAsync(string message = null)
    {
        var context = CurrentContext;
        if (context == null)
            return Task.CompletedTask;

        if (!context.Response.HasStarted)
        {
            context.Response.ContentType = "application/json";
        }

        var payload = JsonSerializer.Serialize(new
        {
            res = "error",
            msg = message ?? DisabledMessage
        });

        return context.Response.WriteAsync(payload);
    }

    #region Configuration

    public Task ConfigureAsync()
    {
        _logger.LogDebug("Skipping RoxyFileman configuration because the integration is disabled.");
        return Task.CompletedTask;
    }

    public string GetConfigurationFilePath() => SiteGeekRoxyFilemanDefaults.ConfigurationFile;

    public Task CreateConfigurationAsync()
    {
        _logger.LogDebug("Skipping RoxyFileman configuration file creation because the integration is disabled.");
        return Task.CompletedTask;
    }

    #endregion

    #region Directories

    public Task CopyDirectoryAsync(string sourcePath, string destinationPath) => WriteDisabledResponseAsync();

    public Task CreateDirectoryAsync(string parentDirectoryPath, string name) => WriteDisabledResponseAsync();

    public Task DeleteDirectoryAsync(string path) => WriteDisabledResponseAsync();

    public Task DownloadDirectoryAsync(string path) => WriteDisabledResponseAsync();

    public Task GetDirectoriesAsync(string type) => WriteDisabledResponseAsync();

    public Task MoveDirectoryAsync(string sourcePath, string destinationPath) => WriteDisabledResponseAsync();

    public Task RenameDirectoryAsync(string sourcePath, string newName) => WriteDisabledResponseAsync();

    #endregion

    #region Files

    public Task CopyFileAsync(string sourcePath, string destinationPath) => WriteDisabledResponseAsync();

    public Task DeleteFileAsync(string path) => WriteDisabledResponseAsync();

    public Task DownloadFileAsync(string path) => WriteDisabledResponseAsync();

    public Task GetFilesAsync(string directoryPath, string type) => WriteDisabledResponseAsync();

    public Task MoveFileAsync(string sourcePath, string destinationPath) => WriteDisabledResponseAsync();

    public Task RenameFileAsync(string sourcePath, string newName) => WriteDisabledResponseAsync();

    public Task UploadFilesAsync(string directoryPath) => WriteDisabledResponseAsync();

    #endregion

    #region Images

    public Task CreateImageThumbnailAsync(string path) => WriteDisabledResponseAsync();

    public Task FlushAllImagesOnDiskAsync(bool removeOriginal = true)
    {
        _logger.LogDebug("Skipping flushing images on disk because the RoxyFileman integration is disabled.");
        return Task.CompletedTask;
    }

    public Task FlushImagesOnDiskAsync(string directoryPath)
    {
        _logger.LogDebug("Skipping flushing images in '{DirectoryPath}' because the RoxyFileman integration is disabled.", directoryPath);
        return Task.CompletedTask;
    }

    #endregion

    #region Others

    public string GetErrorResponse(string message = null)
    {
        return JsonSerializer.Serialize(new
        {
            res = "error",
            msg = message ?? DisabledMessage
        });
    }

    public Task<string> GetLanguageResourceAsync(string key)
    {
        _logger.LogDebug("Requested RoxyFileman resource '{Key}' while the integration is disabled.", key);
        return Task.FromResult(DisabledMessage);
    }

    public bool IsAjaxRequest()
    {
        var context = CurrentContext;
        if (context == null)
            return false;

        if (context.Request?.Headers.TryGetValue("X-Requested-With", out var headerValue) == true)
            return string.Equals(headerValue, "XMLHttpRequest", StringComparison.OrdinalIgnoreCase);

        return false;
    }

    #endregion
}


