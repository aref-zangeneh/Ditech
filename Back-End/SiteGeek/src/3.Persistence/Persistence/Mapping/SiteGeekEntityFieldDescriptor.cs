using System.Data;

namespace Persistence.Mapping;

public partial class SiteGeekEntityFieldDescriptor
{
    public string Name { get; set; } = string.Empty;
    public bool IsIdentity { get; set; }
    public bool? IsNullable { get; set; }
    public bool IsPrimaryKey { get; set; }
    public bool IsUnique { get; set; }
    public int? Precision { get; set; }
    public int? Size { get; set; }
    public DbType Type { get; set; }
}