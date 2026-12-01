using Domain.Entities.Catalog.Enums;
using Framework.Models;
using Framework.Mvc.ModelBinding;
using Presentation.Areas.Admin.Models.Common;
using System.ComponentModel.DataAnnotations;

namespace Presentation.Areas.Admin.Models.Vendors
{
    /// <summary>
    /// Represents a vendor model
    /// </summary>
    public partial record VendorModel : BaseSiteGeekEntityModel, ILocalizedModel<VendorLocalizedModel>
    {
        #region Ctor

        public VendorModel()
        {
            if (PageSize < 1)
                PageSize = 5;

            Address = new AddressModel();
            VendorAttributes = new List<VendorAttributeModel>();
            Locales = new List<VendorLocalizedModel>();
            AssociatedCustomers = new List<VendorAssociatedCustomerModel>();
            VendorNoteSearchModel = new VendorNoteSearchModel();
        }

        #endregion

        #region Properties

        [SiteGeekResourceDisplayName("Admin.Vendors.Fields.Name")]
        public string Name { get; set; }

        [DataType(DataType.EmailAddress)]
        [SiteGeekResourceDisplayName("Admin.Vendors.Fields.Email")]
        public string Email { get; set; }

        [SiteGeekResourceDisplayName("Admin.Vendors.Fields.Description")]
        public string Description { get; set; }

        [UIHint("Picture")]
        [SiteGeekResourceDisplayName("Admin.Vendors.Fields.Picture")]
        public int PictureId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Vendors.Fields.AdminComment")]
        public string AdminComment { get; set; }

        public AddressModel Address { get; set; }

        [SiteGeekResourceDisplayName("Admin.Vendors.Fields.Active")]
        public bool Active { get; set; }

        [SiteGeekResourceDisplayName("Admin.Vendors.Fields.DisplayOrder")]
        public int DisplayOrder { get; set; }

        [SiteGeekResourceDisplayName("Admin.Vendors.Fields.MetaKeywords")]
        public string MetaKeywords { get; set; }

        [SiteGeekResourceDisplayName("Admin.Vendors.Fields.MetaDescription")]
        public string MetaDescription { get; set; }

        [SiteGeekResourceDisplayName("Admin.Vendors.Fields.MetaTitle")]
        public string MetaTitle { get; set; }

        [SiteGeekResourceDisplayName("Admin.Vendors.Fields.SeName")]
        public string SeName { get; set; }

        [SiteGeekResourceDisplayName("Admin.Vendors.Fields.PageSize")]
        public int PageSize { get; set; }

        [SiteGeekResourceDisplayName("Admin.Vendors.Fields.AllowCustomersToSelectPageSize")]
        public bool AllowCustomersToSelectPageSize { get; set; }

        [SiteGeekResourceDisplayName("Admin.Vendors.Fields.PageSizeOptions")]
        public string PageSizeOptions { get; set; }

        [SiteGeekResourceDisplayName("Admin.Vendors.Fields.PriceRangeFiltering")]
        public bool PriceRangeFiltering { get; set; }

        [SiteGeekResourceDisplayName("Admin.Vendors.Fields.PriceFrom")]
        public decimal PriceFrom { get; set; }

        [SiteGeekResourceDisplayName("Admin.Vendors.Fields.PriceTo")]
        public decimal PriceTo { get; set; }

        [SiteGeekResourceDisplayName("Admin.Vendors.Fields.ManuallyPriceRange")]
        public bool ManuallyPriceRange { get; set; }

        public List<VendorAttributeModel> VendorAttributes { get; set; }

        public IList<VendorLocalizedModel> Locales { get; set; }

        [SiteGeekResourceDisplayName("Admin.Vendors.Fields.AssociatedCustomerEmails")]
        public IList<VendorAssociatedCustomerModel> AssociatedCustomers { get; set; }

        //vendor notes
        [SiteGeekResourceDisplayName("Admin.Vendors.VendorNotes.Fields.Note")]
        public string AddVendorNoteMessage { get; set; }

        public VendorNoteSearchModel VendorNoteSearchModel { get; set; }

        public string PrimaryStoreCurrencyCode { get; set; }

        #endregion

        #region Nested classes

        public partial record VendorAttributeModel : BaseSiteGeekEntityModel
        {
            public VendorAttributeModel()
            {
                Values = new List<VendorAttributeValueModel>();
            }

            public string Name { get; set; }

            public bool IsRequired { get; set; }

            /// <summary>
            /// Default value for textboxes
            /// </summary>
            public string DefaultValue { get; set; }

            public AttributeControlType AttributeControlType { get; set; }

            public IList<VendorAttributeValueModel> Values { get; set; }
        }

        public partial record VendorAttributeValueModel : BaseSiteGeekEntityModel
        {
            public string Name { get; set; }

            public bool IsPreSelected { get; set; }
        }

        #endregion
    }

    public partial record VendorLocalizedModel : ILocalizedLocaleModel
    {
        public int LanguageId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Vendors.Fields.Name")]
        public string Name { get; set; }

        [SiteGeekResourceDisplayName("Admin.Vendors.Fields.Description")]
        public string Description { get; set; }

        [SiteGeekResourceDisplayName("Admin.Vendors.Fields.MetaKeywords")]
        public string MetaKeywords { get; set; }

        [SiteGeekResourceDisplayName("Admin.Vendors.Fields.MetaDescription")]
        public string MetaDescription { get; set; }

        [SiteGeekResourceDisplayName("Admin.Vendors.Fields.MetaTitle")]
        public string MetaTitle { get; set; }

        [SiteGeekResourceDisplayName("Admin.Vendors.Fields.SeName")]
        public string SeName { get; set; }
    }
}