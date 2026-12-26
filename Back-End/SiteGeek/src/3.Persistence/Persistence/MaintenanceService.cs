using Application.Common.Interfaces;
using SharedKernel.Defaults;
using SharedKernel.Exceptions;
using SharedKernel.Helpers;
using SharedKernel.Infrastructure;

namespace Persistence;
/// <summary>
///  Maintenance service
/// </summary>
public partial class MaintenanceService : IMaintenanceService
{
    #region Fields

    private readonly ISiteGeekFileProvider _fileProvider;

    #endregion

    #region Ctor

    public MaintenanceService(ISiteGeekFileProvider fileProvider)
    {
        _fileProvider = fileProvider;
    }

    #endregion

    #region Utilities

    /// <summary>
    /// Get directory path for backs
    /// </summary>
    /// <param name="ensureFolderCreated">A value indicating whether a directory should be created if it doesn't exist</param>
    /// <returns></returns>
    protected virtual string GetBackupDirectoryPath(bool ensureFolderCreated = true)
    {
        var path = _fileProvider.GetAbsolutePath(SiteGeekCommonDefaults.DbBackupsPath);
        if (ensureFolderCreated)
            _fileProvider.CreateDirectory(path);
        return path;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Gets all backup files
    /// </summary>
    /// <returns>Backup file collection</returns>
    public virtual IList<string> GetAllBackupFiles()
    {
        var path = GetBackupDirectoryPath();

        if (!_fileProvider.DirectoryExists(path))
            throw new SiteGeekException("Backup directory not exists");

        return _fileProvider.GetFiles(path, $"*.{SiteGeekCommonDefaults.DbBackupFileExtension}")
            .OrderByDescending(p => _fileProvider.GetLastWriteTime(p)).ToList();
    }

    /// <summary>
    /// Returns the path to the backup file
    /// </summary>
    /// <param name="backupFileName">The name of the backup file</param>
    /// <returns>The path to the backup file</returns>
    public virtual string GetBackupPath(string backupFileName)
    {
        if (string.IsNullOrWhiteSpace(backupFileName))
            throw new SiteGeekException("نام فایل پشتیبان نامعتبر است.");

        var safeName = Path.GetFileName(backupFileName.Trim());
        if (string.IsNullOrWhiteSpace(safeName) ||
            safeName != backupFileName.Trim() ||
            safeName.Contains("..") ||
            safeName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            throw new SiteGeekException("نام فایل پشتیبان مجاز نیست.");

        var backupDir = Path.GetFullPath(GetBackupDirectoryPath());
        var fullPath = Path.GetFullPath(_fileProvider.Combine(backupDir, safeName));
        if (!fullPath.StartsWith(backupDir.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            throw new SiteGeekException("مسیر فایل پشتیبان خارج از پوشه مجاز است.");

        return fullPath;
    }

    /// <summary>
    /// Creates a path to a new database backup file
    /// </summary>
    /// <returns>Path to a new database backup file</returns>
    public virtual string CreateNewBackupFilePath()
    {
        return _fileProvider.Combine(GetBackupDirectoryPath(), $"database_{DateTime.Now:yyyy-MM-dd-HH-mm-ss}_{CommonHelper.GenerateRandomDigitCode(10)}.{SiteGeekCommonDefaults.DbBackupFileExtension}");
    }

    #endregion
}
