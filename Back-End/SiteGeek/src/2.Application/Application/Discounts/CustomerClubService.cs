using Application.Catalog.Interfaces;
using Application.Configuration;
using Application.Customers.Interfaces;
using Application.Discounts.Interfaces;
using Application.Discounts.Requests;
using Application.Localization.Interfaces;
using Application.Logging;
using Application.Orders.Interfaces;
using Domain;
using Domain.Entities.Catalog;
using Domain.Entities.Customers;
using Domain.Entities.Discounts;
using Domain.Entities.Logging.Enums;
using Domain.Entities.Orders;
using Domain.Interfaces.Persistence;
using LinqToDB;
using SharedKernel;
using System.Text;
using System.Text.RegularExpressions;

namespace Application.Discounts
{
    /// <summary>
    /// Discount service
    /// </summary>
    public partial class CustomerClubService : ICustomerClubService
    {
        #region Fields

        private readonly IRepository<CustomerClub> _customerClubRepository;
        private readonly ICustomerService _customerService;
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly IManufacturerService _manufacturerService;
        private readonly IRepository<CustomerClubLevel> _customerClubLevelRepository;
        private readonly IRepository<CustomerClubItem> _customerClubItemRepository;
        private readonly IOrderReportService _orderReportService;
        private readonly IRepository<CustomerClubDiscountRange> _customerClubDiscountRangeRepository;
        private readonly IWorkContext _workContext;
        private readonly ISettingService _settingService;
        private readonly ILogger _logger;
        private readonly ICustomerActivityService _customerActivityService;
        private readonly ILocalizationService _localizationService;

        #endregion

        #region Ctor

        public CustomerClubService(IRepository<CustomerClub> customerClubRepository,
            ICustomerService customerService,
            IProductService productService,
            ICategoryService categoryService,
            IManufacturerService manufacturerService,
            IRepository<CustomerClubLevel> customerClubLevelRepository,
            IRepository<CustomerClubItem> customerClubItemRepository,
            IOrderReportService orderReportService,
            IRepository<CustomerClubDiscountRange> customerClubDiscountRangeRepository,
            IWorkContext workContext,
            ISettingService settingService,
            ILogger logger,
            ICustomerActivityService customerActivityService,
            ILocalizationService localizationService)
        {
            _customerClubRepository = customerClubRepository;
            _customerService = customerService;
            _productService = productService;
            _categoryService = categoryService;
            _manufacturerService = manufacturerService;
            _customerClubLevelRepository = customerClubLevelRepository;
            _customerClubItemRepository = customerClubItemRepository;
            _orderReportService = orderReportService;
            _customerClubDiscountRangeRepository = customerClubDiscountRangeRepository;
            _workContext = workContext;
            _settingService = settingService;
            _logger = logger;
            _customerActivityService = customerActivityService;
            _localizationService = localizationService;
        }

        #endregion

        #region Methods

        public virtual async Task<CustomerClub> GetCustomerClubByIdAsync(int CustomerClubId)
        {
            return await _customerClubRepository.FindAsync(CustomerClubId);
        }

        public async Task DeleteCustomerClubByIdAsync(CustomerClub CustomerClub)
        {
            await _customerClubRepository.DeleteAsync(CustomerClub);
        }

