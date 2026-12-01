using Application.ExportImport.Attributes;
using Application.ExportImport.Help;
using Domain.Entities.Catalog;

namespace Application.ExportImport.Metadatas;

public class ImportProductMetadata
{
    public int EndRow { get; internal set; }

    public PropertyManager<Product> Manager { get; internal set; }

    public IList<PropertyByName<Product>> Properties { get; set; }

    public int CountProductsInFile => ProductsInFile.Count;

    public PropertyManager<ExportProductAttribute> ProductAttributeManager { get; internal set; }

    public PropertyManager<ExportSpecificationAttribute> SpecificationAttributeManager { get; internal set; }

    public int SkuCellNum { get; internal set; }

    public List<string> AllSku { get; set; }

    public List<int> AllProductId { get; set; }

    public List<int> AllCombinationId { get; set; }

    public List<int> ProductsInFile { get; set; }
}