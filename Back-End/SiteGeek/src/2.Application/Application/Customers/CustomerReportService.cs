using Application.Configuration;
using Application.Customers.Interfaces;
using Application.Helpers;
using Domain.Entities.Common;
using Domain.Entities.Customers;
using Domain.Entities.Directory;
using Domain.Entities.Orders;
using Domain.Entities.Orders.Enums;
using Domain.Entities.Payments.Enums;
using Domain.Entities.Shipping.Enums;
using Domain.Interfaces.Persistence;
using Domain.ReportLine.Customers;
using SharedKernel;
using SharedKernel.Defaults;
using SharedKernel.Enums;
using SharedKernel.Extensions.Data;

namespace Application.Customers;

/// <summary>
/// Customer report service
/// </summary>
public partial class CustomerReportService : ICustomerReportService
{
    #region Fields

    private readonly ICustomerService _customerService;
    private readonly IDateTimeHelper _dateTimeHelper;
    private readonly IRepository<Customer> _customerRepository;
    private readonly IRepository<Order> _orderRepository;
    private readonly IRepository<Address> _addressRepository;
    private readonly IRepository<StateProvince> _stateProvinceRepository;
    private readonly ISettingService _settingService;
    private readonly IRepository<CustomerCustomerRoleMapping> _customerCustomerRoleMappingRepository;



    #endregion

    #region Ctor

    public CustomerReportService(ICustomerService customerService,
        IDateTimeHelper dateTimeHelper,
        IRepository<Customer> customerRepository,
        IRepository<Order> orderRepository,
        IRepository<CustomerCustomerRoleMapping> customerCustomerRoleMappingRepository,
        IRepository<Address> addressRepository,
        IRepository<StateProvince> stateProvinceRepository,
        ISettingService settingService)
    {
        _customerService = customerService;
        _dateTimeHelper = dateTimeHelper;
        _customerRepository = customerRepository;
        _orderRepository = orderRepository;
        _addressRepository = addressRepository;
        _stateProvinceRepository = stateProvinceRepository;
        _settingService = settingService;
        _customerCustomerRoleMappingRepository = customerCustomerRoleMappingRepository;

    }

    #endregion

    #region Methods

    /// <summary>
    /// Get best customers
    /// </summary>
    /// <param name="createdFromUtc">Order created date from (UTC); null to load all records</param>
    /// <param name="createdToUtc">Order created date to (UTC); null to load all records</param>
    /// <param name="os">Order status; null to load all records</param>
    /// <param name="ps">Order payment status; null to load all records</param>
    /// <param name="ss">Order shipment status; null to load all records</param>
    /// <param name="orderBy">1 - order by order total, 2 - order by number of orders</param>
    /// <param name="pageIndex">Page index</param>
    /// <param name="pageSize">Page size</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the report
    /// </returns>
    public virtual async Task<IPagedList<BestCustomerReportLine>> GetBestCustomersReportAsync(DateTime? createdFromUtc,
        DateTime? createdToUtc, OrderStatus? os, PaymentStatus? ps, ShippingStatus? ss, OrderByEnum orderBy,
        int pageIndex = 0, int pageSize = 214748364, int? billingCityId = 0, int? billingProvinceId = 0)
    {
        int? orderStatusId = null;
        if (os.HasValue)
            orderStatusId = (int)os.Value;

        int? paymentStatusId = null;
        if (ps.HasValue)
            paymentStatusId = (int)ps.Value;

        var adminRoleSetting = await _settingService.GetSettingAsync("adminsetting.setcustomerroles.customerreportbynumberoforders");
        var adminRoleIdsArrayToSanitize = new List<int>();
        if (!string.IsNullOrWhiteSpace(adminRoleSetting?.Value))
        {
            adminRoleIdsArrayToSanitize = adminRoleSetting.Value
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(s => int.TryParse(s.Trim(), out var id) ? (int?)id : null)
                .Where(id => id.HasValue)
                .Select(id => id.Value)
                .ToList();
        }
        int? shippingStatusId = null;
        if (ss.HasValue)
            shippingStatusId = (int)ss.Value;
        var query1 = from c in _customerRepository.Table
                     join o in _orderRepository.Table on c.Id equals o.CustomerId
                     join a in _addressRepository.Table on o.BillingAddressId equals a.Id
                     join ccrm in _customerCustomerRoleMappingRepository.Table on c.Id equals ccrm.CustomerId
                     where (!createdFromUtc.HasValue || createdFromUtc.Value <= o.CreatedOnUtc) &&
                     (!createdToUtc.HasValue || createdToUtc.Value >= o.CreatedOnUtc) &&
                     (!orderStatusId.HasValue || orderStatusId == o.OrderStatusId) &&
                     (!paymentStatusId.HasValue || paymentStatusId == o.PaymentStatusId) &&
                     (!shippingStatusId.HasValue || shippingStatusId == o.ShippingStatusId) &&
                     (billingCityId == 0 || billingCityId == a.CityId) &&
                     (billingProvinceId == 0 || billingProvinceId == a.StateProvinceId) &&
                     !_customerCustomerRoleMappingRepository.Table
                     .Where(role => ccrm.CustomerId == role.CustomerId)
                     .Any(role => adminRoleIdsArrayToSanitize.Contains(role.CustomerRoleId)) &&
                     !o.Deleted &&
                     !c.Deleted
                     select new { c, o, a };

        var query2 = from coa in query1
                     group coa by coa.c.Id into g
                     select new
                     {
                         CustomerId = g.Key,
                         OrderTotal = g.Sum(x => x.o.OrderTotal),
                         OrderCount = g.Count(),
                         ProvinceName = (from sp in _stateProvinceRepository.Table
                                         where sp.Id == g.First().a.StateProvinceId
                                         select sp.Name).FirstOrDefault(),
                         CityName = g.Select(x => x.a.City).FirstOrDefault(),
                     };
        query2 = orderBy switch
        {
            OrderByEnum.OrderByQuantity => query2.OrderByDescending(x => x.OrderCount),
            OrderByEnum.OrderByTotalAmount => query2.OrderByDescending(x => x.OrderTotal),
            _ => throw new ArgumentException("Wrong orderBy parameter", nameof(orderBy)),
        };
        var tmp = await query2.ToPagedListAsync(pageIndex, pageSize);
        return new PagedList<BestCustomerReportLine>(tmp.Select(x => new BestCustomerReportLine
        {
            CustomerId = x.CustomerId,
            OrderTotal = x.OrderTotal,
            OrderCount = x.OrderCount,
            ProvinceName = x.ProvinceName,
            CityName = x.CityName
        }).ToList(),
            tmp.PageIndex, tmp.PageSize, tmp.TotalCount);
    }

