using Application.Common.Interfaces;
using Application.Configuration;
using Application.Customers.Interfaces;
using Application.Html;
using Application.Localization.Interfaces;
using Domain;
using Domain.Defaults;
using Domain.Entities.Catalog;
using Domain.Entities.Common;
using Domain.Entities.Customers;
using Domain.Entities.Orders;
using Domain.Entities.Orders.Enums;
using Domain.Entities.Shipping;
using Domain.Interfaces.Infrastructure;
using Domain.Interfaces.Persistence;
using SharedKernel;
using SharedKernel.Defaults;
using SharedKernel.Enums;
using SharedKernel.Exceptions;
using SharedKernel.Extensions.Data;
using SharedKernel.Helpers;
using SharedKernel.Infrastructure;
using SharedKernel.Settings.Customers;
using SharedKernel.Settings.Orders;
using System.Globalization;
using System.Xml;

namespace Application.Customers;

/// <summary>
/// Customer service
/// </summary>
public partial class CustomerService : ICustomerService
{
    #region Fields

    private readonly CustomerSettings _customerSettings;
    private readonly IGenericAttributeService _genericAttributeService;
    // TODO: ISiteGeekDataProvider Location or its functionality for this class should be revised
    //private readonly ISiteGeekDataProvider _dataProvider;
    private readonly IShortTermCacheManager _shortTermCacheManager;
    private readonly IRepository<Address> _customerAddressRepository;
    private readonly IRepository<Customer> _customerRepository;
    private readonly IRepository<CustomerAddressMapping> _customerAddressMappingRepository;
    private readonly IRepository<CustomerCustomerRoleMapping> _customerCustomerRoleMappingRepository;
    private readonly IRepository<CustomerPassword> _customerPasswordRepository;
    private readonly IRepository<CustomerRole> _customerRoleRepository;
    private readonly IRepository<GenericAttribute> _gaRepository;
    private readonly IRepository<Order> _orderRepository;
    private readonly IRepository<ProductReview> _productReviewRepository;
    private readonly IRepository<ProductReviewHelpfulness> _productReviewHelpfulnessRepository;
    private readonly IRepository<ShoppingCartItem> _shoppingCartRepository;
    private readonly IRepository<CustomerNote> _customerNoteRepository;
    private readonly IRepository<GiftCard> _giftcardRepository;
    private readonly IStaticCacheManager _staticCacheManager;
    private readonly IStoreContext _storeContext;
    private readonly ISettingService _settingService;
    private readonly ShoppingCartSettings _shoppingCartSettings;

    #endregion

    #region Ctor

    public CustomerService(CustomerSettings customerSettings,
        IGenericAttributeService genericAttributeService,
        //ISiteGeekDataProvider dataProvider,
        IShortTermCacheManager shortTermCacheManager,
        IRepository<Address> customerAddressRepository,
        IRepository<Customer> customerRepository,
        IRepository<CustomerAddressMapping> customerAddressMappingRepository,
        IRepository<CustomerCustomerRoleMapping> customerCustomerRoleMappingRepository,
        IRepository<CustomerPassword> customerPasswordRepository,
        IRepository<CustomerRole> customerRoleRepository,
        IRepository<GenericAttribute> gaRepository,
        IRepository<Order> orderRepository,
        IRepository<ProductReview> productReviewRepository,
        IRepository<ProductReviewHelpfulness> productReviewHelpfulnessRepository,
        IRepository<ShoppingCartItem> shoppingCartRepository,
        IRepository<CustomerNote> customerNoteRepository,
        IRepository<GiftCard> giftcardRepository,
        IStaticCacheManager staticCacheManager,
        IStoreContext storeContext,
        ISettingService settingService,
        ShoppingCartSettings shoppingCartSettings)
    {
        _customerSettings = customerSettings;
        _genericAttributeService = genericAttributeService;
        //_dataProvider = dataProvider;
        _shortTermCacheManager = shortTermCacheManager;
        _customerAddressRepository = customerAddressRepository;
        _customerRepository = customerRepository;
        _customerAddressMappingRepository = customerAddressMappingRepository;
        _customerCustomerRoleMappingRepository = customerCustomerRoleMappingRepository;
        _customerPasswordRepository = customerPasswordRepository;
        _customerRoleRepository = customerRoleRepository;
        _gaRepository = gaRepository;
        _orderRepository = orderRepository;
        _productReviewRepository = productReviewRepository;
        _productReviewHelpfulnessRepository = productReviewHelpfulnessRepository;
        _shoppingCartRepository = shoppingCartRepository;
        _customerNoteRepository = customerNoteRepository;
        _giftcardRepository = giftcardRepository;
        _staticCacheManager = staticCacheManager;
        _storeContext = storeContext;
        _settingService = settingService;
        _shoppingCartSettings = shoppingCartSettings;
    }

    #endregion

    #region Methods

    #region Customers