        public virtual async Task<IPagedList<CustomerClub>> SearchCustomerClubAsync(string phoneNumber, int[] warehouseIds, int[] levelIds, int? pagesize = Int32.MaxValue, int? pageindex = 0, DateTime? dateFrom = null, DateTime? dateTo = null, bool isNotSystem = false)
        {
            return await _customerClubRepository.GetAllPagedAsync(query =>
            {
                var _dateFrom = dateFrom == null ? DateTime.UtcNow.AddMonths(-1) : dateFrom.Value;
                var _dateTo = dateTo == null ? DateTime.UtcNow : dateTo.Value;
                query = from cc in query
                        where !cc.Deleted
                        && cc.CreatedOnUtc >= _dateFrom
                        && cc.CreatedOnUtc <= _dateTo
                        select cc;

                if (!isNotSystem)
                {
                    query = from s in query
                            where s.Details != "SYSTEM"
                            && s.WarehouseId != 1
                            select s;
                }

                if (!string.IsNullOrEmpty(phoneNumber))
                    query = from s in query
                            where s.PhoneNumber == phoneNumber
                            select s;

                //if (warehouseIds.Any())
                //    query = from s in query
                //            where warehouseIds.Contains(s.WarehouseId)
                //            select s;

                if (warehouseIds.Any())
                {
                    // Check if there's only one '10000' id in the warehouseIds for getting all customer club records
                    if (warehouseIds.Count(id => id == 10000) == 1)
                    {
                        query = from s in query
                                select s;
                    }
                    else
                    {
                        query = from s in query
                                where warehouseIds.Contains(s.WarehouseId)
                                select s;
                    }
                }

                if (levelIds.Any())
                {
                    var customers = query.Select(c => c.CustomerId).Distinct();
                    var newCustolmerList = new List<int>();
                    foreach (var customer in customers)
                    {
                        var customerLevel = CalculateCustomerClubLevel(customer).Result;
                        if (levelIds.Contains(customerLevel.Id))
                            newCustolmerList.Add(customer);
                    }

                    query = from s in query
                            where newCustolmerList.Contains(s.CustomerId)
                            select s;
                }

                query = query.OrderByDescending(c => c.Id);
                return query;
            }, pageindex.Value, pagesize.Value);
        }

        public virtual async Task InsertCustomerClubAsync(CustomerClub customerClub)
        {
            var customer = await _customerService.GetCustomerByIdAsync(customerClub.CustomerId);
            customerClub.PhoneNumber = customer.Username;

            await _customerClubRepository.InsertAsync(customerClub);
        }

        /// <summary>
        /// Inserts a CustomerClub Item
        /// </summary>
        /// <param name="CustomerClubItem">CustomerClub Item</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public async Task InsertCustomerClubItemAsync(CustomerClubItem CustomerClubItem)
        {
            await _customerClubItemRepository.InsertAsync(CustomerClubItem);
        }

        /// <summary>
        /// Inserts a CustomerClub Discount Range
        /// </summary>
        /// <param name="discountRange">Discount Range Model</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public async Task InsertCustomerClubDiscountRange(CustomerClubDiscountRange discountRange)
        {
            await _customerClubDiscountRangeRepository.InsertAsync(discountRange);
        }

        /// <summary>
        /// Inserts a CustomerClub Discount Range
        /// </summary>
        /// <param name="discountRange">Discount Range Model</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public async Task RemoveCustomerClubDiscountRange(int Id)
        {
            var discountRange = await _customerClubDiscountRangeRepository.FindAsync(Id);
            await _customerClubDiscountRangeRepository.DeleteAsync(discountRange);
        }

        public async Task RemoveCustomerClub(CustomerClub customerClub)
        {
            if (customerClub == null)
                return;
            await _customerClubRepository.DeleteAsync(customerClub);
        }

        /// <summary>
        /// Updates a CustomerClub Item
        /// </summary>
        /// <param name="CustomerClubItem">CustomerClub Item</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public async Task UpdateCustomerClubItemAsync(CustomerClubItem CustomerClubItem)
        {
            await _customerClubItemRepository.UpdateAsync(CustomerClubItem);
        }

        public virtual async Task<IList<CustomerClubLevel>> AllCustomerClubLevel()
        {
            return _customerClubLevelRepository.GetAll();
        }

        /// <summary>
        /// Calculate current level of customer in customer club
        /// </summary>
        /// <param name="customerId">customer identifier</param>
        /// <returns>A task that represent the asynchronous operation</returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<CustomerClubLevel?> CalculateCustomerClubLevel(int customerId)
        {
            var query = from c in _customerClubRepository.Table
                        join ci in _customerClubItemRepository.Table
                            on c.Id equals ci.CustomerClubId
                        where !c.Deleted
                            && c.CustomerId == customerId
                        select ci;
            var totalPoints = 0;
            if (query.Any())
            {
                totalPoints = await query.SumAsync(c => c.ReceivedPoints);
            }
            else
                totalPoints = 0;
            var levels = await GetAllCustomerClubLevels();
            var currentLevel = levels.FirstOrDefault(c => c.PointsFrom <= totalPoints && c.PointsTo >= totalPoints);
            if (currentLevel == null)
                return null;
            return currentLevel;

        }

