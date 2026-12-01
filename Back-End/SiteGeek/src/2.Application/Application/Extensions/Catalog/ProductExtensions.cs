using Domain.Entities.Catalog;
using Domain.Entities.Catalog.Enums;
using SharedKernel.Extensions.Data;

namespace Application.Extensions.Catalog;

public static class ProductExtensions
{
    /// <summary>
    /// Sorts the elements of a sequence in order according to a product sorting rule
    /// </summary>
    /// <param name="productsQuery">A sequence of products to order</param>
    /// <param name="orderBy">Product sorting rule</param>
    /// <returns>An System.Linq.IOrderedQueryable`1 whose elements are sorted according to a rule.</returns>
    public static IQueryable<Product> OrderBy(this IQueryable<Product> productsQuery, ProductSortingEnum orderBy)
    {
        return orderBy switch
        {
            ProductSortingEnum.PriceAsc => productsQuery.OrderBy(p => p.Price),
            ProductSortingEnum.PriceDesc => productsQuery.OrderByDescending(p => p.Price),
            ProductSortingEnum.CreatedOn => productsQuery.OrderByDescending(p => p.CreatedOnUtc),
            ProductSortingEnum.Position when productsQuery is IOrderedQueryable => productsQuery,
            _ => productsQuery.OrderBy(p => p.DisplayOrder).ThenBy(p => p.Id)
        };
    }

    public static IOrderedQueryable<Product> OrderByQuantity(this IQueryable<Product> productsQuery, ProductSortingEnum orderBy)
    {
        return orderBy switch
        {
            ProductSortingEnum.NameAsc => productsQuery.OrderByDescending(x => x.StockQuantity).ThenByDescending(x => x.Price).ThenBy(x => x.Name),
            ProductSortingEnum.NameDesc => productsQuery.OrderByDescending(x => x.StockQuantity).ThenByDescending(x => x.Price).ThenByDescending(x => x.Name),
            ProductSortingEnum.PriceAsc => productsQuery.OrderByDescending(x => x.StockQuantity).ThenBy(x => x.Price > 0),
            ProductSortingEnum.PriceDesc => productsQuery.OrderByDescending(x => x.StockQuantity).ThenByDescending(x => x.Price > 0),
            ProductSortingEnum.CreatedOn => productsQuery.OrderByDescending(x => x.StockQuantity).ThenByDescending(x => x.Price).ThenByDescending(x => x.CreatedOnUtc),
            _ => productsQuery.OrderByDescending(x => x.StockQuantity)
        };
    }

    public static async Task<IList<Product>> OrderByQuantity(this IList<Product> productsQuery, ProductSortingEnum orderBy)
    {
        return orderBy switch
        {
            ProductSortingEnum.NameAsc => await productsQuery.OrderByDescending(x => x.Name).ToListAsync(),
            ProductSortingEnum.NameDesc => await productsQuery.OrderByDescending(x => x.Name).ToListAsync(),
            ProductSortingEnum.PriceAsc => await productsQuery.PriceAsc(orderBy),// await productsQuery.OrderBy(x => x.Price).ToListAsync(),
            ProductSortingEnum.PriceDesc => await productsQuery.PriceAsc(orderBy),//await productsQuery.OrderByDescending(x => x.Price).ToListAsync(),
            ProductSortingEnum.CreatedOn => await productsQuery.OrderByDescending(x => x.CreatedOnUtc).ToListAsync(),
            _ => await productsQuery.OrderByDescending(x => x.Price > 0 ? 1 + (x.StockQuantity > 0 ? 1 : 0) == 2 : 0 + (x.StockQuantity > 0 ? 1 : 0) == 2).ToListAsync()
        };
    }

    private static IOrderedQueryable<Product> PriceAsc(this IQueryable<Product> productsQuery, ProductSortingEnum productSortingEnum)
    {
        var isZero = productsQuery.Where(x => x.Price == 0 || x.StockQuantity == 0);
        var isNotZero = productsQuery.Where(x => x.Price > 0 && x.StockQuantity > 0);
        if (productSortingEnum == ProductSortingEnum.PriceAsc)
        {
            var ordered = isNotZero.OrderBy(x => x.Price);
            return ordered.Concat(isZero).OrderBy(x => 0);
        }
        else if (productSortingEnum == ProductSortingEnum.PriceDesc)
        {
            var ordered = isNotZero.OrderByDescending(x => x.Price);
            return ordered.Concat(isZero).OrderByDescending(x => 0);
        }
        else
        {
            return productsQuery.OrderBy(x => 0);
        }
    }

    private static async Task<IList<Product>> PriceAsc(this IList<Product> productsQuery, ProductSortingEnum productSortingEnum)
    {
        var isZero = await productsQuery.Where(x => x.Price == 0 || x.StockQuantity == 0).ToListAsync();
        var isNotZero = productsQuery.Where(x => x.Price > 0 && x.StockQuantity > 0);
        if (productSortingEnum == ProductSortingEnum.PriceAsc)
        {
            var ordered = await isNotZero.OrderBy(x => x.Price).ToListAsync();
            ordered.AddRange(isZero);
            return ordered;
        }
        else if (productSortingEnum == ProductSortingEnum.PriceDesc)
        {
            var ordered = await isNotZero.OrderByDescending(x => x.Price).ToListAsync();
            ordered.AddRange(isZero);
            return ordered;
        }
        else
        {
            return await productsQuery.OrderBy(x => 0).ToListAsync();
        }
    }
}