    /// <summary>
    /// Gets all customers
    /// </summary>
    /// <param name="createdFromUtc">Created date from (UTC); null to load all records</param>
    /// <param name="createdToUtc">Created date to (UTC); null to load all records</param>
    /// <param name="affiliateId">Affiliate identifier</param>
    /// <param name="vendorId">Vendor identifier</param>
    /// <param name="customerRoleIds">A list of customer role identifiers to filter by (at least one match); pass null or empty list in order to load all customers; </param>
    /// <param name="email">Email; null to load all customers</param>
    /// <param name="username">Username; null to load all customers</param>
    /// <param name="firstName">First name; null to load all customers</param>
    /// <param name="lastName">Last name; null to load all customers</param>
    /// <param name="dayOfBirth">Day of birth; 0 to load all customers</param>
    /// <param name="monthOfBirth">Month of birth; 0 to load all customers</param>
    /// <param name="company">Company; null to load all customers</param>
    /// <param name="phone">Phone; null to load all customers</param>
    /// <param name="zipPostalCode">Phone; null to load all customers</param>
    /// <param name="ipAddress">IP address; null to load all customers</param>
    /// <param name="pageIndex">Page index</param>
    /// <param name="pageSize">Page size</param>
    /// <param name="getOnlyTotalCount">A value in indicating whether you want to load only total number of records. Set to "true" if you don't want to load data from database</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the customers
    /// </returns>
    public virtual async Task<IPagedList<Customer>> GetAllCustomersAsync(DateTime? createdFromUtc = null, DateTime? createdToUtc = null,
        int affiliateId = 0, int vendorId = 0, int[] customerRoleIds = null,
        string email = null, string username = null, string firstName = null, string lastName = null,
        int dayOfBirth = 0, int monthOfBirth = 0,
        string company = null, string phone = null, string zipPostalCode = null, string ipAddress = null,
        int pageIndex = 0, int pageSize = int.MaxValue, bool getOnlyTotalCount = false,
        bool? legal = null, int stateProvinceId = 0, int cityId = 0, int zoneId = 0)
    {
        var customers = await _customerRepository.GetAllPagedAsync(query =>
        {
            if (createdFromUtc.HasValue)
                query = query.Where(c => createdFromUtc.Value <= c.CreatedOnUtc);
            if (createdToUtc.HasValue)
                query = query.Where(c => createdToUtc.Value >= c.CreatedOnUtc);
            if (affiliateId > 0)
                query = query.Where(c => affiliateId == c.AffiliateId);
            if (vendorId > 0)
                query = query.Where(c => vendorId == c.VendorId);

            query = query.Where(c => !c.Deleted);

            if (customerRoleIds != null && customerRoleIds.Length > 0)
            {
                query = query.Join(_customerCustomerRoleMappingRepository.Table, x => x.Id, y => y.CustomerId,
                        (x, y) => new { Customer = x, Mapping = y })
                    .Where(z => customerRoleIds.Contains(z.Mapping.CustomerRoleId))
                    .Select(z => z.Customer)
                    .Distinct();
            }
            if (!string.IsNullOrWhiteSpace(email))
                query = query.Where(c => c.Email.Contains(email));
            if (!string.IsNullOrWhiteSpace(username))
                query = query.Where(c => c.Username.Contains(username));
            if (!string.IsNullOrWhiteSpace(firstName))
            {
                //query = query
                //    .Join(_gaRepository.Table, x => x.Id, y => y.EntityId,
                //        (x, y) => new { Customer = x, Attribute = y })
                //    .Where(z => z.Attribute.KeyGroup == nameof(Customer) &&
                //                z.Attribute.Key == SiteGeekCustomerDefaults.FirstNameAttribute &&
                //                z.Attribute.Value.Contains(firstName))
                //    .Select(z => z.Customer);
                query = query.Where(c => c.Firstname == firstName);
            }

            if (legal != null)
            {
                query = query.Where(x => (string.IsNullOrEmpty(x.EconomicCode)
                && string.IsNullOrEmpty(x.Company)) == legal);
            }

            //if (stateProvinceId > 0)
            //{
            //    query = from c in query
            //            join a in _customerAddressRepository.Table
            //            on c.BillingAddressId equals a.Id
            //            where a.StateProvinceId == stateProvinceId
            //            select c;
            //}

            //if (cityId > 0)
            //{
            //    query = from c in query
            //            join a in _customerAddressRepository.Table
            //            on c.BillingAddressId equals a.Id
            //            where a.CityId == cityId
            //            select c;
            //}

            if (cityId > 0 || stateProvinceId > 0 || zoneId > 0)
            {
                //query = from c in query
                //        join a in _customerAddressRepository.Table
                //        on c.BillingAddressId equals a.Id
                //        where a.CityId == cityId || a.StateProvinceId == stateProvinceId || a.ZoneId == zoneId
                //        select c;

                query = query.Join(_customerAddressRepository.Table,
                c => c.BillingAddressId,
                a => a.Id,
                (c, a) => new { c, a })
                    .Where(x => x.a.StateProvinceId == stateProvinceId || x.a.CityId == cityId || x.a.ZoneId == zoneId)
                    .Select(x => x.c);
            }

            //if (zoneId > 0)
            //{
            //    query = from c in query
            //            join a in _customerAddressRepository.Table
            //            on c.BillingAddressId equals a.Id
            //            where a.ZoneId == zoneId
            //            select c;
            //}

            if (!string.IsNullOrWhiteSpace(lastName))
            {
                //query = query
                //    .Join(_gaRepository.Table, x => x.Id, y => y.EntityId,
                //        (x, y) => new { Customer = x, Attribute = y })
                //    .Where(z => z.Attribute.KeyGroup == nameof(Customer) &&
                //                z.Attribute.Key == SiteGeekCustomerDefaults.LastNameAttribute &&
                //                z.Attribute.Value.Contains(lastName))
                //    .Select(z => z.Customer);
                query = query.Where(c => c.Lastname == lastName);
            }

            //date of birth is stored as a string into database.
            //we also know that date of birth is stored in the following format YYYY-MM-DD (for example, 1983-02-18).
            //so let's search it as a string
            if (dayOfBirth > 0 && monthOfBirth > 0)
            {
                //both are specified
                var dateOfBirthStr = monthOfBirth.ToString("00", CultureInfo.InvariantCulture) + "-" +
                                     dayOfBirth.ToString("00", CultureInfo.InvariantCulture);

                //z.Attribute.Value.Length - dateOfBirthStr.Length = 5
                //dateOfBirthStr.Length = 5
                query = query
                    .Join(_gaRepository.Table, x => x.Id, y => y.EntityId,
                        (x, y) => new { Customer = x, Attribute = y })
                    .Where(z => z.Attribute.KeyGroup == nameof(Customer) &&
                                z.Attribute.Key == SiteGeekCustomerDefaults.DateOfBirthAttribute &&
                                z.Attribute.Value.Substring(5, 5) == dateOfBirthStr)
                    .Select(z => z.Customer);
            }
            else if (dayOfBirth > 0)
            {
                //only day is specified
                var dateOfBirthStr = dayOfBirth.ToString("00", CultureInfo.InvariantCulture);

                //z.Attribute.Value.Length - dateOfBirthStr.Length = 8
                //dateOfBirthStr.Length = 2
                query = query
                    .Join(_gaRepository.Table, x => x.Id, y => y.EntityId,
                        (x, y) => new { Customer = x, Attribute = y })
                    .Where(z => z.Attribute.KeyGroup == nameof(Customer) &&
                                z.Attribute.Key == SiteGeekCustomerDefaults.DateOfBirthAttribute &&
                                z.Attribute.Value.Substring(8, 2) == dateOfBirthStr)
                    .Select(z => z.Customer);
            }
            else if (monthOfBirth > 0)
            {
                //only month is specified
                var dateOfBirthStr = "-" + monthOfBirth.ToString("00", CultureInfo.InvariantCulture) + "-";
                query = query
                    .Join(_gaRepository.Table, x => x.Id, y => y.EntityId,
                        (x, y) => new { Customer = x, Attribute = y })
                    .Where(z => z.Attribute.KeyGroup == nameof(Customer) &&
                                z.Attribute.Key == SiteGeekCustomerDefaults.DateOfBirthAttribute &&
                                z.Attribute.Value.Contains(dateOfBirthStr))
                    .Select(z => z.Customer);
            }

            //search by company
            if (!string.IsNullOrWhiteSpace(company))
            {
                query = query
                    .Join(_gaRepository.Table, x => x.Id, y => y.EntityId,
                        (x, y) => new { Customer = x, Attribute = y })
                    .Where(z => z.Attribute.KeyGroup == nameof(Customer) &&
                                z.Attribute.Key == SiteGeekCustomerDefaults.CompanyAttribute &&
                                z.Attribute.Value.Contains(company))
                    .Select(z => z.Customer);
            }

            //search by phone
            if (!string.IsNullOrWhiteSpace(phone))
            {
                query = query
                    .Join(_gaRepository.Table, x => x.Id, y => y.EntityId,
                        (x, y) => new { Customer = x, Attribute = y })
                    .Where(z => z.Attribute.KeyGroup == nameof(Customer) &&
                                z.Attribute.Key == SiteGeekCustomerDefaults.PhoneAttribute &&
                                z.Attribute.Value.Contains(phone))
                    .Select(z => z.Customer);
            }

            //search by zip
            if (!string.IsNullOrWhiteSpace(zipPostalCode))
            {
                query = query
                    .Join(_gaRepository.Table, x => x.Id, y => y.EntityId,
                        (x, y) => new { Customer = x, Attribute = y })
                    .Where(z => z.Attribute.KeyGroup == nameof(Customer) &&
                                z.Attribute.Key == SiteGeekCustomerDefaults.ZipPostalCodeAttribute &&
                                z.Attribute.Value.Contains(zipPostalCode))
                    .Select(z => z.Customer);
            }

            //search by IpAddress
            if (!string.IsNullOrWhiteSpace(ipAddress) && CommonHelper.IsValidIpAddress(ipAddress))
            {
                query = query.Where(w => w.LastIpAddress == ipAddress);
            }

            query = query.OrderByDescending(c => c.CreatedOnUtc);

            return query;
        }, pageIndex, pageSize, getOnlyTotalCount);

        return customers;
    }

    /// <summary>
    /// get customer's age
    /// </summary>
    /// <param name="customerId"></param>
    /// <returns>the task result contains the customer's age</returns>
    public virtual async Task<int?> GetCustomerAgeAsync(int customerId)
    {
        var customer = _customerRepository.Table
                           .Where(c => !c.Deleted && c.Id == customerId)
                           .FirstOrDefault();

        if (customer == null)
            return null;

        DateTime? today = DateTime.UtcNow.Date;
        DateTime? birthday = customer.BirthdayDateTimeUtc;

        if (today.HasValue && birthday.HasValue)
        {
            int years = today.Value.Year - birthday.Value.Year;
            if (birthday > today.Value.AddYears(-years))
                years--;

            return years;
        }
        else
        {
            return null;
        }
    }

    /// <summary>
    /// Gets online customers
    /// </summary>
    /// <param name="lastActivityFromUtc">Customer last activity date (from)</param>
    /// <param name="customerRoleIds">A list of customer role identifiers to filter by (at least one match); pass null or empty list in order to load all customers; </param>
    /// <param name="pageIndex">Page index</param>
    /// <param name="pageSize">Page size</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the customers
    /// </returns>
    public virtual async Task<IPagedList<Customer>> GetOnlineCustomersAsync(DateTime lastActivityFromUtc,
                int[] customerRoleIds, int pageIndex = 0, int pageSize = int.MaxValue)
    {
        var query = _customerRepository.Table;
        query = query.Where(c => lastActivityFromUtc <= c.LastActivityDateUtc);
        query = query.Where(c => !c.Deleted);

        if (customerRoleIds != null && customerRoleIds.Length > 0)
            query = query.Where(c => _customerCustomerRoleMappingRepository.Table.Any(ccrm => ccrm.CustomerId == c.Id && customerRoleIds.Contains(ccrm.CustomerRoleId)));

        query = query.OrderByDescending(c => c.LastActivityDateUtc);
        var customers = await query.ToPagedListAsync(pageIndex, pageSize);

        return customers;
    }

