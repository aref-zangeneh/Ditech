using Application.Festivals.Results;
using Domain.Entities.Festival;
using System.Linq.Expressions;

namespace Application.Festivals;

/// <summary>
/// Festival service
/// </summary>
public partial interface IFestivalService
{
    #region Festivals

    /// <summary>
    /// Inserts an Festival
    /// </summary>
    /// <param name="festival">Festival</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task InsertAsync(Domain.Entities.Festival.Festival festival);

    /// <summary>
    /// Updates an Festival
    /// </summary>
    /// <param name="festival">Festival</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task UpdateAsync(Domain.Entities.Festival.Festival festival);

    /// <summary>
    /// Deletes an Festival
    /// </summary>
    /// <param name="festival">Festival</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task<Tuple<bool, string>> DeleteFestivalAsync(Domain.Entities.Festival.Festival festival);

    /// <summary>
    /// Gets all festivals
    /// </summary>
    /// <returns></returns>
    Task<IList<Domain.Entities.Festival.Festival>> GetAllFestivalsAsync();

    /// <summary>
    /// Gets active festivals
    /// </summary>
    /// <param name="showInHomePage"></param>
    /// <returns></returns>
    Task<IList<Domain.Entities.Festival.Festival>> GetActiveFestivalAsync(bool? showInHomePage = false);

    /// <summary>
    /// Gets active festival display on home page
    /// </summary>
    /// <param name="showInHomePage"></param>
    /// <returns></returns>
    Task<IList<Domain.Entities.Festival.Festival>> GetActiveFestivalDisplayedOnHomepageAsync(bool? showInHomePage = false);

    /// <summary>
    /// Gets an Festival by identifier
    /// </summary>
    /// <param name="festivalId">The Festival identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the Festival
    /// </returns>
    Task<Domain.Entities.Festival.Festival> GetFestivalByIdAsync(int festivalId);

    /// <summary>
    /// Gets festival by id displayed on home page 
    /// </summary>
    /// <param name="festivalId"></param>
    /// <returns></returns>
    Task<Domain.Entities.Festival.Festival> GetFestivalByIdDisplayedOnHomepageAsyncAsync(int festivalId);

    /// <summary>
    ///Getes festivals by ids
    /// </summary>
    /// <param name="festivalIds"></param>
    /// <returns></returns>
    Task<IList<Domain.Entities.Festival.Festival>> GetFestivalByIdsAsync(int[] festivalIds);

    /// <summary>
    /// Gest a festival
    /// </summary>
    /// <returns></returns>

    Task<IList<Domain.Entities.Festival.Festival>> GetFestivalsAsync();

    /// <summary>
    /// Clears cache
    /// </summary>
    /// <returns></returns>
    Task ClearCacheAsync();

    #endregion

    #region Festival items

    /// <summary>
    /// Gets product festivals result by product id
    /// </summary>
    /// <param name="productId">Product identifier</param>
    /// <returns></returns>
    Task<IList<ProductFestivalResult>> GetFestivalsByProductIdAsync(int productId);

    /// <summary>
    /// Checks if products belongs to festival
    /// </summary>
    /// <param name="productIds"></param>
    /// <returns></returns>
    Task<bool> IsFestivalProducts(int[] productIds);

    /// <summary>
    /// Checks if combinations belongs to festival
    /// </summary>
    /// <param name="combinationIds">Combination identifier</param>
    /// <returns></returns>
    Task<bool> IsFestivalCombinations(int[] combinationIds);

    /// <summary>
    /// Checks if a FestivalItem is valid
    /// </summary>
    /// <param name="itemId">Festival item identifier</param>
    /// <param name="festivalId">Festival identiifer</param>
    /// <param name="itemName">Festival item name</param>
    /// <returns></returns>
    Task<bool> IsItemValid(int itemId, int festivalId, string itemName);

    /// <summary>
    /// Checks if a list of item ids belongs to a festival
    /// </summary>
    /// <param name="productCombinationIds">List of product combination ids</param>
    /// <returns></returns>
    Task<bool> IsFreeShippingFestivalItems(IList<(string itemName, int itemId)> productCombinationIds);

    /// <summary>
    /// Get FestivalItem by item id
    /// </summary>
    /// <param name="id">Festival identifier</param>
    /// <returns></returns>
    Task<FestivalItem> GetFestivalItemByIdAsync(int id);

