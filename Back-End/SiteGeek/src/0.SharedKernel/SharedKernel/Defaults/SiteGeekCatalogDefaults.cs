using SharedKernel.Caching;

namespace SharedKernel.Defaults;

/// <summary>
/// Represents default values related to catalog services
/// </summary>
public static partial class SiteGeekCatalogDefaults
{
    #region Common

    /// <summary>
    /// Gets a default price range 'from'
    /// </summary>
    public static decimal DefaultPriceRangeFrom => 0;

    /// <summary>
    /// Gets a default price range 'to'
    /// </summary>
    public static decimal DefaultPriceRangeTo => 1000000;

    #endregion

    #region Products

    /// <summary>
    /// Gets a template of product name on copying
    /// </summary>
    /// <remarks>
    /// {0} : product name
    /// </remarks>
    public static string ProductCopyNameTemplate => "Copy of {0}";

    /// <summary>
    /// Gets default prefix for product
    /// </summary>
    public static string ProductAttributePrefix => "product_attribute_";

    #endregion

    #region Caching defaults

    #region Categories

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : parent category ID
    /// {1} : show hidden records?
    /// {2} : roles of the current user
    /// {3} : store ID
    /// </remarks>
    public static CacheKey CategoriesByParentCategoryCacheKey => new("SiteGeek.category.byparent.{0}-{1}-{2}-{3}", CategoriesByParentCategoryPrefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    /// <remarks>
    /// {0} : parent category ID
    /// </remarks>
    public static string CategoriesByParentCategoryPrefix => "SiteGeek.category.byparent.{0}";

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : parent category id
    /// {1} : roles of the current user
    /// {2} : current store ID
    /// {3} : show hidden records?
    /// </remarks>
    public static CacheKey CategoriesChildIdsCacheKey => new("SiteGeek.category.childids.{0}-{1}-{2}-{3}", CategoriesChildIdsPrefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    /// <remarks>
    /// {0} : parent category ID
    /// </remarks>
    public static string CategoriesChildIdsPrefix => "SiteGeek.category.childids.{0}";

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : current store ID
    /// {1} : show hidden records?
    /// </remarks>
    public static CacheKey ChildCategoryIdLookupCacheKey => new("SiteGeek.childcategoryidlookup.bystore.{0}-{1}", ChildCategoryIdLookupPrefix, ChildCategoryIdLookupByStorePrefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    public static string ChildCategoryIdLookupPrefix => "SiteGeek.childcategoryidlookup.";

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    public static string ChildCategoryIdLookupByStorePrefix => "SiteGeek.childcategoryidlookup.bystore.{0}";

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    public static CacheKey CategoriesHomepageCacheKey => new("SiteGeek.category.homepage.", CategoriesHomepagePrefix);

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : current store ID
    /// {1} : roles of the current user
    /// </remarks>
    public static CacheKey CategoriesHomepageWithoutHiddenCacheKey => new("SiteGeek.category.homepage.withouthidden-{0}-{1}", CategoriesHomepagePrefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    public static string CategoriesHomepagePrefix => "SiteGeek.category.homepage.";

    /// <summary>
    /// Key for caching of category breadcrumb
    /// </summary>
    /// <remarks>
    /// {0} : category id
    /// {1} : roles of the current user
    /// {2} : current store ID
    /// {3} : language ID
    /// {4} : show hidden records?
    /// </remarks>
    public static CacheKey CategoryBreadcrumbCacheKey => new("SiteGeek.category.breadcrumb.{0}-{1}-{2}-{3}-{4}", CategoryBreadcrumbPrefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    public static string CategoryBreadcrumbPrefix => "SiteGeek.category.breadcrumb.";


    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : product ID
    /// {1} : show hidden records?
    /// {2} : roles of the current user
    /// {3} : store ID
    /// </remarks>
    public static CacheKey ProductCategoriesByProductCacheKey => new("SiteGeek.productcategory.byproduct.{0}-{1}-{2}-{3}", ProductCategoriesByProductPrefix, ProductCategoriesByProductWithoutIdPrefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    public static string ProductCategoriesByProductPrefix => "SiteGeek.productcategory.byproduct.{0}";

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    public static string ProductCategoriesByProductWithoutIdPrefix => "SiteGeek.productcategory.byproduct.";

    /// <summary>
    /// Key for caching
    /// </summary>
    /// <remarks>
    /// {0} : customer roles ID hash
    /// {1} : current store ID
    /// {2} : categories ID hash
    /// </remarks>
    public static CacheKey CategoryProductsNumberCacheKey => new("SiteGeek.productcategory.products.number.{0}-{1}-{2}", CategoryProductsNumberPrefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    public static string CategoryProductsNumberPrefix => "SiteGeek.productcategory.products.number.";

    #endregion

    #region Manufacturers

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : product ID
    /// {1} : show hidden records?
    /// {2} : roles of the current user
    /// {3} : store ID
    /// </remarks>
    public static CacheKey ProductManufacturersByProductCacheKey => new("SiteGeek.productmanufacturer.byproduct.{0}-{1}-{2}-{3}", ProductManufacturersPrefix, ProductManufacturersByProductPrefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    public static string ProductManufacturersPrefix => "SiteGeek.productmanufacturer.";

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    /// <remarks>
    /// {0} : product ID
    /// </remarks>
    public static string ProductManufacturersByProductPrefix => "SiteGeek.productmanufacturer.byproduct.{0}";

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : category ID
    /// {1} : store ID
    /// {2} : customer role Ids
    /// </remarks>
    public static CacheKey ManufacturersByCategoryCacheKey => new("SiteGeek.manufacturer.bycategory.{0}.{1}.{2}", ManufacturersByCategoryWithIdPrefix, ManufacturersByCategoryPrefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    public static string ManufacturersByCategoryPrefix => "SiteGeek.manufacturer.bycategory.";

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    public static string ManufacturersByCategoryWithIdPrefix => "SiteGeek.manufacturer.bycategory.{0}.";

    #endregion

    #region Products

    /// <summary>
    /// Key for "related" product displayed on the product details page
    /// </summary>
    /// <remarks>
    /// {0} : current product id
    /// {1} : show hidden records?
    /// </remarks>
    public static CacheKey RelatedProductsCacheKey => new("SiteGeek.relatedproduct.byproduct.{0}-{1}", RelatedProductsPrefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    /// <remarks>
    /// {0} : product ID
    /// </remarks>
    public static string RelatedProductsPrefix => "SiteGeek.relatedproduct.byproduct.{0}";

    /// <summary>
    /// Key for "related" product identifiers displayed on the product details page
    /// </summary>
    /// <remarks>
    /// {0} : current product id
    /// </remarks>
    public static CacheKey TierPricesByProductCacheKey => new("SiteGeek.tierprice.byproduct.{0}");

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    public static CacheKey ProductsHomepageCacheKey => new("SiteGeek.product.homepage.");

    /// <summary>
    /// Key for caching identifiers of category featured products
    /// </summary>
    /// <remarks>
    /// {0} : category id
    /// {1} : customer role Ids
    /// {2} : current store ID
    /// </remarks>
    public static CacheKey CategoryFeaturedProductsIdsKey => new("SiteGeek.product.featured.bycategory.{0}-{1}-{2}", CategoryFeaturedProductsIdsPrefix, FeaturedProductIdsPrefix);
    public static string CategoryFeaturedProductsIdsPrefix => "SiteGeek.product.featured.bycategory.{0}";

    /// <summary>
    /// Key for caching of a value indicating whether a manufacturer has featured products
    /// </summary>
    /// <remarks>
    /// {0} : manufacturer id
    /// {1} : customer role Ids
    /// {2} : current store ID
    /// </remarks>
    public static CacheKey ManufacturerFeaturedProductIdsKey => new("SiteGeek.product.featured.bymanufacturer.{0}-{1}-{2}", ManufacturerFeaturedProductIdsPrefix, FeaturedProductIdsPrefix);
    public static string ManufacturerFeaturedProductIdsPrefix => "SiteGeek.product.featured.bymanufacturer.{0}";

    public static string FeaturedProductIdsPrefix => "SiteGeek.product.featured.";

    /// <summary>
    /// Gets a key for product prices
    /// </summary>
    /// <remarks>
    /// {0} : product id
    /// {1} : overridden product price
    /// {2} : additional charge
    /// {3} : include discounts (true, false)
    /// {4} : quantity
    /// {5} : roles of the current user
    /// {6} : current store ID
    /// </remarks>
    public static CacheKey ProductPriceCacheKey => new("SiteGeek.totals.productprice.{0}-{1}-{2}-{3}-{4}-{5}-{6}", ProductPricePrefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    /// <remarks>
    /// {0} : product id
    /// </remarks>
    public static string ProductPricePrefix => "SiteGeek.totals.productprice.{0}";

    /// <summary>
    /// Gets a key for product multiple prices
    /// </summary>
    /// <remarks>
    /// {0} : product id
    /// {1} : customer role ids
    /// {2} : store id
    /// </remarks>
    public static CacheKey ProductMultiplePriceCacheKey => new("SiteGeek.totals.productprice.multiple.{0}-{1}-{2}", ProductMultiplePricePrefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    /// <remarks>
    /// {0} : product id
    /// </remarks>
    public static string ProductMultiplePricePrefix => "SiteGeek.totals.productprice.multiple.{0}";

    #endregion

    #region Product attributes

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : product ID
    /// </remarks>
    public static CacheKey ProductAttributeMappingsByProductCacheKey => new("SiteGeek.productattributemapping.byproduct.{0}", ProductAttributeMappingsByProductPrefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    /// <remarks>
    /// </remarks>
    public static string ProductAttributeMappingsByProductPrefix => new("SiteGeek.productattributemapping.byproduct.");

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : product attribute mapping ID
    /// </remarks>
    public static CacheKey ProductAttributeValuesByAttributeCacheKey => new("SiteGeek.productattributevalue.byattribute.{0}");

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : product ID
    /// </remarks>
    public static CacheKey ProductAttributeCombinationsByProductCacheKey => new("SiteGeek.productattributecombination.byproduct.{0}");

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : Product attribute ID
    /// </remarks>
    public static CacheKey PredefinedProductAttributeValuesByAttributeCacheKey => new("SiteGeek.predefinedproductattributevalue.byattribute.{0}");

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : combination ID
    /// </remarks>
    public static CacheKey ProductAttributeCombinationPicturesByCombinationCacheKey => new("SiteGeek.productattributecombinationpicture.bycombination.{0}");

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : value ID
    /// </remarks>
    public static CacheKey ProductAttributeValuePicturesByValueCacheKey => new("SiteGeek.productattributevaluepicture.byvalue.{0}");

    #endregion

    #region Review type

    /// <summary>
    /// Key for caching product review and review type mapping
    /// </summary>
    /// <remarks>
    /// {0} : product review ID
    /// </remarks>
    public static CacheKey ProductReviewTypeMappingByReviewTypeCacheKey => new("SiteGeek.productreviewreviewtypemapping.byreviewtype.{0}");

    #endregion

    #region Specification attributes

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : product ID
    /// {1} : specification attribute option ID
    /// {2} : allow filtering
    /// {3} : show on product page
    /// {4} : specification attribute group ID
    /// </remarks>
    public static CacheKey ProductSpecificationAttributeByProductCacheKey => new("SiteGeek.productspecificationattribute.byproduct.{0}-{1}-{2}-{3}-{4}", ProductSpecificationAttributeByProductPrefix, ProductSpecificationAttributeAllByProductPrefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    /// <remarks>
    /// {0} : product ID
    /// </remarks>
    public static string ProductSpecificationAttributeByProductPrefix => "SiteGeek.productspecificationattribute.byproduct.{0}";

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    /// <remarks>
    /// {1} (not 0, see the <ref>ProductSpecificationAttributeAllByProductIdCacheKey</ref>) :specification attribute option ID
    /// </remarks>
    public static string ProductSpecificationAttributeAllByProductPrefix => "SiteGeek.productspecificationattribute.byproduct.";

    /// <summary>
    /// Key for specification attributes caching (product details page)
    /// </summary>
    public static CacheKey SpecificationAttributesWithOptionsCacheKey => new("SiteGeek.specificationattribute.withoptions.");

    /// <summary>
    /// Key for specification attributes caching
    /// </summary>
    /// <remarks>
    /// {0} : specification attribute ID
    /// </remarks>
    public static CacheKey SpecificationAttributeOptionsCacheKey => new("SiteGeek.specificationattributeoption.byattribute.{0}");

    /// <summary>
    /// Key for specification attribute options by category ID caching
    /// </summary>
    /// <remarks>
    /// {0} : category ID
    /// </remarks>
    public static CacheKey SpecificationAttributeOptionsByCategoryCacheKey => new("SiteGeek.specificationattributeoption.bycategory.{0}", FilterableSpecificationAttributeOptionsPrefix);

    /// <summary>
    /// Key for specification attribute options by manufacturer ID caching
    /// </summary>
    /// <remarks>
    /// {0} : manufacturer ID
    /// </remarks>
    public static CacheKey SpecificationAttributeOptionsByManufacturerCacheKey => new("SiteGeek.specificationattributeoption.bymanufacturer.{0}", FilterableSpecificationAttributeOptionsPrefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    public static string FilterableSpecificationAttributeOptionsPrefix => "SiteGeek.specificationattributeoption";

    /// <summary>
    /// Gets a key for specification attribute groups caching by product id
    /// </summary>
    /// <remarks>
    /// {0} : product ID
    /// </remarks>
    public static CacheKey SpecificationAttributeGroupByProductCacheKey => new("SiteGeek.specificationattributegroup.byproduct.{0}", SpecificationAttributeGroupByProductPrefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    public static string SpecificationAttributeGroupByProductPrefix => "SiteGeek.specificationattributegroup.byproduct.";

    #endregion

    #endregion
}