        /// <summary>
        /// Calculate current discount based on level
        /// </summary>
        /// <param name="customerId">customer identifier</param>
        /// <param name="price">value of price</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public async Task<decimal> CalculateDiscount(int customerId, List<CalculateCustomerClubDiscountRequest> requestedProducts, decimal totalValue)
        {
            bool ccActive = await _settingService.GetSettingByKeyAsync<bool>("CommonSettings.CustomerClubStatus");

            if (ccActive is false)
                return 0;

            var currentLevel = await CalculateCustomerClubLevel(customerId);
            decimal totalDiscount = 0;

            if (currentLevel == null)
                return totalDiscount;
            var ranges = await GetCustomerClubDiscountRangeAsync(currentLevel.Id);
            if (!ranges.Any())
                return totalDiscount;
            bool useTotalValue = requestedProducts.Any(c => c.ProductUnitPrice == 0);
            int cartItemsPoints = 0;
            int orderPoints = 0;
            decimal cartItemsValue = 0;
            if (useTotalValue)
            {
                foreach (var requestedProduct in requestedProducts)
                {
                    //Calculate product point
                    var productPoint = await CalculateReceivedPoints(requestedProduct.ProductId);

                    //If we have to only use order total value instead of total product unit prices
                    orderPoints += (productPoint * requestedProduct.ProductQuantity);
                }
                totalDiscount += CalculateDiscountByPointAndValue(orderPoints, totalValue, ranges);
                return totalDiscount;
            }
            else
            {
                foreach (var requestedProduct in requestedProducts)
                {
                    //Calculate product point
                    var productPoint = await CalculateReceivedPoints(requestedProduct.ProductId);

                    cartItemsPoints += (productPoint * requestedProduct.ProductQuantity);
                    cartItemsValue += (requestedProduct.ProductUnitPrice * requestedProduct.ProductQuantity);
                }
                totalDiscount += CalculateDiscountByPointAndValue(cartItemsPoints, cartItemsValue, ranges);
                return totalDiscount;
            }
        }

        protected virtual decimal CalculateDiscountByPointAndValue(int point, decimal value, List<CustomerClubDiscountRange> ranges)
        {
            decimal totalDiscount = 0;
            var targetRange = ranges.Where(c => c.From < point && point <= c.To)?.FirstOrDefault();
            if (targetRange == null)
                return totalDiscount;

            if (targetRange != null)
                totalDiscount = ((value * targetRange.DiscountPercentage) / 100);
            if (totalDiscount > targetRange.MaxDiscount)
                totalDiscount = targetRange.MaxDiscount;
            return totalDiscount;
        }

        static string FindMatchingFormula(string formulaString, decimal number)
        {
            if (string.IsNullOrEmpty(formulaString))
                return null;

            string[] formulaPairs = formulaString.Split('|');
            foreach (string formulaPair in formulaPairs)
            {
                string[] parts = formulaPair.Split(':');
                string range = parts[0];
                string formula = parts[1];

                if (IsNumberInRange(range, number))
                {
                    return formula;
                }
            }
            return null;
        }
        static bool IsNumberInRange(string range, decimal number)
        {
            Match match = Regex.Match(range, @"\[([\d.-]+)-([\d.-]+)\]");
            if (match.Success)
            {
                decimal lowerBound = decimal.Parse(match.Groups[1].Value);
                decimal upperBound = decimal.Parse(match.Groups[2].Value);

                return number >= lowerBound && number <= upperBound;
            }
            return false;
        }

