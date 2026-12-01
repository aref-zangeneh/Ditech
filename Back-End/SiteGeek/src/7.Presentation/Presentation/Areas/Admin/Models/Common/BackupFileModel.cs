using Framework.Models;

namespace Presentation.Areas.Admin.Models.Common
{
    /// <summary>
    /// Represents a backup file model
    /// </summary>
    public partial record BackupFileModel : BaseSiteGeekModel
    {
        #region Properties

        public string Name { get; set; }

        public string Length { get; set; }

        public string Link { get; set; }

        #endregion
    }
}