    /// <summary>
    /// Gets a report of customers registered in the last days
    /// </summary>
    /// <param name="days">Customers registered in the last days</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the number of registered customers
    /// </returns>
    public virtual async Task<int> GetRegisteredCustomersReportAsync(int days)
    {
        var date = (await _dateTimeHelper.ConvertToUserTimeAsync(DateTime.Now)).AddDays(-days);

        var registeredCustomerRole = await _customerService.GetCustomerRoleBySystemNameAsync(SiteGeekCustomerDefaults.RegisteredRoleName);
        if (registeredCustomerRole == null)
            return 0;

        return (await _customerService.GetAllCustomersAsync(
            date,
            customerRoleIds: new[] { registeredCustomerRole.Id })).Count;
    }


    public virtual async Task<IPagedList<Customer>> GetCustomersWithNoOrder(DateTime? createdFromUtc = null, DateTime? createdToUtc = null,
        string email = null, string username = null, int pageIndex = 0, int pageSize = int.MaxValue)
    {
        var orderCustomers = (from o in _orderRepository.Table select o.CustomerId).Distinct();
        var customers = await _customerRepository.GetAllPagedAsync(query =>
        {
            query = query.Where(c => !orderCustomers.Contains(c.Id));
            if (createdFromUtc.HasValue)
                query = query.Where(c => createdFromUtc.Value <= c.CreatedOnUtc);
            if (createdToUtc.HasValue)
                query = query.Where(c => createdToUtc.Value >= c.CreatedOnUtc);

            query = query.Where(c => !c.Deleted);

            query = query.Join(_customerCustomerRoleMappingRepository.Table, x => x.Id, y => y.CustomerId,
                    (x, y) => new { Customer = x, Mapping = y })
                .Where(z => z.Mapping.CustomerRoleId != 4)
                .Select(z => z.Customer)
                .Distinct();


            if (!string.IsNullOrWhiteSpace(email))
                query = query.Where(c => c.Email.Contains(email));
            if (!string.IsNullOrWhiteSpace(username))
                query = query.Where(c => c.Username.Contains(username));

            query = query.OrderByDescending(c => c.CreatedOnUtc);

            return query;
        }, pageIndex, pageSize);

        return customers;
    }


    #endregion
}