        static double EvaluateExpression(string expression, Dictionary<string, decimal> variables)
        {
            // Replace variables with their values in the expression
            foreach (var variable in variables)
            {
                expression = expression.Replace(variable.Key, variable.Value.ToString());
            }

            // Remove spaces and sanitize the formula
            expression = SanitizeFormula(expression);

            // Use Shunting Yard algorithm to evaluate the expression
            Stack<double> values = new Stack<double>();
            Stack<char> operators = new Stack<char>();

            for (int i = 0; i < expression.Length; i++)
            {
                char c = expression[i];

                if (char.IsDigit(c) || c == '.')
                {
                    string num = c.ToString();
                    while (i + 1 < expression.Length && (char.IsDigit(expression[i + 1]) || expression[i + 1] == '.'))
                    {
                        num += expression[++i];
                    }
                    values.Push(double.Parse(num));
                }
                else if (c == '(')
                {
                    operators.Push(c);
                }
                else if (c == ')')
                {
                    while (operators.Peek() != '(')
                    {
                        values.Push(PerformOperation(operators.Pop(), values.Pop(), values.Pop()));
                    }
                    operators.Pop(); // Pop the '('
                }
                else if (IsOperator(c))
                {
                    while (operators.Count > 0 && Priority(operators.Peek()) >= Priority(c))
                    {
                        values.Push(PerformOperation(operators.Pop(), values.Pop(), values.Pop()));
                    }
                    operators.Push(c);
                }
            }

            while (operators.Count > 0)
            {
                values.Push(PerformOperation(operators.Pop(), values.Pop(), values.Pop()));
            }

            return values.Pop();
        }

        static bool IsOperator(char c)
        {
            return c == '+' || c == '-' || c == '*' || c == '/';
        }

        static int Priority(char op)
        {
            if (op == '+' || op == '-')
                return 1;
            if (op == '*' || op == '/')
                return 2;
            return 0;
        }

        static double PerformOperation(char op, double b, double a)
        {
            switch (op)
            {
                case '+':
                    return a + b;
                case '-':
                    return a - b;
                case '*':
                    return a * b;
                case '/':
                    return a / b;
                default:
                    throw new ArgumentException("Invalid operator");
            }
        }

        static string SanitizeFormula(string formula)
        {
            StringBuilder sanitizedFormula = new StringBuilder();
            foreach (char c in formula)
            {
                if (!char.IsWhiteSpace(c) && c != '\t' && c != '\n' && c != '\r')
                {
                    sanitizedFormula.Append(c);
                }
            }
            return sanitizedFormula.ToString();
        }

        /// <summary>
        /// Calculate current point of customer in customer club
        /// </summary>
        /// <param name="customerId">customer identifier</param>
        /// <returns>A task that represent the asynchronous operation</returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<int> CalculateCustomerClubPoints(int customerId)
        {
            var query = from ci in _customerClubItemRepository.Table
                        join c in _customerClubRepository.Table
                        on ci.CustomerClubId equals c.Id
                        where !c.Deleted
                        && c.CustomerId == customerId
                        select ci;
            return query.Any() ? await query.SumAsync(c => c.ReceivedPoints) : 0;
        }

        /// <summary>
        /// Get list of cc levels
        /// </summary>
        /// <returns>a task that represent the asynchronous operation</returns>

        public async Task<List<CustomerClubLevel>> GetAllCustomerClubLevels()
        {
            var query = from cl in _customerClubLevelRepository.Table
                        where cl.Deleted == false
                        select cl;
            return await query.ToListAsync();
        }

        public async Task<List<CustomerClubItem>> GetCustomerClubItemsByCustomerClubId(int customerClubId)
        {
            var query = from c in _customerClubItemRepository.Table where c.CustomerClubId == customerClubId select c;
            return await query.ToListAsync();
        }

        /// <summary>
        /// get customer club items by customer club identifires
        /// </summary>
        /// <param name="customerClubId">customer club identifiers</param>
        /// <returns></returns>
        public async Task<List<CustomerClubItem>> GetCustomerClubItemsByCustomerClubIds(int[] customerClubIds)
        {
            if (!customerClubIds.Any())
                return new List<CustomerClubItem>();

            var returnModel = new List<CustomerClubItem>();
            foreach (var itemId in customerClubIds)
            {
                returnModel.AddRange(await GetCustomerClubItemsByCustomerClubId(itemId));
            }

            return returnModel;
        }

        public async Task<CustomerClub> GetCustomerClubByCustomerId(int customerId)
        {
            var query = from cc in _customerClubRepository.Table
                        where cc.CustomerId == customerId &&
                        !cc.Deleted
                        select cc;
            if (!query.Any())
                return null;
            return await query.FirstOrDefaultAsync();
        }

        /// <summary>
        /// get customer club records by order id
        /// </summary>
        /// <param name="orderId"> order identifier</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public async Task<CustomerClub> GetCustomerClubByOrderId(int orderId)
        {
            var query = from cc in _customerClubRepository.Table
                        where cc.OrderId == orderId && !cc.Deleted
                        select cc;
            return query.Any() ? query.First() : null;
        }

