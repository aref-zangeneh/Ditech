using Framework.Models;

namespace Presentation.Models.Guaranties
{
    public partial record GuarantySearchModel : BaseSearchModel
    {
        public int ParentId { get; set; }
    }
}