    /// <summary>
    /// Gets customers with shopping carts
    /// </summary>
    /// <param name="shoppingCartType">Shopping cart type; pass null to load all records</param>
    /// <param name="storeId">Store identifier; pass 0 to load all records</param>
    /// <param name="productId">Product identifier; pass null to load all records</param>
    /// <param name="createdFromUtc">Created date from (UTC); pass null to load all records</param>
    /// <param name="createdToUtc">Created date to (UTC); pass null to load all records</param>
    /// <param name="stateProvinceId">Billing stateProvince identifier; pass null to load all records</param>
    /// <param name="pageIndex">Page index</param>
    /// <param name="pageSize">Page size</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the customers
    /// </returns>
    public virtual async Task<IPagedList<Customer>> GetCustomersWithShoppingCartsAsync(ShoppingCartType? shoppingCartType = null,
        int storeId = 0, int? productId = null,
        DateTime? createdFromUtc = null, DateTime? createdToUtc = null, int? stateProvinceId = null,
        int pageIndex = 0, int pageSize = int.MaxValue)
    {
        //get all shopping cart items
        var items = _shoppingCartRepository.Table;

        //filter by type
        if (shoppingCartType.HasValue)
            items = items.Where(item => item.ShoppingCartTypeId == (int)shoppingCartType.Value);

        //filter shopping cart items by store
        if (storeId > 0 && !_shoppingCartSettings.CartsSharedBetweenStores)
            items = items.Where(item => item.StoreId == storeId);

        //filter shopping cart items by product
        if (productId > 0)
            items = items.Where(item => item.ProductId == productId);

        //filter shopping cart items by date
        if (createdFromUtc.HasValue)
            items = items.Where(item => createdFromUtc.Value <= item.CreatedOnUtc);
        if (createdToUtc.HasValue)
            items = items.Where(item => createdToUtc.Value >= item.CreatedOnUtc);

        //get all active customers
        var customers = _customerRepository.Table.Where(customer => customer.Active && !customer.Deleted);

        //filter customers by billing stateProvince
        if (stateProvinceId > 0)
            customers = from c in customers
                        join a in _customerAddressRepository.Table on c.BillingAddressId equals a.Id
                        where a.CityId == stateProvinceId
                        select c;

        var customersWithCarts = from c in customers
                                 join item in items on c.Id equals item.CustomerId
                                 orderby item.CreatedOnUtc descending
                                 select c;

        return await customersWithCarts.Distinct().ToPagedListAsync(pageIndex, pageSize);
    }

    /// <summary>
    /// Gets customer for shopping cart
    /// </summary>
    /// <param name="shoppingCart">Shopping cart</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    public virtual async Task<Customer> GetShoppingCartCustomerAsync(IList<ShoppingCartItem> shoppingCart)
    {
        var customerId = shoppingCart.FirstOrDefault()?.CustomerId;

        return customerId.HasValue && customerId != 0 ? await GetCustomerByIdAsync(customerId.Value) : null;
    }

    /// <summary>
    /// Delete a customer
    /// </summary>
    /// <param name="customer">Customer</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task DeleteCustomerAsync(Customer customer)
    {
        if (customer == null)
            throw new ArgumentNullException(nameof(customer));

        if (customer.IsSystemAccount)
            throw new SiteGeekException($"System customer account ({customer.SystemName}) could not be deleted");

        customer.Deleted = true;

        if (_customerSettings.SuffixDeletedCustomers)
        {
            if (!string.IsNullOrEmpty(customer.Email))
                customer.Email += "-DELETED";
            if (!string.IsNullOrEmpty(customer.Username))
                customer.Username += "-DELETED";
        }

        await _customerRepository.UpdateAsync(customer, false);
        await _customerRepository.DeleteAsync(customer);
    }

    /// <summary>
    /// Gets a customer
    /// </summary>
    /// <param name="customerId">Customer identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains a customer
    /// </returns>
    public virtual async Task<Customer> GetCustomerByIdAsync(int customerId)
    {
        return await _customerRepository.GetByIdAsync(customerId,
            cache => cache.PrepareKeyForShortTermCache(SiteGeekEntityCacheDefaults<Customer>.ByIdCacheKey, customerId));
    }

    /// <summary>
    /// Get customers by identifiers
    /// </summary>
    /// <param name="customerIds">Customer identifiers</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the customers
    /// </returns>
    public virtual async Task<IList<Customer>> GetCustomersByIdsAsync(int[] customerIds)
    {
        return await _customerRepository.GetByIdsAsync(customerIds, includeDeleted: false);
    }

    /// <summary>
    /// Gets a customer by GUID
    /// </summary>
    /// <param name="customerGuid">Customer GUID</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains a customer
    /// </returns>
    public virtual async Task<Customer> GetCustomerByGuidAsync(Guid customerGuid)
    {
        if (customerGuid == Guid.Empty)
            return null;

        var query = from c in _customerRepository.Table
                    where c.CustomerGuid == customerGuid
                    orderby c.Id
                    select c;

        var key = _staticCacheManager.PrepareKeyForShortTermCache(SiteGeekCustomerServicesDefaults.CustomerByGuidCacheKey, customerGuid);

        return await _staticCacheManager.GetAsync(key, async () => await query.FirstOrDefaultAsync());
    }

    /// <summary>
    /// Get customer by email
    /// </summary>
    /// <param name="email">Email</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the customer
    /// </returns>
    public virtual async Task<Customer> GetCustomerByEmailAsync(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return null;

        var query = from c in _customerRepository.Table
                    orderby c.Id
                    where c.Email == email
                    select c;
        var customer = await query.FirstOrDefaultAsync();

        return customer;
    }

    /// <summary>
    /// Gets a list of customers by email address
    /// </summary>
    /// <param name="email">Email address to search for</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the list of customers with the specified email
    /// </returns>
    public virtual async Task<IList<Customer>> GetCustomersByEmailAsync(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return null;

        var query = from c in _customerRepository.Table
                    orderby c.Id
                    where c.Email.Contains(email)
                    select c;
        var customer = await query.ToListAsync();

        return customer;
    }

    /// <summary>
    /// Get customer by system name
    /// </summary>
    /// <param name="systemName">System name</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the customer
    /// </returns>
    public virtual async Task<Customer> GetCustomerBySystemNameAsync(string systemName)
    {
        if (string.IsNullOrWhiteSpace(systemName))
            return null;

        var key = _staticCacheManager.PrepareKeyForDefaultCache(SiteGeekCustomerServicesDefaults.CustomerBySystemNameCacheKey, systemName);

        var query = from c in _customerRepository.Table
                    orderby c.Id
                    where c.SystemName == systemName
                    select c;

        var customer = await _staticCacheManager.GetAsync(key, async () => await query.FirstOrDefaultAsync());

        return customer;
    }

    /// <summary>
    /// Gets built-in system record used for background tasks
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains a customer object
    /// </returns>
    public virtual async Task<Customer> GetOrCreateBackgroundTaskUserAsync()
    {
        var backgroundTaskUser = await GetCustomerBySystemNameAsync(SiteGeekCustomerDefaults.BackgroundTaskCustomerName);

        if (backgroundTaskUser is null)
        {
            //If for any reason the system user isn't in the database, then we add it
            backgroundTaskUser = new Customer
            {
                Email = "builtin@background-task-record.com",
                CustomerGuid = Guid.NewGuid(),
                AdminComment = "Built-in system record used for background tasks.",
                Active = true,
                IsSystemAccount = true,
                SystemName = SiteGeekCustomerDefaults.BackgroundTaskCustomerName,
                CreatedOnUtc = DateTime.UtcNow,
                LastActivityDateUtc = DateTime.UtcNow,
                RegisteredInStoreId = (await _storeContext.GetCurrentStoreAsync()).Id
            };

            await InsertCustomerAsync(backgroundTaskUser);

            var guestRole = await GetCustomerRoleBySystemNameAsync(SiteGeekCustomerDefaults.GuestsRoleName);

            if (guestRole is null)
                throw new SiteGeekException("'Guests' role could not be loaded");

            await AddCustomerRoleMappingAsync(new CustomerCustomerRoleMapping { CustomerRoleId = guestRole.Id, CustomerId = backgroundTaskUser.Id });
        }

        return backgroundTaskUser;
    }

    /// <summary>
    /// Gets built-in system guest record used for requests from search engines
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains a customer object
    /// </returns>
    public virtual async Task<Customer> GetOrCreateSearchEngineUserAsync()
    {
        var searchEngineUser = await GetCustomerBySystemNameAsync(SiteGeekCustomerDefaults.SearchEngineCustomerName);

        if (searchEngineUser is null)
        {
            //If for any reason the system user isn't in the database, then we add it
            searchEngineUser = new Customer
            {
                Email = "builtin@search_engine_record.com",
                CustomerGuid = Guid.NewGuid(),
                AdminComment = "Built-in system guest record used for requests from search engines.",
                Active = true,
                IsSystemAccount = true,
                SystemName = SiteGeekCustomerDefaults.SearchEngineCustomerName,
                CreatedOnUtc = DateTime.UtcNow,
                LastActivityDateUtc = DateTime.UtcNow,
                RegisteredInStoreId = (await _storeContext.GetCurrentStoreAsync()).Id
            };

            await InsertCustomerAsync(searchEngineUser);

            var guestRole = await GetCustomerRoleBySystemNameAsync(SiteGeekCustomerDefaults.GuestsRoleName);

            if (guestRole is null)
                throw new SiteGeekException("'Guests' role could not be loaded");

            await AddCustomerRoleMappingAsync(new CustomerCustomerRoleMapping { CustomerRoleId = guestRole.Id, CustomerId = searchEngineUser.Id });
        }

        return searchEngineUser;
    }

