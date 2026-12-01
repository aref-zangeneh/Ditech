using Domain.Entities.Affiliates;
using Domain.Entities.Attachments;
using Domain.Entities.BasicInfo;
using Domain.Entities.Catalog;
using Domain.Entities.Common;
using Domain.Entities.Configuration;
using Domain.Entities.Customers;
using Domain.Entities.Directory;
using Domain.Entities.Discounts;
using Domain.Entities.Festival;
using Domain.Entities.Gdpr;
using Domain.Entities.Guaranties;
using Domain.Entities.JCarousel;
using Domain.Entities.Localization;
using Domain.Entities.Logging;
using Domain.Entities.Mapping;
using Domain.Entities.Media;
using Domain.Entities.MegaMenu;
using Domain.Entities.Messages;
using Domain.Entities.OneTimePassword;
using Domain.Entities.Orders;
using Domain.Entities.Payments;
using Domain.Entities.PickupInSStore;
using Domain.Entities.ProductRibbons;
using Domain.Entities.SaleOfTheDay;
using Domain.Entities.Scheduling;
using Domain.Entities.Security;
using Domain.Entities.Seo;
using Domain.Entities.Shipping;
using Domain.Entities.Slider;
using Domain.Entities.SmartProductCollections;
using Domain.Entities.SmartSEO;
using Domain.Entities.Stores;
using Domain.Entities.Tasks;
using Domain.Entities.Tax;
using Domain.Entities.Topics;
using Domain.Entities.Vendors;
using Domain.Entities.Wallet;
using FluentMigrator;
using Persistence.Extensions;
using Persistence.Migrations.Enums;

namespace Persistence.Migrations.Installation;

