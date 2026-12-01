using Domain.Primitives;

namespace Domain.Entities.Media;
public partial class Video : BaseEntity
{
    /// <summary>
    /// Gets or sets the URL of video
    /// </summary>
    public string VideoUrl { get; set; }
}