    /// <summary>
    /// Get customer by username
    /// </summary>
    /// <param name="username">Username</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the customer
    /// </returns>
    public virtual async Task<Customer> GetCustomerByUsernameAsync(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
            return null;

        var query = from c in _customerRepository.Table
                    orderby c.Id
                    where c.Username == username
                    select c;
        var customer = await query.FirstOrDefaultAsync();

        return customer;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="username"></param>
    /// <returns></returns>
    public virtual async Task<IList<Customer>> GetCustomersByUsernameAsync(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
            return null;

        var query = from c in _customerRepository.Table
                    orderby c.Id
                    where c.Username.Contains(username)
                    select c;
        var customer = await query.ToListAsync();

        return customer;
    }

    /// <summary>
    /// Insert a guest customer
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the customer
    /// </returns>
    public virtual async Task<Customer> InsertGuestCustomerAsync()
    {
        var customer = new Customer
        {
            CustomerGuid = Guid.NewGuid(),
            Active = true,
            CreatedOnUtc = DateTime.UtcNow,
            LastActivityDateUtc = DateTime.UtcNow
        };

        //add to 'Guests' role
        var guestRole = await GetCustomerRoleBySystemNameAsync(SiteGeekCustomerDefaults.GuestsRoleName);
        if (guestRole == null)
            throw new SiteGeekException("'Guests' role could not be loaded");

        await _customerRepository.InsertAsync(customer);

        await AddCustomerRoleMappingAsync(new CustomerCustomerRoleMapping { CustomerId = customer.Id, CustomerRoleId = guestRole.Id });

        return customer;
    }


    /// <summary>
    /// 
    /// </summary>
    /// <param name="customerId"></param>
    /// <returns></returns>
    public virtual async Task<Customer> InsertRegisteredCustomerAsync(int customerId)
    {
        var customer = new Customer
        {
            Id = customerId,
            Active = true,
            CreatedOnUtc = DateTime.UtcNow,
            LastActivityDateUtc = DateTime.UtcNow
        };

        //add to 'Registered' role
        var registeredRole = await GetCustomerRoleBySystemNameAsync(SiteGeekCustomerDefaults.RegisteredRoleName);
        if (registeredRole == null)
            throw new SiteGeekException("'Registered' role could not be loaded");

        await AddCustomerRoleMappingAsync(new CustomerCustomerRoleMapping { CustomerId = customer.Id, CustomerRoleId = registeredRole.Id });

        registeredRole = await GetCustomerRoleBySystemNameAsync(SiteGeekCustomerDefaults.GuestsRoleName);
        await ConvertRoleMappingGuestToRegistered(new CustomerCustomerRoleMapping { CustomerId = customer.Id, CustomerRoleId = registeredRole.Id });

        return customer;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="customerCustomerRoleMapping"></param>
    /// <returns></returns>
    private async Task ConvertRoleMappingGuestToRegistered(CustomerCustomerRoleMapping customerCustomerRoleMapping)
    {
        var table = _customerCustomerRoleMappingRepository.Table;
        var currentRoleMapping = await table.WhereAwait(
#pragma warning disable CS1998 // This async method lacks 'await' operators and will run synchronously. Consider using the 'await' operator to await non-blocking API calls, or 'await Task.Run(...)' to do CPU-bound work on a background thread.
        async x => x.CustomerId == customerCustomerRoleMapping.CustomerId
#pragma warning restore CS1998 // This async method lacks 'await' operators and will run synchronously. Consider using the 'await' operator to await non-blocking API calls, or 'await Task.Run(...)' to do CPU-bound work on a background thread.
            && x.CustomerRoleId == customerCustomerRoleMapping.CustomerRoleId).ToListAsync();

        await _customerCustomerRoleMappingRepository.DeleteAsync(currentRoleMapping);
    }

    /// <summary>
    /// Insert a customer
    /// </summary>
    /// <param name="customer">Customer</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task InsertCustomerAsync(Customer customer)
    {
        await _customerRepository.InsertAsync(customer);
    }

    /// <summary>
    /// Updates the customer
    /// </summary>
    /// <param name="customer">Customer</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task UpdateCustomerAsync(Customer customer)
    {
        await _customerRepository.UpdateAsync(customer);
    }

    public virtual async Task UpdateCustomerAsync(IList<Customer> customers)
    {
        await _customerRepository.UpdateAsync(customers);
    }

    /// <summary>
    /// Reset data required for checkout
    /// </summary>
    /// <param name="customer">Customer</param>
    /// <param name="storeId">Store identifier</param>
    /// <param name="clearCouponCodes">A value indicating whether to clear coupon code</param>
    /// <param name="clearCheckoutAttributes">A value indicating whether to clear selected checkout attributes</param>
    /// <param name="clearRewardPoints">A value indicating whether to clear "Use reward points" flag</param>
    /// <param name="clearShippingMethod">A value indicating whether to clear selected shipping method</param>
    /// <param name="clearPaymentMethod">A value indicating whether to clear selected payment method</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task ResetCheckoutDataAsync(Customer customer, int storeId,
        bool clearCouponCodes = false, bool clearCheckoutAttributes = false,
        bool clearRewardPoints = true, bool clearShippingMethod = true,
        bool clearPaymentMethod = true)
    {
        if (customer == null)
            throw new ArgumentNullException();

        //clear entered coupon codes
        if (clearCouponCodes)
        {
            await _genericAttributeService.SaveAttributeAsync<string>(customer, SiteGeekCustomerDefaults.DiscountCouponCodeAttribute, null);
            await _genericAttributeService.SaveAttributeAsync<string>(customer, SiteGeekCustomerDefaults.GiftCardCouponCodesAttribute, null);
        }

        //clear checkout attributes
        if (clearCheckoutAttributes)
            await _genericAttributeService.SaveAttributeAsync<string>(customer, SiteGeekCustomerDefaults.CheckoutAttributes, null, storeId);

        //clear reward points flag
        if (clearRewardPoints)
            await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.UseRewardPointsDuringCheckoutAttribute, false, storeId);

        //clear selected shipping method
        if (clearShippingMethod)
        {
            await _genericAttributeService.SaveAttributeAsync<ShippingOption>(customer, SiteGeekCustomerDefaults.SelectedShippingOptionAttribute, null, storeId);
            await _genericAttributeService.SaveAttributeAsync<ShippingOption>(customer, SiteGeekCustomerDefaults.OfferedShippingOptionsAttribute, null, storeId);
            await _genericAttributeService.SaveAttributeAsync<PickupPoint>(customer, SiteGeekCustomerDefaults.SelectedPickupPointAttribute, null, storeId);
        }

        //clear selected payment method
        if (clearPaymentMethod)
            await _genericAttributeService.SaveAttributeAsync<string>(customer, SiteGeekCustomerDefaults.SelectedPaymentMethodAttribute, null, storeId);

        await UpdateCustomerAsync(customer);
    }

