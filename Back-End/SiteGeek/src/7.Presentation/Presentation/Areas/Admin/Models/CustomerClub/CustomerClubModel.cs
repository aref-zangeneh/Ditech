using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.CustomerClub
{
    /// <summary>
    /// Represents a customer club model
    /// </summary>
    public partial record CustomerClubModel : BaseSiteGeekEntityModel
    {
        #region Ctor

        public CustomerClubModel()
        {
            Customer = new CustomerClubCustomerModel();
            Items = new List<CustomerClubItem>();
        }

        #endregion

        #region Properties

        [SiteGeekResourceDisplayName("Admin.CustomerClub.CustomerClub.Fields.PhoneNumber")]
        public string PhoneNumber { get; set; }

        [SiteGeekResourceDisplayName("Admin.CustomerClub.CustomerClub.Fields.OrderTotal")]
        public decimal OrderTotal { get; set; }
        [SiteGeekResourceDisplayName("Admin.CustomerClub.CustomerClub.Fields.TotalDiscount")]
        public decimal TotalDiscount { get; set; }

        [SiteGeekResourceDisplayName("Admin.CustomerClub.CustomerClub.Fields.TotalItems")]
        public int TotalItems { get; set; }

        [SiteGeekResourceDisplayName("Admin.CustomerClub.CustomerClub.Fields.CustomerId")]
        public CustomerClubCustomerModel Customer { get; set; }

        [SiteGeekResourceDisplayName("Admin.CustomerClub.CustomerClub.Fields.DiscountValue")]
        public decimal DiscountValue { get; set; }


        [SiteGeekResourceDisplayName("Admin.CustomerClub.CustomerClub.Fields.CreatedTime")]
        public string FormatedCreatedTime { get; set; }

        [SiteGeekResourceDisplayName("Admin.CustomerClub.CustomerClub.Fields.WarehouseName")]
        public WarehouseModel Warehouse { get; set; }

        [SiteGeekResourceDisplayName("Admin.CustomerClub.CustomerClub.Fields.RecievedPoints")]
        public int RecievedPoints { get; set; }

        public List<CustomerClubItem> Items { get; set; }

        public string Details { get; set; }

        public bool HasCustomerNotes { get; set; }

        public int? CreatedBy { get; set; }

        #endregion

        #region Nested classes

        public partial record CustomerClubCustomerModel : BaseSiteGeekModel
        {
            [SiteGeekResourceDisplayName("Admin.CustomerClub.CustomerClub.Customer.Id")]
            public int Id { get; set; }

            [SiteGeekResourceDisplayName("Admin.CustomerClub.CustomerClub.Customer.PhoneNumber")]
            public string PhoneNumber { get; set; }

            [SiteGeekResourceDisplayName("Admin.CustomerClub.CustomerClub.Customer.FullName")]
            public string FullName { get; set; }
            [SiteGeekResourceDisplayName("Admin.CustomerClub.CustomerClub.Customer.Point")]
            public int Point { get; set; }
            [SiteGeekResourceDisplayName("Admin.CustomerClub.CustomerClub.Customer.Level")]
            public string State { get; set; }

        }

        public partial record WarehouseModel
        {
            [SiteGeekResourceDisplayName("Admin.CustomerClub.CustomerClub.Warehouse.Id")]
            public int Id { get; set; }

            [SiteGeekResourceDisplayName("Admin.CustomerClub.CustomerClub.Warehouse.Name")]
            public string Name { get; set; }
        }

        public partial record CustomerClubItem : BaseSiteGeekModel
        {
            public int Id { get; set; }
            public int ProductId { get; set; }
            [SiteGeekResourceDisplayName("Admin.CustomerClub.CustomerClub.product.name")]
            public string ProductName { get; set; }
            public string? CustomCode { get; set; }
            public int Quantity { get; set; }
            public string ImageUrl { get; set; }

        }

        #endregion
    }
}