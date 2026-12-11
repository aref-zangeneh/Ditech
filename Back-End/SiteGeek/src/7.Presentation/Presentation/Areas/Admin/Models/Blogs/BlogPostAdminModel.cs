namespace Presentation.Areas.Admin.Models.Blogs;

public class BlogPostAdminModel
{
    public int Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string SystemName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string CoverImageUrl { get; set; } = "/images/blog1.png";
    public string Excerpt { get; set; } = string.Empty;
    public string Tags { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public string MetaTitle { get; set; } = string.Empty;
    public int DisplayOrder { get; set; } = 1;
    public bool FeaturedOnHomepage { get; set; } = true;
    public bool Published { get; set; } = true;
}

public class BlogPostAdminListModel
{
    public string SearchQuery { get; set; } = string.Empty;
    public List<BlogPostAdminModel> Posts { get; set; } = new();
}
