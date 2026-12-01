using Application.Discounts.Requests;
using Domain.Entities.Catalog;
using Domain.Entities.Customers;
using Domain.Entities.Discounts;
using Domain.Entities.Orders;
using SharedKernel;

namespace Application.Discounts.Interfaces;

/// <summary>
/// CustomerClub service interface
/// </summary>
public partial interface ICustomerClubService
{
    /// <summary>
    /// Gets a CustomerClub by its identifier.
    /// </summary>
    /// <param name="customerClubId">CustomerClub identifier</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the CustomerClub.</returns>
    Task<CustomerClub> GetCustomerClubByIdAsync(int customerClubId);

    /// <summary>
    /// Deletes a CustomerClub record.
    /// </summary>
    /// <param name="customerClub">CustomerClub</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task DeleteCustomerClubByIdAsync(CustomerClub customerClub);

    /// <summary>
    /// Searches CustomerClubs based on filter parameters.
    /// </summary>
    /// <param name="phoneNumber">Customer phone number</param>
    /// <param name="warehouseIds">Warehouse identifiers</param>
    /// <param name="levelIds">Level identifiers</param>
    /// <param name="pagesize">Page size</param>
    /// <param name="pageindex">Page index</param>
    /// <param name="dateFrom">Start date filter</param>
    /// <param name="dateTo">End date filter</param>
    /// <param name="isNotSystem">Exclude system records if true</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the CustomerClubs.</returns>
    Task<IPagedList<CustomerClub>> SearchCustomerClubAsync(
string phoneNumber, int[] warehouseIds, int[] levelIds, int? pagesize = Int32.MaxValue, int? pageindex = 0, DateTime? dateFrom = null, DateTime? dateTo = null, bool isNotSystem = false);

    /// <summary>
    /// Inserts a CustomerClub record.
    /// </summary>
    /// <param name="customerClub">CustomerClub</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task InsertCustomerClubAsync(CustomerClub customerClub);

    /// <summary>
    /// Inserts a CustomerClub item.
    /// </summary>
    /// <param name="customerClubItem">CustomerClub Item</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task InsertCustomerClubItemAsync(CustomerClubItem customerClubItem);

    /// <summary>
    /// Inserts a CustomerClub discount range.
    /// </summary>
    /// <param name="discountRange">Discount Range Model</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task InsertCustomerClubDiscountRange(CustomerClubDiscountRange discountRange);

    /// <summary>
    /// Removes a CustomerClub discount range.
    /// </summary>
    /// <param name="id">Discount range identifier</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task RemoveCustomerClubDiscountRange(int id);

    /// <summary>
    /// Removes a CustomerClub record.
    /// </summary>
    /// <param name="customerClub">CustomerClub</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task RemoveCustomerClub(CustomerClub customerClub);

    /// <summary>
    /// Updates a CustomerClub item.
    /// </summary>
    /// <param name="customerClubItem">CustomerClub Item</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task UpdateCustomerClubItemAsync(CustomerClubItem customerClubItem);

    /// <summary>
    /// Gets all CustomerClub levels.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation. The task result contains all CustomerClub levels.</returns>
    Task<List<CustomerClubLevel>> GetAllCustomerClubLevels();

    /// <summary>
    /// Calculates current level in CustomerClub for a customer.
    /// </summary>
    /// <param name="customerId">Customer identifier</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the CustomerClub level.</returns>
    Task<CustomerClubLevel?> CalculateCustomerClubLevel(int customerId);

    /// <summary>
    /// Calculates discount based on customer's level and requested products.
    /// </summary>
    /// <param name="customerId">Customer identifier</param>
    /// <param name="requestedProducts">List of requested products</param>
    /// <param name="totalValue">Total order value</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the discount value.</returns>
    Task<decimal> CalculateDiscount(int customerId, List<CalculateCustomerClubDiscountRequest> requestedProducts, decimal totalValue);

    /// <summary>
    /// Calculates total points earned by customer.
    /// </summary>
    /// <param name="customerId">Customer identifier</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the points.</returns>
    Task<int> CalculateCustomerClubPoints(int customerId);

    /// <summary>
    /// Calculates received points for a product.
    /// </summary>
    /// <param name="productId">Product identifier</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the points earned.</returns>
    Task<int> CalculateReceivedPoints(int productId);

