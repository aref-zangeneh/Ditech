using Framework.Models;

namespace Presentation.Models.Catalog
{
    /// <summary>
    /// Represents a product attribute model
    /// </summary>
    public record ProductAttributeValueModel : BaseSiteGeekModel
    {
        #region Properties

        public string ValueName { get; set; }

        public string ColorHex { get; set; }

        public string AttributeName { get; set; }

        #endregion
    }
}
