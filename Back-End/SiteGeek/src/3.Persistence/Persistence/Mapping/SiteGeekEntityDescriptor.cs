namespace Persistence.Mapping;

public partial class SiteGeekEntityDescriptor
{
    public string EntityName { get; set; } = string.Empty;
    public string SchemaName { get; set; } = string.Empty;
    public ICollection<SiteGeekEntityFieldDescriptor> Fields { get; set; } = new List<SiteGeekEntityFieldDescriptor>();
}