[SiteGeekSchemaMigration("2025/09/21 21:05:00:2551771", "SiteGeek.Persistence base schema", MigrationProcessType.Installation)]
public class SchemaMigration : ForwardOnlyMigration
{
    /// <summary>
    /// Collect the UP migration expressions
    /// <remarks>
    /// We use an explicit table creation order instead of an automatic one
    /// due to problems creating relationships between tables
    /// </remarks>
    /// </summary>
    public override void Up()
    {
        #region Commented code

        //Create.TableFor<Country>();
        //Create.TableFor<ProductAttributeCombinationPicture>();
        //Create.TableFor<StoreMapping>();
        //Create.TableFor<BlogPost>();
        //Create.TableFor<BlogComment>();
        //Create.TableFor<ShippingMethodCountryMapping>();
        //Create.TableFor<Video>();
        //Create.TableFor<ProductVideo>();
        //Create.TableFor<PrivateMessage>();
        //Create.TableFor<ForumGroup>();
        //Create.TableFor<Forum>();
        //Create.TableFor<ForumTopic>();
        //Create.TableFor<ForumPost>();
        //Create.TableFor<ForumPostVote>();
        //Create.TableFor<ForumSubscription>();
        //Create.TableFor<NewsItem>();
        //Create.TableFor<NewsComment>();
        //Create.TableFor<Poll>();
        //Create.TableFor<PollAnswer>();
        //Create.TableFor<PollVotingRecord>();
        //Create.TableFor<DiscountStateProvinceMapping>();
        //Create.TableFor<ShippingOption>();

        #endregion

        Create.TableFor<AddressAttribute>();
        Create.TableFor<AddressAttributeValue>();
        Create.TableFor<GenericAttribute>();
        Create.TableFor<SearchTerm>();
        Create.TableFor<Currency>();
        Create.TableFor<MeasureDimension>();
        Create.TableFor<MeasureWeight>();
        Create.TableFor<StateProvince>();
        Create.TableFor<City>();
        Create.TableFor<Zone>();
        Create.TableFor<Address>();
        Create.TableFor<Affiliate>();
        Create.TableFor<Language>();
        Create.TableFor<CustomerAttribute>();
        Create.TableFor<CustomerAttributeValue>();
        Create.TableFor<Customer>();
        Create.TableFor<CustomerPassword>();
        Create.TableFor<CustomerAddressMapping>();
        Create.TableFor<ExternalAuthenticationRecord>();
        Create.TableFor<CheckoutAttribute>();
        Create.TableFor<CheckoutAttributeValue>();
        Create.TableFor<ReturnRequestAction>();
        Create.TableFor<ProductAttribute>();
        Create.TableFor<PredefinedProductAttributeValue>();
        Create.TableFor<ProductTag>();
        Create.TableFor<Product>();
        Create.TableFor<CustomerRole>();
        Create.TableFor<CustomerCustomerRoleMapping>();
        Create.TableFor<ProductTemplate>();
        Create.TableFor<BackInStockSubscription>();
        Create.TableFor<RelatedProduct>();

        //// FK for ProductId1 (CASCADE)
        //Create.ForeignKey("FK_RelatedProduct_ProductId1_Product_Id")
        //    .FromTable("RelatedProduct").ForeignColumn("ProductId1")
        //    .ToTable("Product").PrimaryColumn("Id")
        //    .OnDelete(Rule.Cascade).OnUpdate(Rule.Cascade);

        //// FK for ProductId2 (NO CASCADE to avoid multiple paths)
        //Create.ForeignKey("FK_RelatedProduct_ProductId2_Product_Id")
        //    .FromTable("RelatedProduct").ForeignColumn("ProductId2")
        //    .ToTable("Product").PrimaryColumn("Id")
        //    .OnDelete(Rule.None).OnUpdate(Rule.None);

        Create.TableFor<ReviewType>();
        Create.TableFor<SpecificationAttributeGroup>();
        Create.TableFor<SpecificationAttribute>();
        Create.TableFor<ProductAttributeCombination>();
        Create.TableFor<ProductAttributeMapping>();
        Create.TableFor<ProductAttributeValue>();
        Create.TableFor<Order>();
        Create.TableFor<OrderItem>();
        Create.TableFor<ReturnRequest>();
        Create.TableFor<ReturnRequestReason>();
        Create.TableFor<RewardPointsHistory>();
        Create.TableFor<GiftCard>();
        Create.TableFor<GiftCardUsageHistory>();
        Create.TableFor<OrderNote>();
        Create.TableFor<RecurringPayment>();
        Create.TableFor<RecurringPaymentHistory>();
        Create.TableFor<ShoppingCartItem>();
        Create.TableFor<Store>();
        Create.TableFor<LocaleStringResource>();
        Create.TableFor<LocalizedProperty>();
        Create.TableFor<Category>();
        Create.TableFor<CategoryTemplate>();
        Create.TableFor<ProductCategory>();
        Create.TableFor<CrossSellProduct>();

        //// One cascade is okay
        //Create.ForeignKey("FK_CrossSellProduct_ProductId1_Product_Id")
        //    .FromTable("CrossSellProduct").ForeignColumn("ProductId1")
        //    .ToTable("Product").PrimaryColumn("Id")
        //    .OnDelete(Rule.Cascade).OnUpdate(Rule.Cascade);

        //// The second FK must NOT cascade
        //Create.ForeignKey("FK_CrossSellProduct_ProductId2_Product_Id")
        //    .FromTable("CrossSellProduct").ForeignColumn("ProductId2")
        //    .ToTable("Product").PrimaryColumn("Id")
        //    .OnDelete(Rule.None).OnUpdate(Rule.None);

        Create.TableFor<Manufacturer>();
        Create.TableFor<ManufacturerTemplate>();
        Create.TableFor<ProductManufacturer>();
        Create.TableFor<ProductProductTagMapping>();
        Create.TableFor<ProductReview>();
        Create.TableFor<ProductAttributeValuePicture>();
        Create.TableFor<ProductReviewHelpfulness>();
        Create.TableFor<ProductReviewReviewTypeMapping>();
        Create.TableFor<SpecificationAttributeOption>();
        Create.TableFor<ProductSpecificationAttribute>();
        Create.TableFor<TierPrice>();
        Create.TableFor<Warehouse>();
        Create.TableFor<DeliveryDate>();
        Create.TableFor<ProductAvailabilityRange>();
        Create.TableFor<Shipment>();
        Create.TableFor<ShipmentItem>();
        Create.TableFor<ShippingMethod>();
        Create.TableFor<ProductWarehouseInventory>();
        Create.TableFor<StockQuantityHistory>();
        Create.TableFor<Download>();
        Create.TableFor<Picture>();
        Create.TableFor<PictureBinary>();
        Create.TableFor<ProductPicture>();
        Create.TableFor<Setting>();
        Create.TableFor<Discount>();
        Create.TableFor<DiscountCategoryMapping>();
        Create.TableFor<DiscountProductMapping>();
        Create.TableFor<DiscountRequirement>();
        Create.TableFor<DiscountUsageHistory>();
        Create.TableFor<DiscountManufacturerMapping>();
        Create.TableFor<GdprConsent>();
        Create.TableFor<GdprLog>();
        Create.TableFor<ActivityLogType>();
        Create.TableFor<ActivityLog>();
        Create.TableFor<Log>();
        Create.TableFor<Campaign>();
        Create.TableFor<EmailAccount>();
        Create.TableFor<MessageTemplate>();
        Create.TableFor<NewsLetterSubscription>();
        Create.TableFor<QueuedEmail>();
        Create.TableFor<AclRecord>();
        Create.TableFor<PermissionRecord>();
        Create.TableFor<PermissionRecordCustomerRoleMapping>();
        Create.TableFor<UrlRecord>();
        Create.TableFor<ScheduleTask>();
        Create.TableFor<TaxCategory>();
        Create.TableFor<TopicTemplate>();
        Create.TableFor<Topic>();
        Create.TableFor<Vendor>();
        Create.TableFor<VendorAttribute>();
        Create.TableFor<VendorAttributeValue>();
        Create.TableFor<VendorNote>();
        Create.TableFor<Attachment>();
        Create.TableFor<AttachmentCategory>();
        Create.TableFor<AttachmentDownload>();
        Create.TableFor<BasePageRibbon>();
        Create.TableFor<BasicInformation>();
        Create.TableFor<Carousel>();
        Create.TableFor<CategoryPageRibbon>();
        Create.TableFor<CustomerClub>();
        Create.TableFor<CustomerClubDiscountRange>();
        Create.TableFor<CustomerClubItem>();
        Create.TableFor<CustomerClubLevel>();
        Create.TableFor<DiscountSkuMapping>();
        Create.TableFor<EntityMapping>();
        Create.TableFor<EntityWidgetMapping>();
        Create.TableFor<Festival>();
        Create.TableFor<FestivalItem>();
        Create.TableFor<FileExtensionImage>();
        Create.TableFor<GiftProduct>();
        Create.TableFor<Guaranty>();
        Create.TableFor<Menu>();
        Create.TableFor<MenuItem>();
        Create.TableFor<OtpCode>();
        Create.TableFor<PaymentMethodCategoryProduct>();
        Create.TableFor<PaymentTransaction>();
        Create.TableFor<PickupPoint>();
        Create.TableFor<ProductPageRibbon>();
        Create.TableFor<ProductRibbon>();
        Create.TableFor<ProductsGroup>();
        Create.TableFor<ProductsGroupItem>();
        Create.TableFor<QueuedSMS>();
        Create.TableFor<RibbonPicture>();
        Create.TableFor<SEOTemplate>();
        Create.TableFor<SMSAccount>();
        Create.TableFor<SMSTemplate>();
        Create.TableFor<SaleOfTheDayOffer>();
        Create.TableFor<Schedule>();
        Create.TableFor<ShippingByWeightByTotalRecord>();
        Create.TableFor<ShippingMethodCategoryProduct>();
        Create.TableFor<Slide>();
        Create.TableFor<Slider>();
        Create.TableFor<SpecificationAttributeCategory>();
        Create.TableFor<StorePickupPoint>();
        Create.TableFor<UrlRedirect>();
        Create.TableFor<WalletHistory>();
        Create.TableFor<CustomerRecommendation>();
        Create.TableFor<StoreMapping>();
        Create.TableFor<CustomerNote>();
    }
}