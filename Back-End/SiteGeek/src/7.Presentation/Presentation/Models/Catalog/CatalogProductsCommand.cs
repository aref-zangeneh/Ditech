using Framework.UI.Paging;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Models.Catalog
{
    /// <summary>
    /// Represents a model to get the catalog products
    /// </summary>
    public partial record CatalogProductsCommand : BasePageableModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the price ('min-max' format)
        /// </summary>
        public string Price { get; set; }

        /// <summary>
        /// Gets or sets the specification attribute option ids
        /// </summary>
        [FromQuery(Name = "specs")]
        public List<int> SpecificationOptionIds { get; set; }

        /// <summary>
        /// Gets or sets the manufacturer ids
        /// </summary>
        [FromQuery(Name = "ms")]
        public List<int> ManufacturerIds { get; set; }

        /// <summary>
        /// Gets or sets a order by
        /// </summary>
        public int? OrderBy { get; set; }

        /// <summary>
        /// Gets or sets a product sorting
        /// </summary>
        public string ViewMode { get; set; }

        public bool ReturnProductSpecification { get; set; }
        public string Keyword { get; set; }
        #endregion
    }
}