        /// <summary>
        /// Calculate receive points based on customer Club
        /// </summary>
        /// <param name="customerClubId">Customer Club</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public async Task<int> CalculateReceivedPoints(int productId)
        {
            int c_point = 0;
            int m_point = 0;
            int points = 0;


            var product = await _productService.GetProductByIdAsync(productId);
            var p_point = product.CustomerClubPoint;
            if (p_point != 0)
            {
                points += p_point;
                return points;
            }
            var productCategory = await _categoryService.GetProductCategoriesByProductIdAsync(productId);
            var categories = await _categoryService.GetCategoriesByIdsAsync(productCategory.Select(c => c.CategoryId).ToArray());
            if (categories.Any(c => c.CustomerClubPoint > 0))
                c_point = categories.OrderByDescending(c => c.CustomerClubPoint).FirstOrDefault()!.CustomerClubPoint;

            if (c_point != 0)
            {
                points += c_point;
                return points;
            }
            var productManufacturer = await _manufacturerService.GetProductManufacturersByProductIdAsync(product.Id);
            var manufacturers = await _manufacturerService.GetManufacturersByIdsAsync(productManufacturer.Select(c => c.ManufacturerId).ToArray());

            if (manufacturers.Any(c => c.CustomerClubPoint > 0))
                m_point = manufacturers.OrderByDescending(c => c.CustomerClubPoint).FirstOrDefault()!.CustomerClubPoint;

            if (m_point != 0)
            {
                points += m_point;
            }

            return points;
        }

        /// <summary>
        /// Get customer club by customer username
        /// </summary>
        /// <param name="customerUsername"></param>
        /// <returns></returns>
        public async Task<CustomerClub> GetCustomeClubByCustomerUsernameAsync(string customerUsername)
        {
            var customer = await _customerService.GetCustomerByUsernameAsync(customerUsername);
            if (customer == null)
                return null;

            var query = from cc in _customerClubRepository.Table
                        where cc.CustomerId == customer.Id &&
                        !cc.Deleted
                        select cc;
            if (!query.Any())
                return null;
            return await query.FirstOrDefaultAsync();
        }

        public async Task<List<CustomerClubDiscountRange>> GetCustomerClubDiscountRangeAsync(int customerClubLevelId)
        {
            if (customerClubLevelId == 0)
                return new List<CustomerClubDiscountRange>();
            var query = from c in _customerClubDiscountRangeRepository.Table
                        where c.CustomerClubLevelId == customerClubLevelId
                        select c;
            if (!query.Any())
                return new List<CustomerClubDiscountRange>();

            query = query.OrderBy(d => d.Id);

            return await query.ToListAsync();

        }

        public async Task<CustomerClubLevel> GetCustomerClubLevelByIdAsync(int customerClubLevelId)
        {
            if (customerClubLevelId == 0)
                return new CustomerClubLevel();
            var query = from ccl in _customerClubLevelRepository.Table
                        where ccl.Id == customerClubLevelId
                        && !ccl.Deleted
                        select ccl;
            if (!query.Any())
                return new CustomerClubLevel();

            return await query.FirstOrDefaultAsync();
        }

        public async Task<bool> AddCustomerclubSystemRecord(Customer targetCustomer, int needPoints)
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            var SystemServerCustomerClubRecord = new CustomerClub()
            {
                CreatedBy = currentCustomer.Id,
                CustomerId = targetCustomer.Id,
                CreatedOnUtc = DateTime.UtcNow,
                Deleted = false,
                Details = "SYSTEM",
                OrderTotal = 1,
                TotalDiscount = 0,
                PhoneNumber = targetCustomer.Username,
                WarehouseId = 1
            };
            await InsertCustomerClubAsync(SystemServerCustomerClubRecord);
            int samplePointProductId = await _settingService.GetSettingByKeyAsync<int>("customerclub.product.sample.id");
            var SystemServerCustomerClubItemRecord = new CustomerClubItem()
            {
                CustomCode = "",
                CustomerClubId = SystemServerCustomerClubRecord.Id,
                ProductId = samplePointProductId,
                ProductQuantity = 1,
                ReceivedPoints = needPoints
            };
            await InsertCustomerClubItemAsync(SystemServerCustomerClubItemRecord);
            await _logger.InsertLogAsync(LogLevel.Information, "Customer Club SYSTEM record created",
                $"a new system record for customer club has been created to add {needPoints} for customer with ${targetCustomer.Username} phone number | cc id = {SystemServerCustomerClubRecord.Id}");
            return true;
        }