    /// <summary>
    /// Delete guest customer records
    /// </summary>
    /// <param name="createdFromUtc">Created date from (UTC); null to load all records</param>
    /// <param name="createdToUtc">Created date to (UTC); null to load all records</param>
    /// <param name="onlyWithoutShoppingCart">A value indicating whether to delete customers only without shopping cart</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the number of deleted customers
    /// </returns>
    public virtual async Task<int> DeleteGuestCustomersAsync(DateTime? createdFromUtc, DateTime? createdToUtc, bool onlyWithoutShoppingCart)
    {
        var guestRole = await GetCustomerRoleBySystemNameAsync(SiteGeekCustomerDefaults.GuestsRoleName);

        var allGuestCustomers = from guest in _customerRepository.Table
                                join ccm in _customerCustomerRoleMappingRepository.Table on guest.Id equals ccm.CustomerId
                                where ccm.CustomerRoleId == guestRole.Id
                                select guest;

        var guestsToDelete = from guest in _customerRepository.Table
                             join g in allGuestCustomers on guest.Id equals g.Id
                             from sCart in _shoppingCartRepository.Table.Where(sci => sci.CustomerId == guest.Id).DefaultIfEmpty()
                             from order in _orderRepository.Table.Where(o => o.CustomerId == guest.Id).DefaultIfEmpty()
                             from productReview in _productReviewRepository.Table.Where(o => o.CustomerId == guest.Id).DefaultIfEmpty()
                             from productReviewHelpfulness in _productReviewHelpfulnessRepository.Table.Where(o => o.CustomerId == guest.Id).DefaultIfEmpty()
                             where (!onlyWithoutShoppingCart || sCart == null) &&
                                 !guest.IsSystemAccount &&
                                 (createdFromUtc == null || guest.CreatedOnUtc > createdFromUtc) &&
                                 (createdToUtc == null || guest.CreatedOnUtc < createdToUtc)
                             select new { CustomerId = guest.Id };

        // await using var tmpGuests = await _dataProvider.CreateTempDataStorageAsync("tmp_guestsToDelete", guestsToDelete);
        // await using var tmpAddresses = await _dataProvider.CreateTempDataStorageAsync("tmp_guestsAddressesToDelete",
        //_customerAddressMappingRepository.Table
        //  .Where(ca => tmpGuests.Any(c => c.CustomerId == ca.CustomerId))
        // .Select(ca => new { AddressId = ca.AddressId }));

        //delete guests
        //var totalRecordsDeleted = await _customerRepository.DeleteAsync(c => tmpGuests.Any(tmp => tmp.CustomerId == c.Id));

        //delete attributes
        //await _gaRepository.DeleteAsync(ga => tmpGuests.Any(c => c.CustomerId == ga.EntityId) && ga.KeyGroup == nameof(Customer));

        //delete m -> m addresses
        //await _customerAddressRepository.DeleteAsync(a => tmpAddresses.Any(tmp => tmp.AddressId == a.Id));
        // TODO : revision 
        return 1;
    }

    /// <summary>
    /// Gets a default tax display type (if configured)
    /// </summary>
    /// <param name="customer">Customer</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    public virtual async Task<TaxDisplayType?> GetCustomerDefaultTaxDisplayTypeAsync(Customer customer)
    {
        if (customer == null)
            throw new ArgumentNullException(nameof(customer));

        var roleWithOverriddenTaxType = (await GetCustomerRolesAsync(customer)).FirstOrDefault(cr => cr.Active && cr.OverrideTaxDisplayType);
        if (roleWithOverriddenTaxType == null)
            return null;

        return (TaxDisplayType)roleWithOverriddenTaxType.DefaultTaxDisplayTypeId;
    }

    /// <summary>
    /// Get full name
    /// </summary>
    /// <param name="customer">Customer</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the customer full name
    /// </returns>
    public virtual async Task<string> GetCustomerFullNameAsync(Customer customer)
    {
        if (customer == null)
            throw new ArgumentNullException(nameof(customer));

        var firstName = customer.Firstname;
        var lastName = customer.Lastname;

        var fullName = string.Empty;
        if (!string.IsNullOrWhiteSpace(firstName) && !string.IsNullOrWhiteSpace(lastName))
            fullName = $"{firstName} {lastName}";
        else
        {
            if (!string.IsNullOrWhiteSpace(firstName))
                fullName = firstName;

            if (!string.IsNullOrWhiteSpace(lastName))
                fullName = lastName;
        }

        return fullName;
    }

    /// <summary>
    /// Formats the customer name
    /// </summary>
    /// <param name="customer">Source</param>
    /// <param name="stripTooLong">Strip too long customer name</param>
    /// <param name="maxLength">Maximum customer name length</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the formatted text
    /// </returns>
    public virtual async Task<string> FormatUsernameAsync(Customer customer, bool stripTooLong = false, int maxLength = 0)
    {
        if (customer == null)
            return string.Empty;

        //TODO: try to use DI
        if (await IsGuestAsync(customer))
            return await EngineContext.Current.Resolve<ILocalizationService>().GetResourceAsync("Customer.Guest");

        var result = string.Empty;
        switch (_customerSettings.CustomerNameFormat)
        {
            case CustomerNameFormat.ShowEmails:
                result = customer.Email;
                break;
            case CustomerNameFormat.ShowUsernames:
                result = customer.Username;
                break;
            case CustomerNameFormat.ShowFullNames:
                result = await GetCustomerFullNameAsync(customer);
                break;
            case CustomerNameFormat.ShowFirstName:
                result = await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.FirstNameAttribute);
                break;
            default:
                break;
        }

        if (stripTooLong && maxLength > 0)
            result = CommonHelper.EnsureMaximumLength(result, maxLength);