    /// <summary>
    /// Gets CustomerClub record by customer identifier.
    /// </summary>
    /// <param name="customerId">Customer identifier</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the CustomerClub.</returns>
    Task<CustomerClub> GetCustomerClubByCustomerId(int customerId);

    /// <summary>
    /// Gets CustomerClub items by CustomerClub identifier.
    /// </summary>
    /// <param name="customerClubId">CustomerClub identifier</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the list of CustomerClub items.</returns>
    Task<List<CustomerClubItem>> GetCustomerClubItemsByCustomerClubId(int customerClubId);

    /// <summary>
    /// Gets CustomerClub items by multiple CustomerClub identifiers.
    /// </summary>
    /// <param name="customerClubIds">Array of CustomerClub identifiers</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the list of CustomerClub items.</returns>
    Task<List<CustomerClubItem>> GetCustomerClubItemsByCustomerClubIds(int[] customerClubIds);

    /// <summary>
    /// Gets CustomerClub record by order identifier.
    /// </summary>
    /// <param name="orderId">Order identifier</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the CustomerClub.</returns>
    Task<CustomerClub> GetCustomerClubByOrderId(int orderId);

    /// <summary>
    /// Gets CustomerClub by customer's username (phone number).
    /// </summary>
    /// <param name="customerUsername">Customer username (phone number)</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the CustomerClub.</returns>
    Task<CustomerClub> GetCustomeClubByCustomerUsernameAsync(string customerUsername);

    /// <summary>
    /// Gets discount ranges for a CustomerClub level.
    /// </summary>
    /// <param name="customerClubLevelId">CustomerClub level identifier</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the list of discount ranges.</returns>
    Task<List<CustomerClubDiscountRange>> GetCustomerClubDiscountRangeAsync(int customerClubLevelId);

    /// <summary>
    /// Gets a CustomerClub level by its identifier.
    /// </summary>
    /// <param name="customerClubLevelId">CustomerClub level identifier</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the CustomerClub level.</returns>
    Task<CustomerClubLevel> GetCustomerClubLevelByIdAsync(int customerClubLevelId);

    /// <summary>
    /// Updates a CustomerClub level.
    /// </summary>
    /// <param name="customerClubLevel">CustomerClub level</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task UpdateCustomerClubLevelAsync(CustomerClubLevel customerClubLevel);

    /// <summary>
    /// Adds a system record to CustomerClub for a customer.
    /// </summary>
    /// <param name="targetCustomer">Target customer</param>
    /// <param name="needPoints">Needed points</param>
    /// <returns>A task that represents the asynchronous operation. The task result indicates success.</returns>
    Task<bool> AddCustomerclubSystemRecord(Customer targetCustomer, int needPoints);

    /// <summary>
    /// Gets all CustomerClub records.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation. The task result contains the list of CustomerClubs.</returns>
    Task<IList<CustomerClub>> GetAllCustomerClubRecordsAsync();

    /// <summary>
    /// Gets all real (non-system) CustomerClub records.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation. The task result contains the list of CustomerClubs.</returns>
    Task<IList<CustomerClub>> GetAllRealCustomerClubRecordsAsync();

    /// <summary>
    /// Gets all CustomerClubs of a customer that are not system-generated.
    /// </summary>
    /// <param name="customerId">Customer identifier</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the list of CustomerClubs.</returns>
    Task<IList<CustomerClub>> GetCustomerClubsByCustomerIdAsync(int customerId);

    /// <summary>
    /// Gets CustomerClub records made today manually or system with points.
    /// </summary>
    /// <param name="dateTo">End date filter</param>
    /// <param name="dateFrom">Start date filter</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains today's CustomerClubs.</returns>
    Task<IList<CustomerClub>> GetTodayCustomerClubsAsync(DateTime? dateTo, DateTime? dateFrom);

    /// <summary>
    /// Decreases CustomerClub points when an order item is deleted.
    /// </summary>
    /// <param name="customer">Customer</param>
    /// <param name="orderItem">Order item</param>
    /// <param name="quantity">Quantity removed</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task DecreaseClubPointsOnOrderItemDeletion(Customer customer, OrderItem orderItem, int quantity = 0);

    /// <summary>
    /// Increases CustomerClub points when an order item is added.
    /// </summary>
    /// <param name="customer">Customer</param>
    /// <param name="product">Product added</param>
    /// <param name="quantity">Quantity added</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task IncreaseClubPointsOnOrderItemAddition(Customer customer, Product product, int quantity = 0);
}
