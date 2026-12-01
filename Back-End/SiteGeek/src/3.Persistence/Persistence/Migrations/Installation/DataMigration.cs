using Domain.Entities.Catalog;
using Domain.Entities.Common;
using Domain.Entities.Configuration;
using Domain.Entities.Customers;
using Domain.Entities.Directory;
using Domain.Entities.Localization;
using Domain.Entities.Logging;
using Domain.Entities.Media;
using Domain.Entities.Messages;
using Domain.Entities.Security;
using Domain.Entities.Shipping;
using Domain.Entities.Tasks;
using Domain.Interfaces.Persistence;
using FluentMigrator;
using Persistence.Mapping;
using Persistence.Migrations.Enums;
using SharedKernel.Defaults;
using SharedKernel.Extensions.Data;
using SharedKernel.Helpers;
using System.Globalization;

namespace Persistence.Migrations.Installation;

[SiteGeekUpdateMigration("2025/05/30 12:00:00", "4.40", UpdateMigrationType.Data)]
public class DataMigration : Migration
{
    protected readonly ISiteGeekDataProvider _dataProvider;

    public DataMigration(ISiteGeekDataProvider dataProvider)
    {
        _dataProvider = dataProvider;
    }

    /// <summary>
    /// Collect the UP migration expressions
    /// </summary>
    public override void Up()
    {
        #region Update to 450

        //// new permission
        //if (!_dataProvider.GetTable<PermissionRecord>().Any(pr => string.Compare(pr.SystemName, "AccessProfiling", StringComparison.InvariantCultureIgnoreCase) == 0))
        //{
        //    var profilingPermission = _dataProvider.InsertEntity(
        //        new PermissionRecord
        //        {
        //            Name = "Public store. Access MiniProfiler results",
        //            SystemName = "AccessProfiling",
        //            Category = "PublicStore"
        //        }
        //    );

        //    //add it to the Admin role by default
        //    var adminRole = _dataProvider
        //        .GetTable<CustomerRole>()
        //        .FirstOrDefault(x => x.IsSystemRole && x.SystemName == SiteGeekCustomerDefaults.AdministratorsRoleName);

        //    _dataProvider.InsertEntity(
        //        new PermissionRecordCustomerRoleMapping
        //        {
        //            CustomerRoleId = adminRole.Id,
        //            PermissionRecordId = profilingPermission.Id
        //        }
        //    );
        //}

        var activityLogTypeTable = _dataProvider.GetTable<ActivityLogType>();

        //if (!activityLogTypeTable.Any(alt => string.Compare(alt.SystemKeyword, "AddNewSpecAttributeGroup", StringComparison.InvariantCultureIgnoreCase) == 0))
        //    _dataProvider.InsertEntity(
        //        new ActivityLogType
        //        {
        //            SystemKeyword = "AddNewSpecAttributeGroup",
        //            Enabled = true,
        //            Name = "Add a new specification attribute group"
        //        }
        //    );

        //if (!activityLogTypeTable.Any(alt => string.Compare(alt.SystemKeyword, "EditSpecAttributeGroup", StringComparison.InvariantCultureIgnoreCase) == 0))
        //    _dataProvider.InsertEntity(
        //        new ActivityLogType
        //        {
        //            SystemKeyword = "EditSpecAttributeGroup",
        //            Enabled = true,
        //            Name = "Edit a specification attribute group"
        //        }
        //    );

        //if (!activityLogTypeTable.Any(alt => string.Compare(alt.SystemKeyword, "DeleteSpecAttributeGroup", StringComparison.InvariantCultureIgnoreCase) == 0))
        //    _dataProvider.InsertEntity(
        //        new ActivityLogType
        //        {
        //            SystemKeyword = "DeleteSpecAttributeGroup",
        //            Enabled = true,
        //            Name = "Delete a specification attribute group"
        //        }
        //    );

        ////<MFA #475>
        //if (!_dataProvider.GetTable<PermissionRecord>().Any(pr => string.Compare(pr.SystemName, "ManageMultifactorAuthenticationMethods", StringComparison.InvariantCultureIgnoreCase) == 0))
        //{
        //    var multiFactorAuthenticationPermission = _dataProvider.InsertEntity(
        //        new PermissionRecord
        //        {
        //            Name = "Admin area. Manage Multi-factor Authentication Methods",
        //            SystemName = "ManageMultifactorAuthenticationMethods",
        //            Category = "Configuration"
        //        }
        //    );

        //    //add it to the Admin role by default
        //    var adminRole = _dataProvider
        //        .GetTable<CustomerRole>()
        //        .FirstOrDefault(x => x.IsSystemRole && x.SystemName == SiteGeekCustomerDefaults.AdministratorsRoleName);

        //    _dataProvider.InsertEntity(
        //        new PermissionRecordCustomerRoleMapping
        //        {
        //            CustomerRoleId = adminRole.Id,
        //            PermissionRecordId = multiFactorAuthenticationPermission.Id
        //        }
        //    );
        //}
        ////</MFA #475>

        //// add message template
        //if (!_dataProvider.GetTable<MessageTemplate>().Any(pr => string.Compare(pr.Name, MessageTemplateSystemNames.ShipmentReadyForPickupCustomerNotification, true) == 0))
        //{
        //    var messageTemplate = _dataProvider.InsertEntity(
        //        new MessageTemplate
        //        {
        //            Name = MessageTemplateSystemNames.ShipmentReadyForPickupCustomerNotification,
        //            Subject = "Your order has been %if (!%Order.IsCompletelyReadyForPickup%) partially endif%ready for pickup.",
        //            Body = $"<p>{Environment.NewLine}<a href=\"%Store.URL%\"> %Store.Name%</a>{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine}Hello %Order.CustomerFullName%!,{Environment.NewLine}<br />{Environment.NewLine}Good news! You order has been%if (!%Order.IsCompletelyReadyForPickup%) partially endif%ready for pickup.{Environment.NewLine}<br />{Environment.NewLine}Order Number: %Order.OrderNumber%{Environment.NewLine}<br />{Environment.NewLine}Order Details: <a href=\"%Order.OrderURLForCustomer%\" target=\"_blank\">%Order.OrderURLForCustomer%</a>{Environment.NewLine}<br />{Environment.NewLine}Date Ordered: %Order.CreatedOn%{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine}Billing Address{Environment.NewLine}<br />{Environment.NewLine}%Order.BillingFirstName% %Order.BillingLastName%{Environment.NewLine}<br />{Environment.NewLine}%Order.BillingAddress1%{Environment.NewLine}<br />{Environment.NewLine}%Order.BillingAddress2%{Environment.NewLine}<br />{Environment.NewLine}%Order.BillingCity% %Order.BillingZipPostalCode%{Environment.NewLine}<br />{Environment.NewLine}%Order.BillingStateProvince% %Order.BillingCountry%{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine}%if (%Order.Shippable%) Shipping Address{Environment.NewLine}<br />{Environment.NewLine}%Order.ShippingFirstName% %Order.ShippingLastName%{Environment.NewLine}<br />{Environment.NewLine}%Order.ShippingAddress1%{Environment.NewLine}<br />{Environment.NewLine}%Order.ShippingAddress2%{Environment.NewLine}<br />{Environment.NewLine}%Order.ShippingCity% %Order.ShippingZipPostalCode%{Environment.NewLine}<br />{Environment.NewLine}%Order.ShippingStateProvince% %Order.ShippingCountry%{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine}Shipping Method: %Order.ShippingMethod%{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine} endif% Products ready for pickup:{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine}%Shipment.Product(s)%{Environment.NewLine}</p>{Environment.NewLine}",
        //            IsActive = true,
        //            EmailAccountId = _dataProvider.GetTable<EmailAccount>().FirstOrDefault()?.Id ?? 0
        //        }
        //    );
        //}

        ////#5939
        //if (!_dataProvider.GetTable<PermissionRecord>().Any(pr => string.Compare(pr.SystemName, "SalesSummaryReport", StringComparison.InvariantCultureIgnoreCase) == 0))
        //{
        //    var salesSummaryReportPermission = _dataProvider.InsertEntity(
        //        new PermissionRecord
        //        {
        //            Name = "Admin area. Access sales summary report",
        //            SystemName = "SalesSummaryReport",
        //            Category = "Orders"
        //        }
        //    );

        //    //add it to the Admin role by default
        //    var adminRole = _dataProvider
        //         .GetTable<CustomerRole>()
        //        .FirstOrDefault(x => x.IsSystemRole && x.SystemName == SiteGeekCustomerDefaults.AdministratorsRoleName);

        //    _dataProvider.InsertEntity(
        //        new PermissionRecordCustomerRoleMapping
        //        {
        //            CustomerRoleId = adminRole.Id,
        //            PermissionRecordId = salesSummaryReportPermission.Id
        //        }
        //    );
        //}

        ////#6053
        //if (!_dataProvider.GetTable<PermissionRecord>().Any(pr => string.Compare(pr.SystemName, "ManageAppSettings", StringComparison.InvariantCultureIgnoreCase) == 0))
        //{
        //    var manageConnectionStringPermission = _dataProvider.InsertEntity(
        //        new PermissionRecord
        //        {
        //            Name = "Admin area. Manage App Settings",
        //            SystemName = "ManageAppSettings",
        //            Category = "Configuration"
        //        }
        //    );

        //    //add it to the Admin role by default
        //    var adminRole = _dataProvider
        //        .GetTable<CustomerRole>()
        //        .FirstOrDefault(x => x.IsSystemRole && x.SystemName == SiteGeekCustomerDefaults.AdministratorsRoleName);

        //    _dataProvider.InsertEntity(
        //        new PermissionRecordCustomerRoleMapping
        //        {
        //            CustomerRoleId = adminRole.Id,
        //            PermissionRecordId = manageConnectionStringPermission.Id
        //        }
        //    );
        //}

        #endregion

        #region Analyse update to 460

        //#6789 GenericAttribute was previously named CustomCustomerAttributes and not CustomCustomerAttributesXML
        var customCustomerAttributeName = "CustomCustomerAttributes";

        ////#4601 customer attribute values to customer table column values
        var attributeKeys = new[] { nameof(Customer.Firstname), nameof(Customer.Lastname), nameof(Customer.Gender),
            nameof(Customer.Company), nameof(Customer.StreetAddress), nameof(Customer.StreetAddress2), nameof(Customer.ZipPostalCode),
            nameof(Customer.City), nameof(Customer.Phone), nameof(Customer.Fax), nameof(Customer.VatNumber),
            nameof(Customer.StateProvinceId), nameof(Customer.VatNumberStatusId), nameof(Customer.CurrencyId), nameof(Customer.LanguageId),
            nameof(Customer.DateOfBirth), customCustomerAttributeName };

        //var languages = _dataProvider.GetTable<Language>().ToList();
        var currencies = _dataProvider.GetTable<Currency>().ToList();
        var customerRole = _dataProvider.GetTable<CustomerRole>().FirstOrDefault(cr => cr.SystemName == SiteGeekCustomerDefaults.RegisteredRoleName);
        var customerRoleId = customerRole?.Id ?? 0;

        var query =
            from c in _dataProvider.GetTable<Customer>()
            join crm in _dataProvider.GetTable<CustomerCustomerRoleMapping>() on c.Id equals crm.CustomerId
            where !c.Deleted && (customerRoleId == 0 || crm.CustomerRoleId == customerRoleId)
            select c;

        var pageIndex = 0;
        var pageSize = 500;

        int castToInt(string value)
        {
            return int.TryParse(value, out var result) ? result : default;
        }

        string castToString(string value)
        {
            return value;
        }

        DateTime? castToDateTime(string value)
        {
            return DateTime.TryParseExact(value, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var dateOfBirth)
                ? dateOfBirth
                : default;
        }

        T getAttributeValue<T>(IList<GenericAttribute> attributes, string key, Func<string, T> castTo, int maxLength = 1000)
        {
            var str = CommonHelper.EnsureMaximumLength(attributes.FirstOrDefault(ga => ga.Key == key)?.Value, maxLength);

            return castTo(str);
        }

        var languages = _dataProvider.GetTable<Language>().ToList();

        while (true)
        {
            var customers = query.ToPagedListAsync(pageIndex++, pageSize).Result;

            if (!customers.Any())
                break;

            var customerIds = customers.Select(c => c.Id).ToList();
            var genericAttributes = _dataProvider.GetTable<GenericAttribute>()
                .Where(ga => ga.KeyGroup == nameof(Customer) && customerIds.Contains(ga.EntityId) && attributeKeys.Contains(ga.Key)).ToList();

            if (!genericAttributes.Any())
                continue;

            foreach (var customer in customers)
            {
                var customerAttributes = genericAttributes.Where(ga => ga.EntityId == customer.Id).ToList();
                if (!customerAttributes.Any())
                    continue;

                customer.Firstname = getAttributeValue(customerAttributes, nameof(Customer.Firstname), castToString);
                customer.Lastname = getAttributeValue(customerAttributes, nameof(Customer.Lastname), castToString);
                //customer.Sex = getAttributeValue(customerAttributes, nameof(Customer.Gender), castToString);
                customer.Company = getAttributeValue(customerAttributes, nameof(Customer.Company), castToString);
                customer.StreetAddress = getAttributeValue(customerAttributes, nameof(Customer.StreetAddress), castToString);
                customer.StreetAddress2 = getAttributeValue(customerAttributes, nameof(Customer.StreetAddress2), castToString);
                customer.ZipPostalCode = getAttributeValue(customerAttributes, nameof(Customer.ZipPostalCode), castToString);
                customer.City = getAttributeValue(customerAttributes, nameof(Customer.City), castToString);
                //customer.County = getAttributeValue(customerAttributes, nameof(Customer.County), castToString);
                customer.Phone = getAttributeValue(customerAttributes, nameof(Customer.Phone), castToString);
                customer.Fax = getAttributeValue(customerAttributes, nameof(Customer.Fax), castToString);
                customer.VatNumber = getAttributeValue(customerAttributes, nameof(Customer.VatNumber), castToString);
                //customer.TimeZoneId = getAttributeValue(customerAttributes, nameof(Customer.TimeZoneId), castToString);
                //customer.CountryId = getAttributeValue(customerAttributes, nameof(Customer.CountryId), castToInt);
                customer.StateProvinceId = getAttributeValue(customerAttributes, nameof(Customer.StateProvinceId), castToInt);
                customer.VatNumberStatusId = getAttributeValue(customerAttributes, nameof(Customer.VatNumberStatusId), castToInt);
                customer.CurrencyId = currencies.FirstOrDefault(c => c.Id == getAttributeValue(customerAttributes, nameof(Customer.CurrencyId), castToInt))?.Id;
                customer.LanguageId = languages.FirstOrDefault(l => l.Id == getAttributeValue(customerAttributes, nameof(Customer.LanguageId), castToInt))?.Id;
                //customer.TaxDisplayTypeId = getAttributeValue(customerAttributes, nameof(Customer.TaxDisplayTypeId), castToInt);
                customer.DateOfBirth = getAttributeValue(customerAttributes, nameof(Customer.DateOfBirth), castToDateTime);

                //#6789
                if (string.IsNullOrEmpty(customer.CustomCustomerAttributesXML))
                    customer.CustomCustomerAttributesXML = getAttributeValue(customerAttributes, customCustomerAttributeName, castToString, int.MaxValue);
            }

            _dataProvider.UpdateEntities(customers);
            _dataProvider.BulkDeleteEntities(genericAttributes);
        }

        //#3777 new activity log types
        if (!activityLogTypeTable.Any(alt => string.Compare(alt.SystemKeyword, "ImportNewsLetterSubscriptions", StringComparison.InvariantCultureIgnoreCase) == 0))
            _dataProvider.InsertEntity(
                new ActivityLogType
                {
                    SystemKeyword = "ImportNewsLetterSubscriptions",
                    Enabled = true,
                    Name = "Newsletter subscriptions were imported"
                }
            );

        if (!activityLogTypeTable.Any(alt => string.Compare(alt.SystemKeyword, "ExportCustomers", StringComparison.InvariantCultureIgnoreCase) == 0))
            _dataProvider.InsertEntity(
                new ActivityLogType
                {
                    SystemKeyword = "ExportCustomers",
                    Enabled = true,
                    Name = "Customers were exported"
                }
            );

        if (!activityLogTypeTable.Any(alt => string.Compare(alt.SystemKeyword, "ExportCategories", StringComparison.InvariantCultureIgnoreCase) == 0))
            _dataProvider.InsertEntity(
                new ActivityLogType
                {
                    SystemKeyword = "ExportCategories",
                    Enabled = true,
                    Name = "Categories were exported"
                }
            );

        if (!activityLogTypeTable.Any(alt => string.Compare(alt.SystemKeyword, "ExportManufacturers", StringComparison.InvariantCultureIgnoreCase) == 0))
            _dataProvider.InsertEntity(
                new ActivityLogType
                {
                    SystemKeyword = "ExportManufacturers",
                    Enabled = true,
                    Name = "Manufacturers were exported"
                }
            );

        if (!activityLogTypeTable.Any(alt => string.Compare(alt.SystemKeyword, "ExportProducts", StringComparison.InvariantCultureIgnoreCase) == 0))
            _dataProvider.InsertEntity(
                new ActivityLogType
                {
                    SystemKeyword = "ExportProducts",
                    Enabled = true,
                    Name = "Products were exported"
                }
            );

        if (!activityLogTypeTable.Any(alt => string.Compare(alt.SystemKeyword, "ExportOrders", StringComparison.InvariantCultureIgnoreCase) == 0))
            _dataProvider.InsertEntity(
                new ActivityLogType
                {
                    SystemKeyword = "ExportOrders",
                    Enabled = true,
                    Name = "Orders were exported"
                }
            );

        if (!activityLogTypeTable.Any(alt => string.Compare(alt.SystemKeyword, "ExportStates", StringComparison.InvariantCultureIgnoreCase) == 0))
            _dataProvider.InsertEntity(
                new ActivityLogType
                {
                    SystemKeyword = "ExportStates",
                    Enabled = true,
                    Name = "States were exported"
                }
            );

        if (!activityLogTypeTable.Any(alt => string.Compare(alt.SystemKeyword, "ExportNewsLetterSubscriptions", StringComparison.InvariantCultureIgnoreCase) == 0))
            _dataProvider.InsertEntity(
                new ActivityLogType
                {
                    SystemKeyword = "ExportNewsLetterSubscriptions",
                    Enabled = true,
                    Name = "Newsletter subscriptions were exported"
                }
            );

        //#5809
        if (!_dataProvider.GetTable<ScheduleTask>().Any(st => string.Compare(st.Type, "SiteGeek.Services.Gdpr.DeleteInactiveCustomersTask, SiteGeek.Services", StringComparison.InvariantCultureIgnoreCase) == 0))
        {
            var _ = _dataProvider.InsertEntity(
                new ScheduleTask
                {
                    Name = "Delete inactive customers (GDPR)",
                    //24 hours
                    Seconds = 86400,
                    Type = "SiteGeek.Services.Gdpr.DeleteInactiveCustomersTask, SiteGeek.Services",
                    Enabled = false,
                    StopOnError = false
                }
            );
        }

        //#5607
        if (!_dataProvider.GetTable<PermissionRecord>().Any(pr => string.Compare(pr.SystemName, "EnableMultiFactorAuthentication", StringComparison.InvariantCultureIgnoreCase) == 0))
        {
            var multifactorAuthenticationPermissionRecord = _dataProvider.InsertEntity(
                new PermissionRecord
                {
                    SystemName = "EnableMultiFactorAuthentication",
                    Name = "Security. Enable Multi-factor authentication",
                    Category = "Security"
                }
            );

            var forceMultifactorAuthentication = _dataProvider.GetTable<Setting>()
                    .FirstOrDefault(s =>
                        string.Compare(s.Name, "MultiFactorAuthenticationSettings.ForceMultifactorAuthentication", StringComparison.InvariantCultureIgnoreCase) == 0 &&
                        string.Compare(s.Value, "True", StringComparison.InvariantCultureIgnoreCase) == 0)
                is not null;

            var customerRoles = _dataProvider.GetTable<CustomerRole>();
            if (!forceMultifactorAuthentication)
                customerRoles = customerRoles.Where(cr => cr.SystemName == SiteGeekCustomerDefaults.AdministratorsRoleName || cr.SystemName == SiteGeekCustomerDefaults.RegisteredRoleName);

            foreach (var role in customerRoles.ToList())
            {
                _dataProvider.InsertEntity(
                    new PermissionRecordCustomerRoleMapping
                    {
                        CustomerRoleId = role.Id,
                        PermissionRecordId = multifactorAuthenticationPermissionRecord.Id
                    }
                );
            }
        }

        //#3651
        if (!_dataProvider.GetTable<MessageTemplate>().Any(mt => string.Compare(mt.Name, MessageTemplateSystemNames.OrderProcessingCustomerNotification, StringComparison.InvariantCultureIgnoreCase) == 0))
        {
            var _ = _dataProvider.InsertEntity(
                new MessageTemplate
                {
                    Name = MessageTemplateSystemNames.OrderProcessingCustomerNotification,
                    Subject = "%Store.Name%. Your order is processing",
                    Body = $"<p>{Environment.NewLine}<a href=\"%Store.URL%\">%Store.Name%</a>{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine}Hello %Order.CustomerFullName%,{Environment.NewLine}<br />{Environment.NewLine}Your order is processing. Below is the summary of the order.{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine}Order Number: %Order.OrderNumber%{Environment.NewLine}<br />{Environment.NewLine}Order Details: <a target=\"_blank\" href=\"%Order.OrderURLForCustomer%\">%Order.OrderURLForCustomer%</a>{Environment.NewLine}<br />{Environment.NewLine}Date Ordered: %Order.CreatedOn%{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine}Billing Address{Environment.NewLine}<br />{Environment.NewLine}%Order.BillingFirstName% %Order.BillingLastName%{Environment.NewLine}<br />{Environment.NewLine}%Order.BillingAddress1%{Environment.NewLine}<br />{Environment.NewLine}%Order.BillingAddress2%{Environment.NewLine}<br />{Environment.NewLine}%Order.BillingCity% %Order.BillingZipPostalCode%{Environment.NewLine}<br />{Environment.NewLine}%Order.BillingStateProvince% %Order.BillingCountry%{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine}%if (%Order.Shippable%) Shipping Address{Environment.NewLine}<br />{Environment.NewLine}%Order.ShippingFirstName% %Order.ShippingLastName%{Environment.NewLine}<br />{Environment.NewLine}%Order.ShippingAddress1%{Environment.NewLine}<br />{Environment.NewLine}%Order.ShippingAddress2%{Environment.NewLine}<br />{Environment.NewLine}%Order.ShippingCity% %Order.ShippingZipPostalCode%{Environment.NewLine}<br />{Environment.NewLine}%Order.ShippingStateProvince% %Order.ShippingCountry%{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine}Shipping Method: %Order.ShippingMethod%{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine} endif% %Order.Product(s)%{Environment.NewLine}</p>{Environment.NewLine}",
                    IsActive = false,
                    EmailAccountId = _dataProvider.GetTable<EmailAccount>().FirstOrDefault()?.Id ?? 0
                }
            );
        }

        //#6395
        var paRange = _dataProvider.GetTable<ProductAvailabilityRange>().FirstOrDefault(par => string.Compare(par.Name, "2 week", StringComparison.InvariantCultureIgnoreCase) == 0);
        if (paRange is not null)
        {
            paRange.Name = "2 weeks";
            _dataProvider.UpdateEntity(paRange);
        }

        #endregion

        #region Update to 470

        //#5312 new activity log type
        if (!activityLogTypeTable.Any(alt =>
                string.Compare(alt.SystemKeyword, "ImportCustomers", StringComparison.InvariantCultureIgnoreCase) ==
                0))
            _dataProvider.InsertEntity(
                new ActivityLogType
                {
                    SystemKeyword = "ImportCustomers",
                    Enabled = true,
                    Name = "Customers were imported"
                }
            );

        //6660 new activity log type for update plugin
        if (!activityLogTypeTable.Any(alt =>
                string.Compare(alt.SystemKeyword, "UpdatePlugin", StringComparison.InvariantCultureIgnoreCase) ==
                0))
            _dataProvider.InsertEntity(
                new ActivityLogType { SystemKeyword = "UpdatePlugin", Enabled = true, Name = "Update a plugin" }
            );

        //1934

        pageSize = 500;
        var productAttributeCombinationTableName = nameof(ProductAttributeCombination);

        var pac = Schema.Table(productAttributeCombinationTableName);
        var columnName = "PictureId";

        if (pac.Column(columnName).Exists())
        {
#pragma warning disable CS0618
            var combinationQuery =
                from c in _dataProvider.GetTable<ProductAttributeCombination>()
                join p in _dataProvider.GetTable<Picture>() on c.PictureId equals p.Id
                select c;
#pragma warning restore CS0618

            pageIndex = 0;

            while (true)
            {
                var combinations = combinationQuery.ToPagedListAsync(pageIndex, pageSize).Result;

                if (!combinations.Any())
                    break;

                //#pragma warning disable CS0618
                //                foreach (var combination in combinations)
                //                {
                //                    if (!combination.PictureId == null)
                //                        continue;

                //                    _dataProvider.InsertEntity(new ProductAttributeCombinationPicture
                //                    {
                //                        PictureId = combination.PictureId.Value,
                //                        ProductAttributeCombinationId = combination.Id
                //                    });

                //                    combination.PictureId = null;
                //                }
                //#pragma warning restore CS0618

                _dataProvider.UpdateEntitiesAsync(combinations);

                pageIndex++;
            }
        }

        var productAttributeValueTableName = nameof(ProductAttributeValue);
        var pav = Schema.Table(productAttributeValueTableName);

        if (pav.Column(columnName).Exists())
        {
#pragma warning disable CS0618
            var valueQuery =
                from c in _dataProvider.GetTable<ProductAttributeValue>()
                join p in _dataProvider.GetTable<Picture>() on c.PictureId equals p.Id
                select c;
#pragma warning restore CS0618

            pageIndex = 0;

            while (true)
            {
                var values = valueQuery.ToPagedListAsync(pageIndex, pageSize).Result;

                if (!values.Any())
                    break;

                //#pragma warning disable CS0618
                //                foreach (var value in values)
                //                {
                //                    if (!value.PictureId.HasValue)
                //                        continue;

                //                    _dataProvider.InsertEntity(new ProductAttributeValuePicture
                //                    {
                //                        PictureId = value.PictureId.Value,
                //                        ProductAttributeValueId = value.Id
                //                    });

                //                    value.PictureId = null;
                //                }
                //#pragma warning restore CS0618

                _dataProvider.UpdateEntitiesAsync(values);

                pageIndex++;
            }
        }

        // new permission
        if (_dataProvider.GetTable<PermissionRecord>().Any(pr => string.Compare(pr.SystemName, "AccessProfiling", StringComparison.InvariantCultureIgnoreCase) == 0))
        {
            _dataProvider.BulkDeleteEntitiesAsync<PermissionRecord>(pr => pr.SystemName == "AccessProfiling");
        }

        //#6890
        var productTableName = NameCompatibilityManager.GetTableName(typeof(Product));

        //remove column
        //var isTelecommunicationsOrBroadcastingOrElectronicServicesColumnName = "IsTelecommunicationsOrBroadcastingOrElectronicServices";
        //if (Schema.Table(productTableName).Column(isTelecommunicationsOrBroadcastingOrElectronicServicesColumnName).Exists())
        //    Delete.Column(isTelecommunicationsOrBroadcastingOrElectronicServicesColumnName).FromTable(productTableName);

        //New message template
        //if (!_dataProvider.GetTable<MessageTemplate>().Any(st => string.Compare(st.Name, MessageTemplateSystemNames.DeleteCustomerRequestStoreOwnerNotification, StringComparison.InvariantCultureIgnoreCase) == 0))
        //{
        //    var eaGeneral = _dataProvider.GetTable<EmailAccount>().FirstOrDefault() ?? throw new Exception("Default email account cannot be loaded");
        //    _dataProvider.InsertEntity(new MessageTemplate()
        //    {
        //        Name = MessageTemplateSystemNames.DeleteCustomerRequestStoreOwnerNotification,
        //        Subject = "%Store.Name%. New request to delete customer (GDPR)",
        //        Body = $"%Customer.Email% has requested account deletion. You can consider this in the admin area.",
        //        IsActive = true,
        //        EmailAccountId = eaGeneral.Id
        //    });
        //}

        //#7031
        //var emailAccountTableName = nameof(EmailAccount);
        //var credentialsColumnName = "UseDefaultCredentials";

        //if (Schema.Table(emailAccountTableName).Column(credentialsColumnName).Exists())
        //{
        //    var emailAccounts = _dataProvider.GetTable<EmailAccount>().ToList();
        //    foreach (var item in emailAccounts)
        //    {
        //        if (!string.IsNullOrEmpty(item.Username))
        //            item.EmailAuthenticationMethod = EmailAuthenticationMethod.Login;
        //    }

        //    _dataProvider.UpdateEntities(emailAccounts);

        //    //remove column
        //    Delete.Column(credentialsColumnName).FromTable(emailAccountTableName);
        //}

        #endregion

        #region Update to 480

        //#7108 New message template
        //if (!_dataProvider.GetTable<MessageTemplate>().Any(st => string.Compare(st.Name, MessageTemplateSystemNames.OrderCancelledVendorNotification, StringComparison.InvariantCultureIgnoreCase) == 0))
        //{
        //    var eaGeneral = _dataProvider.GetTable<EmailAccount>().FirstOrDefault() ?? throw new Exception("Default email account cannot be loaded");
        //    _dataProvider.InsertEntity(new MessageTemplate()
        //    {
        //        Name = MessageTemplateSystemNames.OrderCancelledVendorNotification,
        //        Subject = "%Store.Name%. Order #%Order.OrderNumber% cancelled",
        //        Body = $"<p>{Environment.NewLine}<a href=\"%Store.URL%\">%Store.Name%</a>{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine}Order #%Order.OrderNumber% has been cancelled.{Environment.NewLine}<br />{Environment.NewLine}Customer: %Order.CustomerFullName%,{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine}Order Number: %Order.OrderNumber%{Environment.NewLine}<br />{Environment.NewLine}Date Ordered: %Order.CreatedOn%{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine}%Order.Product(s)%{Environment.NewLine}</p>{Environment.NewLine}",
        //        IsActive = true,
        //        EmailAccountId = eaGeneral.Id
        //    });
        //}

        //#5898
        //if (!_dataProvider.GetTable<MessageTemplate>().Any(st => string.Compare(st.Name, MessageTemplateSystemNames.QuantityBelowVendorNotification, StringComparison.InvariantCultureIgnoreCase) == 0))
        //{
        //    var eaGeneral = _dataProvider.GetTable<EmailAccount>().FirstOrDefault() ?? throw new Exception("Default email account cannot be loaded");
        //    _dataProvider.InsertEntity(new MessageTemplate()
        //    {
        //        Name = MessageTemplateSystemNames.QuantityBelowVendorNotification,
        //        Subject = "%Store.Name%. Quantity below notification. %Product.Name%\"",
        //        Body = $"<p>{Environment.NewLine}<a href=\"%Store.URL%\">%Store.Name%</a>{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine}%Product.Name% (ID: %Product.ID%) low quantity.{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine}Quantity: %Product.StockQuantity%{Environment.NewLine}<br />{Environment.NewLine}</p>{Environment.NewLine}",
        //        IsActive = true,
        //        EmailAccountId = eaGeneral.Id
        //    });
        //}

        //if (!_dataProvider.GetTable<MessageTemplate>().Any(st => string.Compare(st.Name, MessageTemplateSystemNames.QuantityBelowAttributeCombinationVendorNotification, StringComparison.InvariantCultureIgnoreCase) == 0))
        //{
        //    var eaGeneral = _dataProvider.GetTable<EmailAccount>().FirstOrDefault() ?? throw new Exception("Default email account cannot be loaded");
        //    _dataProvider.InsertEntity(new MessageTemplate()
        //    {
        //        Name = MessageTemplateSystemNames.QuantityBelowAttributeCombinationVendorNotification,
        //        Subject = "%Store.Name%. Quantity below notification. %Product.Name%\"",
        //        Body = $"<p>{Environment.NewLine}<a href=\"%Store.URL%\">%Store.Name%</a>{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine}%Product.Name% (ID: %Product.ID%) low quantity.{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine}Quantity: %Product.StockQuantity%{Environment.NewLine}<br />{Environment.NewLine}</p>{Environment.NewLine}",
        //        IsActive = true,
        //        EmailAccountId = eaGeneral.Id
        //    });
        //}

        #endregion
    }

    public override void Down()
    {
        //add the downgrade logic if necessary 
    }
}