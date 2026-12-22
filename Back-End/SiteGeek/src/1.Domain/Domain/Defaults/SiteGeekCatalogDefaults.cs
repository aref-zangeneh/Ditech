using Domain.Entities.Catalog;
using SharedKernel.Caching;

namespace Domain.Defaults;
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
    public static decimal DefaultPriceRangeTo => 10000;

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

    #region Categories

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
    /// <remarks>
    /// {0} : parent category ID
    /// {1} : show hidden records?
    /// {2} : current customer ID
    /// {3} : store ID
    /// </remarks>
    public static CacheKey CategoriesByParentCategoryCacheKey => new CacheKey("SiteGeek.category.byparent.{0}-{1}-{2}-{3}", CategoriesByParentCategoryPrefix);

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
    public static CacheKey CategoriesChildIdsCacheKey => new CacheKey("SiteGeek.category.childids.{0}-{1}-{2}-{3}", CategoriesChildIdsPrefix);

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
    public static CacheKey CategoriesHomepageCacheKey => new CacheKey("SiteGeek.category.homepage.", CategoriesHomepagePrefix);

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : current store ID
    /// {1} : roles of the current user
    /// </remarks>
    public static CacheKey CategoriesHomepageWithoutHiddenCacheKey => new CacheKey("SiteGeek.category.homepage.withouthidden-{0}-{1}", CategoriesHomepagePrefix);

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
    /// </remarks>
    public static CacheKey CategoryBreadcrumbCacheKey => new CacheKey("SiteGeek.category.breadcrumb.{0}-{1}-{2}-{3}", CategoryBreadcrumbPrefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    public static string CategoryBreadcrumbPrefix => "SiteGeek.category.breadcrumb.";

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : current store ID
    /// {1} : roles of the current user
    /// {2} : show hidden records?
    /// </remarks>
    public static CacheKey CategoriesAllCacheKey => new CacheKey("SiteGeek.category.all.{0}-{1}-{2}", SiteGeekEntityCacheDefaults<Category>.AllPrefix);

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : product ID
    /// {1} : show hidden records?
    /// {2} : current customer ID
    /// {3} : store ID
    /// </remarks>
    public static CacheKey ProductCategoriesByProductCacheKey => new CacheKey("SiteGeek.productcategory.byproduct.{0}-{1}-{2}-{3}", ProductCategoriesByProductPrefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    public static string ProductCategoriesByProductPrefix => "SiteGeek.productcategory.byproduct.{0}";

    /// <summary>
    /// Key for caching
    /// </summary>
    /// <remarks>
    /// {0} : customer roles ID hash
    /// {1} : current store ID
    /// {2} : categories ID hash
    /// </remarks>
    public static CacheKey CategoryProductsNumberCacheKey => new CacheKey("SiteGeek.productcategory.products.number.{0}-{1}-{2}", CategoryProductsNumberPrefix);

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
    /// {2} : current customer ID
    /// {3} : store ID
    /// </remarks>
    public static CacheKey ProductManufacturersByProductCacheKey => new CacheKey("SiteGeek.productmanufacturer.byproduct.{0}-{1}-{2}-{3}", ProductManufacturersByProductPrefix);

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
    /// </remarks>
    public static CacheKey ManufacturersByCategoryCacheKey => new CacheKey("SiteGeek.manufacturer.bycategory.{0}", ManufacturersByCategoryPrefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    public static string ManufacturersByCategoryPrefix => "SiteGeek.manufacturer.bycategory.";

    #endregion

    #region Products

    /// <summary>
    /// Key for "related" product displayed on the product details page
    /// </summary>
    /// <remarks>
    /// {0} : current product id
    /// {1} : show hidden records?
    /// </remarks>
    public static CacheKey RelatedProductsCacheKey => new CacheKey("SiteGeek.relatedproduct.byproduct.{0}-{1}", RelatedProductsPrefix);


    public static CacheKey SearchProductBySearchTermCacheKey => new CacheKey("SiteGeek.searchproduct.bysearchterm.{0}", SearchTerm);


    /// <summary>
    /// Gets a key for caching gift products by product identifier
    /// </summary>
    public static CacheKey GiftProductsCacheKey => new CacheKey("SiteGeek.giftproduct.byproduct.{0}-{1}", GiftProductsPrefix);

    /// <summary>
    /// 
    /// </summary>
    public static CacheKey FestivalProductsCacheKey => new CacheKey("SiteGeek.festivalproduct.byproduct.{0}-{1}", FestivalProductsPrefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    /// <remarks>
    /// {0} : product ID
    /// </remarks>
    public static string RelatedProductsPrefix => "SiteGeek.relatedproduct.byproduct.{0}";
    public static string SearchTerm => "SiteGeek.searchterm.{0}";


    /// <summary>
    ///
    /// </summary>
    public static string GiftProductsPrefix => "SiteGeek.giftproduct.byproduct.{0}";

    /// <summary>
    ///
    /// </summary>
    public static string FestivalProductsPrefix => "SiteGeek.festivalproduct.byproduct.{0}";

    /// <summary>
    /// Key for "related" product identifiers displayed on the product details page
    /// </summary>
    /// <remarks>
    /// {0} : current product id
    /// </remarks>
    public static CacheKey TierPricesByProductCacheKey => new CacheKey("SiteGeek.tierprice.byproduct.{0}");

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    public static CacheKey ProductsHomepageCacheKey => new CacheKey("SiteGeek.product.homepage.");

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    public static CacheKey ProductsCategoryHomepageCustomCacheKey => new CacheKey("SiteGeek.product.category.homepage.{0}");
    public static string ProductsCategoryHomepageCustomCachePrefix => "SiteGeek.product.category.homepage.{0}";

    /// <summary>
    /// Key for caching identifiers of category featured products
    /// </summary>
    /// <remarks>
    /// {0} : category id
    /// {1} : customer role Ids
    /// {2} : current store ID
    /// </remarks>
    public static CacheKey CategoryFeaturedProductsIdsKey => new CacheKey("SiteGeek.product.featured.bycategory.{0}-{1}-{2}", CategoryFeaturedProductsIdsPrefix, FeaturedProductIdsPrefix);
    public static string CategoryFeaturedProductsIdsPrefix => "SiteGeek.product.featured.bycategory.{0}";

    /// <summary>
    /// Key for caching of a value indicating whether a manufacturer has featured products
    /// </summary>
    /// <remarks>
    /// {0} : manufacturer id
    /// {1} : customer role Ids
    /// {2} : current store ID
    /// </remarks>
    public static CacheKey ManufacturerFeaturedProductIdsKey => new CacheKey("SiteGeek.product.featured.bymanufacturer.{0}-{1}-{2}", ManufacturerFeaturedProductIdsPrefix, FeaturedProductIdsPrefix);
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
    public static CacheKey ProductPriceCacheKey => new CacheKey("SiteGeek.totals.productprice.{0}-{1}-{2}-{3}-{4}-{5}-{6}", ProductPricePrefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    /// <remarks>
    /// {0} : product id
    /// </remarks>
    public static string ProductPricePrefix => "SiteGeek.totals.productprice.{0}";

    #endregion

    #region Product attributes

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : product ID
    /// </remarks>
    public static CacheKey ProductAttributeMappingsByProductCacheKey => new CacheKey("SiteGeek.productattributemapping.byproduct.{0}");

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : product attribute mapping ID
    /// </remarks>
    public static CacheKey ProductAttributeValuesByAttributeCacheKey => new CacheKey("SiteGeek.productattributevalue.byattribute.{0}");

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : product ID
    /// </remarks>
    public static CacheKey ProductAttributeCombinationsByProductCacheKey => new CacheKey("SiteGeek.productattributecombination.byproduct.{0}");

    /// <summary>
    /// 
    /// </summary>
    public static CacheKey ProductAttributeCombinationsByProductDistinctedByGaCacheKey => new CacheKey("SiteGeek.productattributecombination.byproduct.distinctedbyga.{0}");

    /// <summary>
    /// 
    /// </summary>
    public static string UrlRedirectPrefix => "SiteGeek.UrlRedirect.";

    /// <summary>
    /// 
    /// </summary>
    public static CacheKey UrlRedirectCacheKey => new CacheKey("SiteGeek.urlredirect.{0}", UrlRedirectPrefix);

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : Product attribute ID
    /// </remarks>
    public static CacheKey PredefinedProductAttributeValuesByAttributeCacheKey => new CacheKey("SiteGeek.predefinedproductattributevalue.byattribute.{0}");

    #endregion

    #region Product tags

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : store ID
    /// {1} : hash of list of customer roles IDs
    /// {2} : show hidden records?
    /// </remarks>
    public static CacheKey ProductTagCountCacheKey => new CacheKey("SiteGeek.producttag.count.{0}-{1}-{2}", SiteGeekEntityCacheDefaults<ProductTag>.Prefix);

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : product ID
    /// </remarks>
    public static CacheKey ProductTagsByProductCacheKey => new CacheKey("SiteGeek.producttag.byproduct.{0}", SiteGeekEntityCacheDefaults<ProductTag>.Prefix);

    #endregion

    #region Review type

    /// <summary>
    /// Key for caching product review and review type mapping
    /// </summary>
    /// <remarks>
    /// {0} : product review ID
    /// </remarks>
    public static CacheKey ProductReviewTypeMappingByReviewTypeCacheKey => new CacheKey("SiteGeek.productreviewreviewtypemapping.byreviewtype.{0}");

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
    public static CacheKey ProductSpecificationAttributeByProductCacheKey => new CacheKey("SiteGeek.productspecificationattribute.byproduct.{0}-{1}-{2}-{3}-{4}", ProductSpecificationAttributeByProductPrefix, ProductSpecificationAttributeAllByProductPrefix);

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
    public static CacheKey SpecificationAttributesWithOptionsCacheKey => new CacheKey("SiteGeek.specificationattribute.withoptions.{0}", SpecificationAttributesWithOptionsPrefix);

    /// <summary>
    /// 
    /// </summary>
    public static string SpecificationAttributesWithOptionsPrefix => "SiteGeek.specificationattribute.withoptions.";

    /// <summary>
    /// Key for specification attributes caching
    /// </summary>
    /// <remarks>
    /// {0} : specification attribute ID
    /// </remarks>
    public static CacheKey SpecificationAttributeOptionsCacheKey => new CacheKey("SiteGeek.specificationattributeoption.byattribute.{0}");

    /// <summary>
    /// Key for specification attribute options by category ID caching
    /// </summary>
    /// <remarks>
    /// {0} : category ID
    /// </remarks>
    public static CacheKey SpecificationAttributeOptionsByCategoryCacheKey => new CacheKey("SiteGeek.specificationattributeoption.bycategory.{0}", FilterableSpecificationAttributeOptionsPrefix);

    /// <summary>
    /// Key for specification attribute options by manufacturer ID caching
    /// </summary>
    /// <remarks>
    /// {0} : manufacturer ID
    /// </remarks>
    public static CacheKey SpecificationAttributeOptionsByManufacturerCacheKey => new CacheKey("SiteGeek.specificationattributeoption.bymanufacturer.{0}", FilterableSpecificationAttributeOptionsPrefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    public static string FilterableSpecificationAttributeOptionsPrefix => "SiteGeek.filterablespecificationattributeoptions";

    /// <summary>
    /// Gets a key for specification attribute groups caching by product id
    /// </summary>
    /// <remarks>
    /// {0} : product ID
    /// </remarks>
    public static CacheKey SpecificationAttributeGroupByProductCacheKey => new CacheKey("SiteGeek.specificationattributegroup.byproduct.{0}", SpecificationAttributeGroupByProductPrefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    public static string SpecificationAttributeGroupByProductPrefix => "SiteGeek.specificationattributegroup.byproduct.";

    #endregion
}