        public virtual async Task<IList<CustomerClub>> GetAllCustomerClubRecordsAsync()
        {
            var query = from cc in _customerClubRepository.Table
                        where !cc.Deleted
                        select cc;

            return await query.ToListAsync();
        }

        public virtual async Task<IList<CustomerClub>> GetAllRealCustomerClubRecordsAsync()
        {
            var query = from cc in _customerClubRepository.Table
                        where !cc.Deleted && !cc.Details.Contains("SYSTEM")
                        select cc;

            return await query.ToListAsync();
        }

        /// <summary>
        /// Updates a customer club level
        /// </summary>
        /// <param name="customerClubLevel"></param>
        /// <returns></returns>
        public async Task UpdateCustomerClubLevelAsync(CustomerClubLevel customerClubLevel)
        {
            await _customerClubLevelRepository.UpdateAsync(customerClubLevel);
        }


        public virtual async Task<IList<CustomerClub>> GetCustomerClubsByCustomerIdAsync(int customerId)
        {
            var query = from cc in _customerClubRepository.Table
                        where cc.CustomerId == customerId
                        && !cc.Deleted &&
                        !cc.Details.Contains("SYSTEM")
                        select cc;

            return await query.ToListAsync();
        }

        public virtual async Task<IList<CustomerClub>> GetTodayCustomerClubsAsync(DateTime? dateTo, DateTime? dateFrom)
        {
            DateTime _dateFrom = dateFrom.HasValue ? dateFrom.Value.Date.AddHours(0).AddMinutes(0).AddSeconds(0).AddMilliseconds(0) : DateTime.UtcNow.AddDays(-1);
            DateTime _dateTo = dateTo.HasValue ? dateTo.Value.Date.AddHours(23).AddMinutes(59).AddSeconds(0).AddMilliseconds(0) : DateTime.UtcNow;

            var query = from cc in _customerClubRepository.Table
                        join cci in _customerClubItemRepository.Table on cc.Id equals cci.CustomerClubId
                        where cci.ReceivedPoints > 0
                        && !cc.Deleted
                        && (cc.CreatedOnUtc > _dateFrom && cc.CreatedOnUtc < _dateTo)
                        select cc;

            if (!query.Any())
                return null;

            return await query.ToListAsync();
        }

        public virtual async Task DecreaseClubPointsOnOrderItemDeletion(Customer customer, OrderItem orderItem, int quantity = 0)
        {
            var product = await _productService.GetProductByIdAsync(orderItem.ProductId);
            if (product != null)
            {
                var points = 0;
                var productCCPoint = product.CustomerClubPoint;
                points += productCCPoint * quantity;
                await AddCustomerclubSystemRecord(customer, points * -1);
                await _customerActivityService.InsertActivityAsync("ReduceCustomerClubPoint"
                    , string.Format(
                        await _localizationService.GetResourceAsync(
                            "ActivityLog.ReduceCustomerClubPoint.ReducedCCPoint")
                        , !string.IsNullOrEmpty(points.ToString()) ? points.ToString() : ""));
            }

        }

        public virtual async Task IncreaseClubPointsOnOrderItemAddition(Customer customer, Product product, int quantity = 0)
        {
            if (product != null)
            {
                var points = 0;
                var productCCPoint = product.CustomerClubPoint;
                points += productCCPoint * quantity;
                await AddCustomerclubSystemRecord(customer, points);
                await _customerActivityService.InsertActivityAsync("IncreaseCustomerClubPoint"
                    , string.Format(
                        await _localizationService.GetResourceAsync(
                            "ActivityLog.IncreaseCustomerClubPoint.IncreasedCCPoint")
                        , !string.IsNullOrEmpty(points.ToString()) ? points.ToString() : ""));
            }
        }

        #endregion

    }
}