        return result;
    }

    /// <summary>
    /// Gets coupon codes
    /// </summary>
    /// <param name="customer">Customer</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the coupon codes
    /// </returns>
    public virtual async Task<string[]> ParseAppliedDiscountCouponCodesAsync(Customer customer)
    {
        if (customer == null)
            throw new ArgumentNullException(nameof(customer));

        var existingCouponCodes = await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.DiscountCouponCodeAttribute);

        var couponCodes = new List<string>();
        if (string.IsNullOrEmpty(existingCouponCodes))
            return couponCodes.ToArray();

        try
        {
            var xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(existingCouponCodes);

            var nodeList1 = xmlDoc.SelectNodes(@"//DiscountCouponCodes/CouponCode");
            foreach (XmlNode node1 in nodeList1)
            {
                if (node1.Attributes?["Code"] == null)
                    continue;
                var code = node1.Attributes["Code"].InnerText.Trim();
                couponCodes.Add(code);
            }
        }
        catch
        {
            // ignored
        }

        return couponCodes.ToArray();
    }

    /// <summary>
    /// Adds a coupon code
    /// </summary>
    /// <param name="customer">Customer</param>
    /// <param name="couponCode">Coupon code</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the new coupon codes document
    /// </returns>
    public virtual async Task ApplyDiscountCouponCodeAsync(Customer customer, string couponCode)
    {
        if (customer == null)
            throw new ArgumentNullException(nameof(customer));

        var result = string.Empty;
        try
        {
            var existingCouponCodes = await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.DiscountCouponCodeAttribute);

            couponCode = couponCode.Trim().ToLower();

            var xmlDoc = new XmlDocument();
            if (string.IsNullOrEmpty(existingCouponCodes))
            {
                var element1 = xmlDoc.CreateElement("DiscountCouponCodes");
                xmlDoc.AppendChild(element1);
            }
            else
                xmlDoc.LoadXml(existingCouponCodes);

            var rootElement = (XmlElement)xmlDoc.SelectSingleNode(@"//DiscountCouponCodes");

            XmlElement gcElement = null;
            //find existing
            var nodeList1 = xmlDoc.SelectNodes(@"//DiscountCouponCodes/CouponCode");
            foreach (XmlNode node1 in nodeList1)
            {
                if (node1.Attributes?["Code"] == null)
                    continue;

                var couponCodeAttribute = node1.Attributes["Code"].InnerText.Trim();

                if (couponCodeAttribute.ToLower() != couponCode.ToLower())
                    continue;

                gcElement = (XmlElement)node1;
                break;
            }

            //create new one if not found
            if (gcElement == null)
            {
                gcElement = xmlDoc.CreateElement("CouponCode");
                gcElement.SetAttribute("Code", couponCode);
                rootElement.AppendChild(gcElement);
            }

            result = xmlDoc.OuterXml;
        }
        catch
        {
            // ignored
        }

        //apply new value
        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.DiscountCouponCodeAttribute, result);
    }

    /// <summary>
    /// Removes a coupon code
    /// </summary>
    /// <param name="customer">Customer</param>
    /// <param name="couponCode">Coupon code to remove</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the new coupon codes document
    /// </returns>
    public virtual async Task RemoveDiscountCouponCodeAsync(Customer customer, string couponCode)
    {
        if (customer == null)
            throw new ArgumentNullException(nameof(customer));

        //get applied coupon codes
        var existingCouponCodes = await ParseAppliedDiscountCouponCodesAsync(customer);

        //clear them
        await _genericAttributeService.SaveAttributeAsync<string>(customer, SiteGeekCustomerDefaults.DiscountCouponCodeAttribute, null);

        //save again except removed one
        foreach (var existingCouponCode in existingCouponCodes)
            if (!existingCouponCode.Equals(couponCode, StringComparison.InvariantCultureIgnoreCase))
                await ApplyDiscountCouponCodeAsync(customer, existingCouponCode);
    }

    /// <summary>
    /// Gets coupon codes
    /// </summary>
    /// <param name="customer">Customer</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the coupon codes
    /// </returns>
    public virtual async Task<string[]> ParseAppliedGiftCardCouponCodesAsync(Customer customer)
    {
        if (customer == null)
            throw new ArgumentNullException(nameof(customer));

        var existingCouponCodes = await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.GiftCardCouponCodesAttribute);

        var couponCodes = new List<string>();
        if (string.IsNullOrEmpty(existingCouponCodes))
            return couponCodes.ToArray();

        try
        {
            var xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(existingCouponCodes);

            var nodeList1 = xmlDoc.SelectNodes(@"//GiftCardCouponCodes/CouponCode");
            foreach (XmlNode node1 in nodeList1)
            {
                if (node1.Attributes?["Code"] == null)
                    continue;

                var code = node1.Attributes["Code"].InnerText.Trim();
                couponCodes.Add(code);
            }
        }
        catch
        {
            // ignored
        }

        return couponCodes.ToArray();
    }

    /// <summary>
    /// Adds a coupon code
    /// </summary>
    /// <param name="customer">Customer</param>
    /// <param name="giftCardCouponcode">Gift card coupon code</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the new coupon codes document
    /// </returns>
    public virtual async Task ApplyGiftCardCouponCodeAsync(Customer customer, string giftCardCouponcode)
    {
        if (customer == null)
            throw new ArgumentNullException(nameof(customer));

        var giftCard = await _giftcardRepository.Table
            .FirstOrDefaultAsync(c => c.GiftCardCouponCode == giftCardCouponcode); if (giftCard == null)
            throw new ArgumentNullException(nameof(giftCard));

        //set customer to gift card if it's null
        if (giftCard.CustomerId.HasValue && giftCard.CustomerId != customer.Id)
            throw new Exception("gift card is not belong to this customer");

        var result = string.Empty;
        string couponCode = giftCard.GiftCardCouponCode;
        try
        {
            var existingCouponCodes = await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.GiftCardCouponCodesAttribute);

            couponCode = couponCode.Trim().ToLower();

            var xmlDoc = new XmlDocument();
            if (string.IsNullOrEmpty(existingCouponCodes))
            {
                var element1 = xmlDoc.CreateElement("GiftCardCouponCodes");
                xmlDoc.AppendChild(element1);
            }
            else
                xmlDoc.LoadXml(existingCouponCodes);

            var rootElement = (XmlElement)xmlDoc.SelectSingleNode(@"//GiftCardCouponCodes");

            XmlElement gcElement = null;
            //find existing
            var nodeList1 = xmlDoc.SelectNodes(@"//GiftCardCouponCodes/CouponCode");
            foreach (XmlNode node1 in nodeList1)
            {
                if (node1.Attributes?["Code"] == null)
                    continue;

                var couponCodeAttribute = node1.Attributes["Code"].InnerText.Trim();
                if (couponCodeAttribute.ToLower() != couponCode.ToLower())
                    continue;

                gcElement = (XmlElement)node1;
                break;
            }

            //create new one if not found
            if (gcElement == null)
            {
                gcElement = xmlDoc.CreateElement("CouponCode");
                gcElement.SetAttribute("Code", couponCode);
                rootElement.AppendChild(gcElement);
            }
            result = xmlDoc.OuterXml;

            //assing customer to giftcard if null
            giftCard.CustomerId = giftCard.CustomerId ?? customer.Id;
            giftCard.IsRecipientNotified = true;
            await _giftcardRepository.UpdateAsync(giftCard);
        }
        catch
        {
            // ignored
        }

        //apply new value
        await _genericAttributeService.SaveAttributeAsync(customer, SiteGeekCustomerDefaults.GiftCardCouponCodesAttribute, result);
    }

    /// <summary>
    /// Removes a coupon code
    /// </summary>
    /// <param name="customer">Customer</param>
    /// <param name="couponCode">Coupon code to remove</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the new coupon codes document
    /// </returns>
    public virtual async Task RemoveGiftCardCouponCodeAsync(Customer customer, string couponCode)
    {
        if (customer == null)
            throw new ArgumentNullException(nameof(customer));

        //get applied coupon codes
        var existingCouponCodes = await ParseAppliedGiftCardCouponCodesAsync(customer);

        //clear them
        await _genericAttributeService.SaveAttributeAsync<string>(customer, SiteGeekCustomerDefaults.GiftCardCouponCodesAttribute, null);

        //save again except removed one
        foreach (var existingCouponCode in existingCouponCodes)
            if (!existingCouponCode.Equals(couponCode, StringComparison.InvariantCultureIgnoreCase))
                await ApplyGiftCardCouponCodeAsync(customer, existingCouponCode);
    }

    #endregion

    #region Customer roles

    /// <summary>
    /// Add a customer-customer role mapping
    /// </summary>
    /// <param name="roleMapping">Customer-customer role mapping</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public async Task AddCustomerRoleMappingAsync(CustomerCustomerRoleMapping roleMapping)
    {
        await _customerCustomerRoleMappingRepository.InsertAsync(roleMapping);
    }

    /// <summary>
    /// Remove a customer-customer role mapping
    /// </summary>
    /// <param name="customer">Customer</param>
    /// <param name="role">Customer role</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public async Task RemoveCustomerRoleMappingAsync(Customer customer, CustomerRole role)
    {
        if (customer is null)
            throw new ArgumentNullException(nameof(customer));

        if (role is null)
            throw new ArgumentNullException(nameof(role));

        var mapping = await _customerCustomerRoleMappingRepository.Table
            .SingleOrDefaultAsync(ccrm => ccrm.CustomerId == customer.Id && ccrm.CustomerRoleId == role.Id);

        if (mapping != null)
            await _customerCustomerRoleMappingRepository.DeleteAsync(mapping);
    }

    /// <summary>
    /// Delete a customer role
    /// </summary>
    /// <param name="customerRole">Customer role</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task DeleteCustomerRoleAsync(CustomerRole customerRole)
    {
        if (customerRole == null)
            throw new ArgumentNullException(nameof(customerRole));

        if (customerRole.IsSystemRole)
            throw new SiteGeekException("System role could not be deleted");

        await _customerRoleRepository.DeleteAsync(customerRole);
    }

    /// <summary>
    /// Gets a customer role
    /// </summary>
    /// <param name="customerRoleId">Customer role identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the customer role
    /// </returns>
    public virtual async Task<CustomerRole> GetCustomerRoleByIdAsync(int customerRoleId)
    {
        return await _customerRoleRepository.GetByIdAsync(customerRoleId, cache => default);
    }

    /// <summary>
    /// Gets a customer role
    /// </summary>
    /// <param name="systemName">Customer role system name</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the customer role
    /// </returns>
    public virtual async Task<CustomerRole> GetCustomerRoleBySystemNameAsync(string systemName)
    {
        if (string.IsNullOrWhiteSpace(systemName))
            return null;

        var key = _staticCacheManager.PrepareKeyForDefaultCache(SiteGeekCustomerServicesDefaults.CustomerRolesBySystemNameCacheKey, systemName);

        var query = from cr in _customerRoleRepository.Table
                    orderby cr.Id
                    where cr.SystemName == systemName
                    select cr;

        var customerRole = await _staticCacheManager.GetAsync(key, async () => await query.FirstOrDefaultAsync());

        return customerRole;
    }

    /// <summary>
    /// Get customer role identifiers
    /// </summary>
    /// <param name="customer">Customer</param>
    /// <param name="showHidden">A value indicating whether to load hidden records</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the customer role identifiers
    /// </returns>
    public virtual async Task<int[]> GetCustomerRoleIdsAsync(Customer customer, bool showHidden = false)
    {
        if (customer == null)
            throw new ArgumentNullException(nameof(customer));

        var query = from cr in _customerRoleRepository.Table
                    join crm in _customerCustomerRoleMappingRepository.Table on cr.Id equals crm.CustomerRoleId
                    where crm.CustomerId == customer.Id &&
                    (showHidden || cr.Active)
                    select cr.Id;

        var key = _staticCacheManager.PrepareKeyForShortTermCache(SiteGeekCustomerServicesDefaults.CustomerRoleIdsCacheKey, customer, showHidden);

        return await _staticCacheManager.GetAsync(key, () => query.ToArray());
    }

    /// <summary>
    /// Gets list of customer roles
    /// </summary>
    /// <param name="customer">Customer</param>
    /// <param name="showHidden">A value indicating whether to load hidden records</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    public virtual async Task<IList<CustomerRole>> GetCustomerRolesAsync(Customer customer, bool showHidden = false)
    {
        if (customer == null)
            throw new ArgumentNullException(nameof(customer));

        return await _customerRoleRepository.GetAllAsync(query =>
        {
            return from cr in query
                   join crm in _customerCustomerRoleMappingRepository.Table on cr.Id equals crm.CustomerRoleId
                   where crm.CustomerId == customer.Id &&
                         (showHidden || cr.Active)
                   select cr;
        }, cache => cache.PrepareKeyForShortTermCache(SiteGeekCustomerServicesDefaults.CustomerRolesCacheKey, customer, showHidden));

    }

    /// <summary>
    /// Gets all customer roles
    /// </summary>
    /// <param name="showHidden">A value indicating whether to show hidden records</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the customer roles
    /// </returns>
    public virtual async Task<IList<CustomerRole>> GetAllCustomerRolesAsync(bool showHidden = false)
    {
        var key = _staticCacheManager.PrepareKeyForDefaultCache(SiteGeekCustomerServicesDefaults.CustomerRolesAllCacheKey, showHidden);

        var query = from cr in _customerRoleRepository.Table
                    orderby cr.Name
                    where showHidden || cr.Active
                    select cr;

        var customerRoles = await _staticCacheManager.GetAsync(key, async () => await query.ToListAsync());

        return customerRoles;
    }

    /// <summary>
    /// Inserts a customer role
    /// </summary>
    /// <param name="customerRole">Customer role</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task InsertCustomerRoleAsync(CustomerRole customerRole)
    {
        await _customerRoleRepository.InsertAsync(customerRole);
    }

    /// <summary>
    /// Gets a value indicating whether customer is in a certain customer role
    /// </summary>
    /// <param name="customer">Customer</param>
    /// <param name="customerRoleSystemName">Customer role system name</param>
    /// <param name="onlyActiveCustomerRoles">A value indicating whether we should look only in active customer roles</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    public virtual async Task<bool> IsInCustomerRoleAsync(Customer customer,
        string customerRoleSystemName, bool onlyActiveCustomerRoles = true)
    {
        if (customer == null)
            throw new ArgumentNullException(nameof(customer));

        if (string.IsNullOrEmpty(customerRoleSystemName))
            throw new ArgumentNullException(nameof(customerRoleSystemName));

        var customerRoles = await GetCustomerRolesAsync(customer, !onlyActiveCustomerRoles);

        return customerRoles?.Any(cr => cr.SystemName == customerRoleSystemName) ?? false;
    }

    /// <summary>
    /// Gets a value indicating whether customer is administrator
    /// </summary>
    /// <param name="customer">Customer</param>
    /// <param name="onlyActiveCustomerRoles">A value indicating whether we should look only in active customer roles</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    public virtual async Task<bool> IsAdminAsync(Customer customer, bool onlyActiveCustomerRoles = true)
    {
        return await IsInCustomerRoleAsync(customer, SiteGeekCustomerDefaults.AdministratorsRoleName, onlyActiveCustomerRoles);
    }

    /// <summary>
    /// Gets a value indicating whether customer is a forum moderator
    /// </summary>
    /// <param name="customer">Customer</param>
    /// <param name="onlyActiveCustomerRoles">A value indicating whether we should look only in active customer roles</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    public virtual async Task<bool> IsForumModeratorAsync(Customer customer, bool onlyActiveCustomerRoles = true)
    {
        return await IsInCustomerRoleAsync(customer, SiteGeekCustomerDefaults.ForumModeratorsRoleName, onlyActiveCustomerRoles);
    }

    /// <summary>
    /// Gets a value indicating whether customer is registered
    /// </summary>
    /// <param name="customer">Customer</param>
    /// <param name="onlyActiveCustomerRoles">A value indicating whether we should look only in active customer roles</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    public virtual async Task<bool> IsRegisteredAsync(Customer customer, bool onlyActiveCustomerRoles = true)
    {
        return await IsInCustomerRoleAsync(customer, SiteGeekCustomerDefaults.RegisteredRoleName, onlyActiveCustomerRoles);
    }

    /// <summary>
    /// Gets a value indicating whether customer is guest
    /// </summary>
    /// <param name="customer">Customer</param>
    /// <param name="onlyActiveCustomerRoles">A value indicating whether we should look only in active customer roles</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    public virtual async Task<bool> IsGuestAsync(Customer customer, bool onlyActiveCustomerRoles = true)
    {
        return await IsInCustomerRoleAsync(customer, SiteGeekCustomerDefaults.GuestsRoleName, onlyActiveCustomerRoles);
    }

    /// <summary>
    /// Gets a value indicating whether customer is vendor
    /// </summary>
    /// <param name="customer">Customer</param>
    /// <param name="onlyActiveCustomerRoles">A value indicating whether we should look only in active customer roles</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    public virtual async Task<bool> IsVendorAsync(Customer customer, bool onlyActiveCustomerRoles = true)
    {
        return await IsInCustomerRoleAsync(customer, SiteGeekCustomerDefaults.VendorsRoleName, onlyActiveCustomerRoles);
    }

    /// <summary>
    /// Updates the customer role
    /// </summary>
    /// <param name="customerRole">Customer role</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task UpdateCustomerRoleAsync(CustomerRole customerRole)
    {
        await _customerRoleRepository.UpdateAsync(customerRole);
    }

    public virtual async Task<IList<Customer>> GetCustomersForSendingHappyBirthdaySMSAsync()
    {
        var today = DateTime.UtcNow;
        var query = from c in _customerRepository.Table
                    where c.BirthdayDateTimeUtc.Value.Month == today.Month
                    && c.BirthdayDateTimeUtc.Value.Day == today.Day
                    && !c.Deleted && c.Username != null
                    select c;

        return await query.ToListAsync();
    }

    #endregion

    #region Customer passwords

    /// <summary>
    /// Gets customer passwords
    /// </summary>
    /// <param name="customerId">Customer identifier; pass null to load all records</param>
    /// <param name="passwordFormat">Password format; pass null to load all records</param>
    /// <param name="passwordsToReturn">Number of returning passwords; pass null to load all records</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the list of customer passwords
    /// </returns>
    public virtual async Task<IList<CustomerPassword>> GetCustomerPasswordsAsync(int? customerId = null,
        PasswordFormat? passwordFormat = null, int? passwordsToReturn = null)
    {
        var query = _customerPasswordRepository.Table;

        //filter by customer
        if (customerId.HasValue)
            query = query.Where(password => password.CustomerId == customerId.Value);

        //filter by password format
        if (passwordFormat.HasValue)
            query = query.Where(password => password.PasswordFormatId == (int)passwordFormat.Value);

        //get the latest passwords
        if (passwordsToReturn.HasValue)
            query = query.OrderByDescending(password => password.CreatedOnUtc).Take(passwordsToReturn.Value);

        var test = await query.ToListAsync();

        return await query.ToListAsync();
    }

    /// <summary>
    /// Get current customer password
    /// </summary>
    /// <param name="customerId">Customer identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the customer password
    /// </returns>
    public virtual async Task<CustomerPassword> GetCurrentPasswordAsync(int customerId)
    {
        if (customerId == 0)
            return null;

        //return the latest password
        return (await GetCustomerPasswordsAsync(customerId, passwordsToReturn: 1)).FirstOrDefault();
    }

    /// <summary>
    /// Insert a customer password
    /// </summary>
    /// <param name="customerPassword">Customer password</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task InsertCustomerPasswordAsync(CustomerPassword customerPassword)
    {
        await _customerPasswordRepository.InsertAsync(customerPassword);
    }

    /// <summary>
    /// Update a customer password
    /// </summary>
    /// <param name="customerPassword">Customer password</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task UpdateCustomerPasswordAsync(CustomerPassword customerPassword)
    {
        await _customerPasswordRepository.UpdateAsync(customerPassword);
    }

    /// <summary>
    /// Check whether password recovery token is valid
    /// </summary>
    /// <param name="customer">Customer</param>
    /// <param name="token">Token to validate</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    public virtual async Task<bool> IsPasswordRecoveryTokenValidAsync(Customer customer, string token)
    {
        if (customer == null)
            throw new ArgumentNullException(nameof(customer));

        var cPrt = await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.PasswordRecoverySMSAttribute);
        if (string.IsNullOrEmpty(cPrt))
            return false;

        if (!cPrt.Equals(token, StringComparison.InvariantCultureIgnoreCase))
            return false;

        return true;
    }

    /// <summary>
    /// Check whether password recovery link is expired
    /// </summary>
    /// <param name="customer">Customer</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    public virtual async Task<bool> IsPasswordRecoveryLinkExpiredAsync(Customer customer)
    {
        if (customer == null)
            throw new ArgumentNullException(nameof(customer));

        if (_customerSettings.PasswordRecoveryLinkDaysValid == 0)
            return false;

        var generatedDate = await _genericAttributeService.GetAttributeAsync<DateTime?>(customer, SiteGeekCustomerDefaults.PasswordRecoveryTokenDateGeneratedAttribute);
        if (!generatedDate.HasValue)
            return false;

        var daysPassed = (DateTime.UtcNow - generatedDate.Value).TotalDays;
        if (daysPassed > _customerSettings.PasswordRecoveryLinkDaysValid)
            return true;

        return false;
    }

    /// <summary>
    /// Check whether customer password is expired 
    /// </summary>
    /// <param name="customer">Customer</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the rue if password is expired; otherwise false
    /// </returns>
    public virtual async Task<bool> PasswordIsExpiredAsync(Customer customer)
    {
        if (customer == null)
            throw new ArgumentNullException(nameof(customer));

        //the guests don't have a password
        if (await IsGuestAsync(customer))
            return false;

        //password lifetime is disabled for user
        if (!(await GetCustomerRolesAsync(customer)).Any(role => role.Active && role.EnablePasswordLifetime))
            return false;

        //setting disabled for all
        if (_customerSettings.PasswordLifetime == 0)
            return false;

        var cacheKey = _staticCacheManager.PrepareKeyForShortTermCache(SiteGeekCustomerServicesDefaults.CustomerPasswordLifetimeCacheKey, customer);

        //get current password usage time
        var currentLifetime = await _staticCacheManager.GetAsync(cacheKey, async () =>
        {
            var customerPassword = await GetCurrentPasswordAsync(customer.Id);
            //password is not found, so return max value to force customer to change password
            if (customerPassword == null)
                return int.MaxValue;

            return (DateTime.UtcNow - customerPassword.CreatedOnUtc).Days;
        });

        return currentLifetime >= _customerSettings.PasswordLifetime;
    }

    /// <summary>
    /// Check whether customer password is expired 
    /// </summary>
    /// <param name="customer">Customer</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains true if password is expired; otherwise false
    /// </returns>
    public virtual async Task<bool> IsPasswordExpiredAsync(Customer customer)
    {
        ArgumentNullException.ThrowIfNull(customer);

        //the guests don't have a password
        if (await IsGuestAsync(customer))
            return false;

        //password lifetime is disabled for user
        if (!(await GetCustomerRolesAsync(customer)).Any(role => role.Active && role.EnablePasswordLifetime))
            return false;

        //setting disabled for all
        if (_customerSettings.PasswordLifetime == 0)
            return false;

        //get current password usage time
        var currentLifetime = await _shortTermCacheManager.GetAsync(async () =>
        {
            var customerPassword = await GetCurrentPasswordAsync(customer.Id);
            //password is not found, so return max value to force customer to change password
            if (customerPassword == null)
                return int.MaxValue;

            return (DateTime.UtcNow - customerPassword.CreatedOnUtc).Days;
        }, SiteGeekCustomerServicesDefaults.CustomerPasswordLifetimeCacheKey, customer);

        return currentLifetime >= _customerSettings.PasswordLifetime;
    }


    #endregion

    #region Customer address mapping

    /// <summary>
    /// Remove a customer-address mapping record
    /// </summary>
    /// <param name="customer">Customer</param>
    /// <param name="address">Address</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task RemoveCustomerAddressAsync(Customer customer, Address address)
    {
        if (customer == null)
            throw new ArgumentNullException(nameof(customer));

        if (await _customerAddressMappingRepository.Table
            .FirstOrDefaultAsync(m => m.AddressId == address.Id && m.CustomerId == customer.Id)
            is CustomerAddressMapping mapping)
        {
            if (customer.BillingAddressId == address.Id)
                customer.BillingAddressId = null;
            if (customer.ShippingAddressId == address.Id)
                customer.ShippingAddressId = null;

            await _customerAddressMappingRepository.DeleteAsync(mapping);
        }
    }

    /// <summary>
    /// Inserts a customer-address mapping record
    /// </summary>
    /// <param name="customer">Customer</param>
    /// <param name="address">Address</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task InsertCustomerAddressAsync(Customer customer, Address address)
    {
        if (customer is null)
            throw new ArgumentNullException(nameof(customer));

        if (address is null)
            throw new ArgumentNullException(nameof(address));

        if (await _customerAddressMappingRepository.Table
            .FirstOrDefaultAsync(m => m.AddressId == address.Id && m.CustomerId == customer.Id)
            is null)
        {
            var mapping = new CustomerAddressMapping
            {
                AddressId = address.Id,
                CustomerId = customer.Id
            };

            await _customerAddressMappingRepository.InsertAsync(mapping);
        }
    }

    /// <summary>
    /// Gets a list of addresses mapped to customer
    /// </summary>
    /// <param name="customerId">Customer identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    public virtual async Task<IList<Address>> GetAddressesByCustomerIdAsync(int customerId)
    {
        var query = from address in _customerAddressRepository.Table
                    join cam in _customerAddressMappingRepository.Table on address.Id equals cam.AddressId
                    where cam.CustomerId == customerId
                    select address;

        var key = _staticCacheManager.PrepareKeyForShortTermCache(SiteGeekCustomerServicesDefaults.CustomerAddressesCacheKey, customerId);

        return await _staticCacheManager.GetAsync(key, async () => await query.ToListAsync());
    }

    /// <summary>
    /// Gets a address mapped to customer
    /// </summary>
    /// <param name="customerId">Customer identifier</param>
    /// <param name="addressId">Address identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    public virtual async Task<Address> GetCustomerAddressAsync(int customerId, int addressId)
    {
        if (customerId == 0 || addressId == 0)
            return null;

        var query = from address in _customerAddressRepository.Table
                    join cam in _customerAddressMappingRepository.Table on address.Id equals cam.AddressId
                    where cam.CustomerId == customerId && address.Id == addressId
                    select address;

        var key = _staticCacheManager.PrepareKeyForShortTermCache(SiteGeekCustomerServicesDefaults.CustomerAddressCacheKey, customerId, addressId);

        return await _staticCacheManager.GetAsync(key, async () => await query.FirstOrDefaultAsync());
    }

    /// <summary>
    /// Gets a customer billing address
    /// </summary>
    /// <param name="customer">Customer identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    public virtual async Task<Address> GetCustomerBillingAddressAsync(Customer customer)
    {
        if (customer is null)
            throw new ArgumentNullException(nameof(customer));

        return await GetCustomerAddressAsync(customer.Id, customer.BillingAddressId ?? 0);
    }

    /// <summary>
    /// Gets a customer shipping address
    /// </summary>
    /// <param name="customer">Customer</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    public virtual async Task<Address> GetCustomerShippingAddressAsync(Customer customer)
    {
        if (customer is null)
            throw new ArgumentNullException(nameof(customer));

        return await GetCustomerAddressAsync(customer.Id, customer.ShippingAddressId ?? 0);
    }

    public async Task<bool> AnyGuestCustomerAsync(int customerRoleId, int customerId)
    {
        var table = _customerCustomerRoleMappingRepository.Table;
        return await table.WhereAwait(
         async x => x.CustomerId == customerId
             && x.CustomerRoleId == customerRoleId).AnyAsync();
    }

    public async Task<IList<Customer>> GetAllCustomersInRoleByRoleId(int roleId)
    {
        var query = from c in _customerCustomerRoleMappingRepository.Table
                    where c.CustomerRoleId == roleId
                    select c.CustomerId;

        if (!query.Any())
            return new List<Customer>();

        return await GetCustomersByIdsAsync(query.ToArray());

    }

    #endregion

    #region Customer Notes

    /// <summary>
    /// Gets a customer note
    /// </summary>
    /// <param name="customerId"></param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the customer note
    /// </returns>
    public virtual async Task<CustomerNote> GetCustomerNoteByIdAsync(int customerId)
    {
        return await _customerNoteRepository.GetByIdAsync(customerId);
    }

    /// <summary>
    /// Gets a list notes of customer 
    /// </summary>
    /// <param name="customerId"></param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    public virtual async Task<IList<CustomerNote>> GetCustomerNotesByCustomerId(int customerId)
    {
        if (customerId == 0)
            return new List<CustomerNote>();

        var query = _customerNoteRepository.Table.Where(cn => cn.CustomerId == customerId);

        return await query.ToListAsync();
    }

    /// <summary>
    /// Formats the customer note text
    /// </summary>
    /// <param name="customerNote"></param>
    /// <returns>Formated text</returns>
    /// <exception cref="ArgumentNullException"></exception>
    public virtual string FormatCustomerNoteText(CustomerNote customerNote)
    {
        if (customerNote == null)
            throw new ArgumentNullException(nameof(customerNote));

        var text = customerNote.Note;

        if (string.IsNullOrEmpty(text))
            return string.Empty;

        text = HtmlHelper.FormatText(text, false, true, false, false, false, false);

        return text;
    }

    /// <summary>
    /// Insert a customer note
    /// </summary>
    /// <param name="customerNote"></param>
    /// <returns>A task that represents asynchronous operation</returns>
    public virtual async Task InsertCustomerNoteAsync(CustomerNote customerNote)
    {
        await _customerNoteRepository.InsertAsync(customerNote);
    }

    /// <summary>
    /// Deletes a customer note
    /// </summary>
    /// <param name="customerNote"></param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task DeleteCustomerNoteAsync(CustomerNote customerNote)
    {
        await _customerNoteRepository.DeleteAsync(customerNote);
    }

    public async Task<bool> HasCustomerNotes(int customerId)
    {
        var customerNotes = await GetCustomerNotesByCustomerId(customerId);

        return customerNotes.Any();
    }

    #endregion

    #endregion
}
