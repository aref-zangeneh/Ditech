using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.Settings
{
    /// <summary>
    /// Represents Azure Blob storage configuration model
    /// </summary>
    public partial record AzureBlobConfigModel : BaseSiteGeekModel, IConfigModel
    {
        #region Properties

        [SiteGeekResourceDisplayName("Admin.Configuration.AppSettings.AzureBlob.ConnectionString")]
        public string ConnectionString { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.AppSettings.AzureBlob.ContainerName")]
        public string ContainerName { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.AppSettings.AzureBlob.EndPoint")]
        public string EndPoint { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.AppSettings.AzureBlob.AppendContainerName")]
        public bool AppendContainerName { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.AppSettings.AzureBlob.StoreDataProtectionKeys")]
        public bool StoreDataProtectionKeys { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.AppSettings.AzureBlob.DataProtectionKeysContainerName")]
        public string DataProtectionKeysContainerName { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.AppSettings.AzureBlob.DataProtectionKeysVaultId")]
        public string DataProtectionKeysVaultId { get; set; }

        #endregion
    }
}