    /// <summary>
    /// Get FestivalItems by ids
    /// </summary>
    /// <param name="ids">List of festival ids</param>
    /// <returns></returns>
    Task<IList<FestivalItem>> GetFestivalItemsByIdsAsync(int[] ids);

    /// <summary>
    /// Gets FestivalItems by festival id
    /// </summary>
    /// <param name="festivalId">Festival identifier</param>
    /// <returns></returns>
    Task<IList<FestivalItem>> GetFestivalItemsByFestivalIdAsync(int festivalId);

    /// <summary>
    /// Gets FestivalItems by item ids
    /// </summary>
    /// <param name="itemIds">List of festival item ids</param>
    /// <param name="festivalId">Festival identifier</param>
    /// <returns></returns>
    Task<IList<FestivalItem>> GetFestivalItemsByItemIds(int[] itemIds, int festivalId);

    /// <summary>
    /// Gets a festival item by item id and item name
    /// </summary>
    /// <param name="itemId">Festival item identifier</param>
    /// <param name="itemName">Festival item name</param>
    /// <returns></returns>
    Task<FestivalItem> GetFestivalItemByItemIdAndItemName(int itemId, string itemName);

    /// <summary>
    /// Gets FestivalItem by product Id
    /// </summary>
    /// <param name="productId">Product identifier</param>
    /// <returns></returns>
    Task<FestivalItem> GetFestivalItemByProductId(int productId);

    /// <summary>
    /// Gets active festival item by item name and item id
    /// </summary>
    /// <param name="itemName"></param>
    /// <param name="itemId"></param>
    /// <returns></returns>
    Task<FestivalItem> GetActiveFestivalItemByItemNameAndItemId(string itemName, int itemId);

    /// <summary>
    /// Gets active festival by product or combination
    /// </summary>
    /// <param name="itemId"></param>
    /// <param name="itemName"></param>
    /// <returns></returns>
    Task<Domain.Entities.Festival.Festival> GetActiveFestivalByItemIdAndItemName(string itemName, int itemId);

    /// <summary>
    /// Gets Active festival item by item name and item ids
    /// </summary>
    /// <param name="itemName"></param>
    /// <param name="itemIds"></param>
    /// <returns></returns>
    Task<FestivalItem> GetActiveFestivalItemByItemNameAndItemIds(string itemName, int[] itemIds);

    /// <summary>
    /// Checks if festival item exists in other festival
    /// </summary>
    /// <param name="itemId"></param>
    /// <param name="festivalId"></param>
    /// <returns></returns>
    Task<string> FestivalItemsExistsInOtherFestival(int itemId, int festivalId);

    /// <summary>
    /// Inserts a FestivalItem
    /// </summary>
    /// <param name="festivalItem"></param>
    /// <returns></returns>
    Task InsertFestivalItemAsync(FestivalItem festivalItem);

    /// <summary>
    /// Bulk inserts a list of FestivalItems
    /// </summary>
    /// <param name="festivalItems"></param>
    /// <returns></returns>
    Task InsertBulkFestivalItemsAsync(IList<FestivalItem> festivalItems);

    /// <summary>
    /// Updates a FestivalItem
    /// </summary>
    /// <param name="festivalItem"></param>
    /// <returns></returns>
    Task UpdateFestivalItemAsync(FestivalItem festivalItem);

    /// <summary>
    /// Deletes a FestivalItem
    /// </summary>
    /// <param name="festivalItem"></param>
    /// <returns></returns>
    Task DeleteFestivalItemAsync(FestivalItem festivalItem);

    /// <summary> 
    /// Deletes all FestivalItems with lambda expression
    /// </summary>
    /// <param name="predicate">Predicate</param>
    /// <returns></returns>
    Task DeleteBulkFestivalItemsAsync(Expression<Func<FestivalItem, bool>> predicate);

    /// <summary>
    /// Deletes a list of FestivalItems
    /// </summary>
    /// <param name="festivalItems"></param>
    /// <returns></returns>
    Task DeleteFestivalItemsAsync(IList<FestivalItem> festivalItems);

    /// <summary>
    /// Return a boolean indicating if the product for festival is in the cart
    /// </summary>
    /// <param name="festivalId">Festival identifier</param>
    /// <param name="festivalItemId">Festival item identifier</param>
    /// <returns></returns>
    Task<bool> FestivalItemInCartQuantityValidate(int festivalId, int festivalItemId);

    #endregion
}