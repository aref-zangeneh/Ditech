using Framework.Mvc.Routing;

namespace Presentation.Infrastructure
{
    /// <summary>
    /// Represents provider that provided basic routes
    /// </summary>
    public partial class RouteProvider : BaseRouteProvider, IRouteProvider
    {
        #region Methods

        /// <summary>
        /// Register routes
        /// </summary>
        /// <param name="endpointRouteBuilder">Route builder</param>
        public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
        {
            //get language pattern
            //it's not needed to use language pattern in AJAX requests and for actions returning the result directly (e.g. file to download),
            //use it only for URLs of pages that the user can go to
            var lang = GetLanguageRoutePattern();

            //areas
            endpointRouteBuilder.MapControllerRoute(name: "areaRoute",
                pattern: $"{{area:exists}}/{{controller=Home}}/{{action=Index}}/{{id?}}");

            //home page
            //endpointRouteBuilder.MapControllerRoute(name: "Api",
            //			pattern: $"{lang}",
            //			defaults: "api/{controller}/{id=0}");


            //home page
            endpointRouteBuilder.MapControllerRoute(name: "Homepage",
                pattern: $"{lang}",
                defaults: new { controller = "Home", action = "Index" });

            //login
            endpointRouteBuilder.MapControllerRoute(name: "Login",
                pattern: $"{lang}/login/",
                defaults: new { controller = "Customer", action = "Login" });

            //login (language-agnostic fallback)
            endpointRouteBuilder.MapControllerRoute(name: "Login.NoLang",
                pattern: $"login",
                defaults: new { controller = "Customer", action = "Login" });

            // multi-factor verification digit code page
            endpointRouteBuilder.MapControllerRoute(name: "MultiFactorVerification",
                pattern: $"{lang}/multi-factor-verification/",
                defaults: new { controller = "Customer", action = "MultiFactorVerification" });

            //register
            endpointRouteBuilder.MapControllerRoute(name: "Register",
                pattern: $"{lang}/register/",
                defaults: new { controller = "Customer", action = "Register" });

            //SubmitValidation
            endpointRouteBuilder.MapControllerRoute(name: "SubmitValidation",
                pattern: $"{lang}/validatenumber/",
                defaults: new { controller = "Customer", action = "SubmitValidation" });

            //logout
            endpointRouteBuilder.MapControllerRoute(name: "Logout",
                pattern: $"{lang}/logout/",
                defaults: new { controller = "Customer", action = "Logout" });

            //shopping cart
            endpointRouteBuilder.MapControllerRoute(name: "ShoppingCart",
                pattern: $"{lang}/cart/",
                defaults: new { controller = "ShoppingCart", action = "Cart" });

            //estimate shipping (AJAX)
            endpointRouteBuilder.MapControllerRoute(name: "EstimateShipping",
                pattern: $"cart/estimateshipping",
                defaults: new { controller = "ShoppingCart", action = "GetEstimateShipping" });

            //wishlist
            endpointRouteBuilder.MapControllerRoute(name: "Wishlist",
                pattern: $"{lang}/wishlist/{{customerGuid?}}",
                defaults: new { controller = "ShoppingCart", action = "Wishlist" });

            //customer account links
            endpointRouteBuilder.MapControllerRoute(name: "CustomerInfo",
                pattern: $"{lang}/customer/info",
                defaults: new { controller = "Customer", action = "Info" });

            endpointRouteBuilder.MapControllerRoute(name: "CustomerAddresses",
                pattern: $"{lang}/customer/addresses",
                defaults: new { controller = "Customer", action = "Addresses" });

            endpointRouteBuilder.MapControllerRoute(name: "CustomerOrders",
                pattern: $"{lang}/order/history",
                defaults: new { controller = "Order", action = "CustomerOrders" });

            //contact us
            endpointRouteBuilder.MapControllerRoute(name: "ContactUs",
                pattern: $"{lang}/تماس-با-ما",
                defaults: new { controller = "Common", action = "ContactUs" });

            //product search
            endpointRouteBuilder.MapControllerRoute(name: "ProductSearch",
                pattern: $"{lang}/search/",
                defaults: new { controller = "Catalog", action = "Search" });

            //autocomplete search term (AJAX)
            endpointRouteBuilder.MapControllerRoute(name: "ProductSearchAutoComplete",
                pattern: $"catalog/searchtermautocomplete",
                defaults: new { controller = "Catalog", action = "SearchTermAutoComplete" });

            //change currency
            endpointRouteBuilder.MapControllerRoute(name: "ChangeCurrency",
                pattern: $"{lang}/changecurrency/{{customercurrency:min(0)}}",
                defaults: new { controller = "Common", action = "SetCurrency" });

            //change language
            endpointRouteBuilder.MapControllerRoute(name: "ChangeLanguage",
                pattern: $"{lang}/changelanguage/{{langid:min(0)}}",
                defaults: new { controller = "Common", action = "SetLanguage" });

            //change tax
            endpointRouteBuilder.MapControllerRoute(name: "ChangeTaxType",
                pattern: $"{lang}/changetaxtype/{{customertaxtype:min(0)}}",
                defaults: new { controller = "Common", action = "SetTaxType" });

            //recently viewed products
            endpointRouteBuilder.MapControllerRoute(name: "RecentlyViewedProducts",
                pattern: $"{lang}/recentlyviewedproducts/",
                defaults: new { controller = "Product", action = "RecentlyViewedProducts" });

            //new products
            endpointRouteBuilder.MapControllerRoute(name: "NewProducts",
                pattern: $"{lang}/newproducts/",
                defaults: new { controller = "Product", action = "NewProducts" });

            //compare products
            endpointRouteBuilder.MapControllerRoute(name: "CompareProducts",
                pattern: $"{lang}/compareproducts/",
                defaults: new { controller = "Product", action = "CompareProducts" });

            //product tags
            endpointRouteBuilder.MapControllerRoute(name: "ProductTagsAll",
                pattern: $"{lang}/producttag/all/",
                defaults: new { controller = "Catalog", action = "ProductTagsAll" });

            //manufacturers
            endpointRouteBuilder.MapControllerRoute(name: "ManufacturerList",
                pattern: $"{lang}/manufacturer/all/",
                defaults: new { controller = "Catalog", action = "ManufacturerAll" });

            //vendors
            endpointRouteBuilder.MapControllerRoute(name: "VendorList",
                pattern: $"{lang}/vendor/all/",
                defaults: new { controller = "Catalog", action = "VendorAll" });

            //add product to cart (without any attributes and options). used on catalog pages. (AJAX)
            endpointRouteBuilder.MapControllerRoute(name: "AddProductToCart-Catalog",
                pattern: $"addproducttocart/catalog/{{productId:min(0)}}/{{shoppingCartTypeId:min(0)}}/{{quantity:min(0)}}",
                defaults: new { controller = "ShoppingCart", action = "AddProductToCart_Catalog" });

            //add product to cart (with attributes and options). used on the product details pages. (AJAX)
            endpointRouteBuilder.MapControllerRoute(name: "AddProductToCart-Details",
                pattern: $"addproducttocart/details/{{productId:min(0)}}/{{shoppingCartTypeId:min(0)}}",
                defaults: new { controller = "ShoppingCart", action = "AddProductToCart_Details" });

            //comparing products (AJAX)
            endpointRouteBuilder.MapControllerRoute(name: "AddProductToCompare",
                pattern: $"compareproducts/add/{{productId:min(0)}}",
                defaults: new { controller = "Product", action = "AddProductToCompareList" });

            //SpecialOffer products
            endpointRouteBuilder.MapControllerRoute(name: "SpecialOffer",
                pattern: $"product/specialoffer/",
                defaults: new { controller = "Product", action = "SpecialOffer" });

            //product email a friend
            endpointRouteBuilder.MapControllerRoute(name: "ProductEmailAFriend",
                pattern: $"{lang}/productemailafriend/{{productId:min(0)}}",
                defaults: new { controller = "Product", action = "ProductEmailAFriend" });

            endpointRouteBuilder.MapControllerRoute(name: "Product",
                pattern: "product/{seName}",
                defaults: new { controller = "Product", action = "ProductTika" });

            //ProductTika
            endpointRouteBuilder.MapControllerRoute(name: "ProductTika2",
                pattern: $"FBP-{{productId}}",
                defaults: new { controller = "Product", action = "ProductTika2" });

            //endpointRouteBuilder.MapControllerRoute(name: "ProductTika2",
            //    pattern: $"product/{{seName}}",
            //    defaults: new { controller = "Product", action = "ProductTika2" });

            endpointRouteBuilder.MapControllerRoute(name: "Manufacturer",
                pattern: $"product_brand/{{seName}}",
                defaults: new { controller = "Catalog", action = "ManufacturerTika" });

            endpointRouteBuilder.MapControllerRoute(name: "Category",
                pattern: $"product-category/{{seName}}",
                defaults: new { controller = "Catalog", action = "CategoryTika" });

            endpointRouteBuilder.MapControllerRoute(name: "CategoryChild",
                pattern: $"product-category/{{parent}}/{{child}}",
                defaults: new { controller = "Catalog", action = "CategoryTikaChild" });


            //endpointRouteBuilder.MapControllerRoute(name: "ManufacturerTika",
            //    pattern: $"product-category/{{parent}}/{{child}}/{{secondchild}}",
            //    defaults: new { controller = "Catalog", action = "CategoryTika" });

            endpointRouteBuilder.MapControllerRoute(name: "ProductSeName",
                pattern: $"FBP-{{productId}}/{{seName}}",
                defaults: new { controller = "Product", action = "ProductDetails" });

            endpointRouteBuilder.MapControllerRoute(name: "ProductSocials",
                pattern: $"product/ProductSocials/{{productId}}",
                defaults: new { controller = "Product", action = "ProductSocials" });

            endpointRouteBuilder.MapControllerRoute(name: "Emalls",
                pattern: $"Emalls/",
                defaults: new { controller = "Product", action = "EmallsList" });

            //search product use api
            endpointRouteBuilder.MapControllerRoute(name: "SearchProductByName",
                            pattern: $"searchproductbyname/{{name}}",
                            defaults: new { controller = "Product", action = "SearchProductByName" });

            //reviews
            endpointRouteBuilder.MapControllerRoute(name: "ProductReviews",
                pattern: $"productreviews/{{productId}}",
                defaults: new { controller = "Product", action = "ProductReviews" });

            endpointRouteBuilder.MapControllerRoute(name: "CustomerProductReviews",
                pattern: $"{lang}/customer/productreviews",
                defaults: new { controller = "Product", action = "CustomerProductReviews" });

            endpointRouteBuilder.MapControllerRoute(name: "CustomerProductReviewsPaged",
                pattern: $"{lang}/customer/productreviews/page/{{pageNumber:min(0)}}",
                defaults: new { controller = "Product", action = "CustomerProductReviews" });

            //back in stock notifications (AJAX)
            endpointRouteBuilder.MapControllerRoute(name: "BackInStockSubscribePopup",
                pattern: $"backinstocksubscribe/{{productId:min(0)}}",
                defaults: new { controller = "BackInStockSubscription", action = "SubscribePopup" });

            endpointRouteBuilder.MapControllerRoute(name: "BackInStockSubscribeSend",
                pattern: $"backinstocksubscribesend/{{productId:min(0)}}",
                defaults: new { controller = "BackInStockSubscription", action = "SubscribePopupPOST" });

            endpointRouteBuilder.MapControllerRoute(name: "RepostPayment",
                pattern: $"repostpayment/{{orderId:Int}}",
                defaults: new { controller = "Order", action = "RePostPayment" });

            //downloads (file result)
            endpointRouteBuilder.MapControllerRoute(name: "GetSampleDownload",
                pattern: $"download/sample/{{productid:min(0)}}",
                defaults: new { controller = "Download", action = "Sample" });

            //checkout pages
            endpointRouteBuilder.MapControllerRoute(name: "Checkout",
                pattern: $"{lang}/checkout/",
                defaults: new { controller = "Checkout", action = "Index" });

            endpointRouteBuilder.MapControllerRoute(name: "CheckoutOnePage",
                pattern: $"{lang}/onepagecheckout/",
                defaults: new { controller = "Checkout", action = "OnePageCheckout" });

            endpointRouteBuilder.MapControllerRoute(name: "CheckoutShippingAddress",
                pattern: $"{lang}/checkout/shippingaddress",
                defaults: new { controller = "Checkout", action = "ShippingAddress" });

            endpointRouteBuilder.MapControllerRoute(name: "CheckoutSelectShippingAddress",
                pattern: $"{lang}/checkout/selectshippingaddress",
                defaults: new { controller = "Checkout", action = "SelectShippingAddress" });

            endpointRouteBuilder.MapControllerRoute(name: "CheckoutBillingAddress",
                pattern: $"{lang}/checkout/billingaddress",
                defaults: new { controller = "Checkout", action = "BillingAddress" });

            endpointRouteBuilder.MapControllerRoute(name: "CheckoutSelectBillingAddress",
                pattern: $"{lang}/checkout/selectbillingaddress",
                defaults: new { controller = "Checkout", action = "SelectBillingAddress" });

            endpointRouteBuilder.MapControllerRoute(name: "CheckoutShippingMethod",
                pattern: $"{lang}/checkout/shippingmethod",
                defaults: new { controller = "Checkout", action = "ShippingMethod" });

            endpointRouteBuilder.MapControllerRoute(name: "GetShoppingCartTotalCount",
                pattern: $"{lang}/checkout/GetShoppingCartTotalCount",
                defaults: new { controller = "Checkout", action = "GetShoppingCartTotalCount" });

            endpointRouteBuilder.MapControllerRoute(name: "SetCustomerCityId",
                pattern: $"{lang}/Customer/SetCustomerCityId/{{cityId}}",
                defaults: new { controller = "Customer", action = "SetCustomerCityId" });

            endpointRouteBuilder.MapControllerRoute(name: "CheckoutPaymentMethod",
                pattern: $"{lang}/checkout/paymentmethod",
                defaults: new { controller = "Checkout", action = "PaymentMethod" });

            endpointRouteBuilder.MapControllerRoute(name: "CheckoutPaymentInfo",
                pattern: $"{lang}/checkout/paymentinfo",
                defaults: new { controller = "Checkout", action = "PaymentInfo" });

            endpointRouteBuilder.MapControllerRoute(name: "CheckoutConfirm",
                pattern: $"{lang}/checkout/confirm",
                defaults: new { controller = "Checkout", action = "Confirm" });

            endpointRouteBuilder.MapControllerRoute(name: "CheckoutCompleted",
                pattern: $"{lang}/checkout/completed/{{orderId:int?}}",
                defaults: new { controller = "Checkout", action = "Completed" });

            //subscribe newsletters (AJAX)
            endpointRouteBuilder.MapControllerRoute(name: "SubscribeNewsletter",
                pattern: $"subscribenewsletter",
                defaults: new { controller = "Newsletter", action = "SubscribeNewsletter" });

            //email wishlist
            endpointRouteBuilder.MapControllerRoute(name: "EmailWishlist",
                pattern: $"{lang}/emailwishlist",
                defaults: new { controller = "ShoppingCart", action = "EmailWishlist" });

            //login page for checkout as guest
            endpointRouteBuilder.MapControllerRoute(name: "LoginCheckoutAsGuest",
                pattern: $"{lang}/login/checkoutasguest",
                defaults: new { controller = "Customer", action = "Login", checkoutAsGuest = true });

            //register result page
            endpointRouteBuilder.MapControllerRoute(name: "RegisterResult",
                pattern: $"{lang}/registerresult/{{resultId:min(0)}}",
                defaults: new { controller = "Customer", action = "RegisterResult" });

            endpointRouteBuilder.MapControllerRoute(name: "SetPassword",
                pattern: $"{lang}/setpassword/",
                defaults: new { controller = "Customer", action = "SetPassword" });

            //register
            endpointRouteBuilder.MapControllerRoute(name: "ConfirmSms",
                pattern: $"{lang}/confirmsms/",
                defaults: new { controller = "Customer", action = "ConfirmSms" });

            //check username availability (AJAX)
            endpointRouteBuilder.MapControllerRoute(name: "CheckUsernameAvailability",
                pattern: $"customer/checkusernameavailability",
                defaults: new { controller = "Customer", action = "CheckUsernameAvailability" });

            //passwordrecovery
            endpointRouteBuilder.MapControllerRoute(name: "PasswordRecovery",
                pattern: $"{lang}/passwordrecovery",
                defaults: new { controller = "Customer", action = "PasswordRecovery" });

            //password recovery confirmation
            endpointRouteBuilder.MapControllerRoute(name: "PasswordRecoveryConfirm",
                pattern: $"{lang}/passwordrecovery/confirm",
                defaults: new { controller = "Customer", action = "PasswordRecoveryConfirm" });

            //topics (AJAX)
            endpointRouteBuilder.MapControllerRoute(name: "TopicPopup",
                pattern: $"t-popup/{{SystemName}}",
                defaults: new { controller = "Topic", action = "TopicDetailsPopup" });

            //set review helpfulness (AJAX)
            endpointRouteBuilder.MapControllerRoute(name: "SetProductReviewHelpfulness",
                pattern: $"setproductreviewhelpfulness",
                defaults: new { controller = "Product", action = "SetProductReviewHelpfulness" });

            //customer account links
            endpointRouteBuilder.MapControllerRoute(name: "CustomerReturnRequests",
                pattern: $"{lang}/returnrequest/history",
                defaults: new { controller = "ReturnRequest", action = "CustomerReturnRequests" });

            endpointRouteBuilder.MapControllerRoute(name: "CustomerDownloadableProducts",
                pattern: $"{lang}/customer/downloadableproducts",
                defaults: new { controller = "Customer", action = "DownloadableProducts" });

            endpointRouteBuilder.MapControllerRoute(name: "CustomerBackInStockSubscriptions",
                pattern: $"{lang}/backinstocksubscriptions/manage/{{pageNumber:int?}}",
                defaults: new { controller = "BackInStockSubscription", action = "CustomerSubscriptions" });

            endpointRouteBuilder.MapControllerRoute(name: "CustomerRewardPoints",
                pattern: $"{lang}/rewardpoints/history",
                defaults: new { controller = "Order", action = "CustomerRewardPoints" });

            endpointRouteBuilder.MapControllerRoute(name: "CustomerRewardPointsPaged",
                pattern: $"{lang}/rewardpoints/history/page/{{pageNumber:min(0)}}",
                defaults: new { controller = "Order", action = "CustomerRewardPoints" });

            endpointRouteBuilder.MapControllerRoute(name: "CustomerChangePassword",
                pattern: $"{lang}/customer/changepassword",
                defaults: new { controller = "Customer", action = "ChangePassword" });

            endpointRouteBuilder.MapControllerRoute(name: "CustomerAvatar",
                pattern: $"{lang}/customer/avatar",
                defaults: new { controller = "Customer", action = "Avatar" });

            endpointRouteBuilder.MapControllerRoute(name: "AccountActivation",
                pattern: $"{lang}/customer/activation",
                defaults: new { controller = "Customer", action = "AccountActivation" });

            endpointRouteBuilder.MapControllerRoute(name: "EmailRevalidation",
                pattern: $"{lang}/customer/revalidateemail",
                defaults: new { controller = "Customer", action = "EmailRevalidation" });

            endpointRouteBuilder.MapControllerRoute(name: "CustomerAddressEdit",
                pattern: $"{lang}/customer/addressedit/{{addressId:min(0)}}",
                defaults: new { controller = "Customer", action = "AddressEdit" });


            endpointRouteBuilder.MapControllerRoute(name: "FillCustomerInformationPopup",
                pattern: $"customerinformation",
                defaults: new { controller = "Customer", action = "FillCustomerInformationPopup" });
            endpointRouteBuilder.MapControllerRoute(name: "FillLegalCustomerInformationPopup",
                pattern: $"legalcustomerinformation",
                defaults: new { controller = "Customer", action = "FillLegalCustomerInformationPopup" });

            endpointRouteBuilder.MapControllerRoute(name: "FillCustomerInformation",
                pattern: $"setcustomerinformation",
                defaults: new { controller = "Customer", action = "FillCustomerInformation" });

            endpointRouteBuilder.MapControllerRoute(name: "FillLegalCustomerInformation",
                pattern: $"setlegalcustomerinformation",
                defaults: new { controller = "Customer", action = "FillLegalCustomerInformation" });


            endpointRouteBuilder.MapControllerRoute(name: "CustomerAddressAdd",
                pattern: $"{lang}/customer/addressadd",
                defaults: new { controller = "Customer", action = "AddressAdd" });

            endpointRouteBuilder.MapControllerRoute(name: "CustomerMultiFactorAuthenticationProviderConfig",
                pattern: $"{lang}/customer/providerconfig",
                defaults: new { controller = "Customer", action = "ConfigureMultiFactorAuthenticationProvider" });

            //customer profile page
            endpointRouteBuilder.MapControllerRoute(name: "CustomerProfile",
                pattern: $"{lang}/profile/{{id:min(0)}}",
                defaults: new { controller = "Profile", action = "Index" });

            endpointRouteBuilder.MapControllerRoute(name: "CustomerProfilePaged",
                pattern: $"{lang}/profile/{{id:min(0)}}/page/{{pageNumber:min(0)}}",
                defaults: new { controller = "Profile", action = "Index" });

            //orders
            endpointRouteBuilder.MapControllerRoute(name: "OrderDetails",
                pattern: $"{lang}/orderdetails/{{orderId:min(0)}}",
                defaults: new { controller = "Order", action = "Details" });

            endpointRouteBuilder.MapControllerRoute(name: "ShipmentDetails",
                pattern: $"{lang}/orderdetails/shipment/{{shipmentId}}",
                defaults: new { controller = "Order", action = "ShipmentDetails" });

            endpointRouteBuilder.MapControllerRoute(name: "ReturnRequest",
                pattern: $"{lang}/returnrequest/{{orderId:min(0)}}",
                defaults: new { controller = "ReturnRequest", action = "ReturnRequest" });

            endpointRouteBuilder.MapControllerRoute(name: "ReOrder",
                pattern: $"{lang}/reorder/{{orderId:min(0)}}",
                defaults: new { controller = "Order", action = "ReOrder" });

            //pdf invoice (file result)
            endpointRouteBuilder.MapControllerRoute(name: "GetOrderPdfInvoice",
                pattern: $"orderdetails/pdf/{{orderId}}",
                defaults: new { controller = "Order", action = "GetPdfInvoice" });

            endpointRouteBuilder.MapControllerRoute(name: "PrintOrderDetails",
                pattern: $"{lang}/orderdetails/print/{{orderId}}",
                defaults: new { controller = "Order", action = "PrintOrderDetails" });

            //order downloads (file result)
            endpointRouteBuilder.MapControllerRoute(name: "GetDownload",
                pattern: $"download/getdownload/{{orderItemId:guid}}/{{agree?}}",
                defaults: new { controller = "Download", action = "GetDownload" });

            endpointRouteBuilder.MapControllerRoute(name: "GetLicense",
                pattern: $"download/getlicense/{{orderItemId:guid}}/",
                defaults: new { controller = "Download", action = "GetLicense" });

            endpointRouteBuilder.MapControllerRoute(name: "DownloadUserAgreement",
                pattern: $"customer/useragreement/{{orderItemId:guid}}",
                defaults: new { controller = "Customer", action = "UserAgreement" });

            endpointRouteBuilder.MapControllerRoute(name: "GetOrderNoteFile",
                pattern: $"download/ordernotefile/{{ordernoteid:min(0)}}",
                defaults: new { controller = "Download", action = "GetOrderNoteFile" });

            //contact vendor
            endpointRouteBuilder.MapControllerRoute(name: "ContactVendor",
                pattern: $"{lang}/contactvendor/{{vendorId}}",
                defaults: new { controller = "Common", action = "ContactVendor" });

            //apply for vendor account
            endpointRouteBuilder.MapControllerRoute(name: "ApplyVendorAccount",
                pattern: $"{lang}/vendor/apply",
                defaults: new { controller = "Vendor", action = "ApplyVendor" });

            //vendor info
            endpointRouteBuilder.MapControllerRoute(name: "CustomerVendorInfo",
                pattern: $"{lang}/customer/vendorinfo",
                defaults: new { controller = "Vendor", action = "Info" });

            //customer GDPR
            endpointRouteBuilder.MapControllerRoute(name: "GdprTools",
                pattern: $"{lang}/customer/gdpr",
                defaults: new { controller = "Customer", action = "GdprTools" });

            //customer check gift card balance 
            endpointRouteBuilder.MapControllerRoute(name: "CheckGiftCardBalance",
                pattern: $"{lang}/customer/checkgiftcardbalance",
                defaults: new { controller = "Customer", action = "CheckGiftCardBalance" });

            //customer multi-factor authentication settings 
            endpointRouteBuilder.MapControllerRoute(name: "MultiFactorAuthenticationSettings",
                pattern: $"{lang}/customer/multifactorauthentication",
                defaults: new { controller = "Customer", action = "MultiFactorAuthentication" });

            //customer multi-factor customer Gifts
            endpointRouteBuilder.MapControllerRoute(name: "CustomerGifts",
                pattern: $"{lang}/customer/CustomerGifts",
                defaults: new { controller = "Customer", action = "CustomerGifts" });

            //comparing products
            endpointRouteBuilder.MapControllerRoute(name: "RemoveProductFromCompareList",
                pattern: $"{lang}/compareproducts/remove/{{productId}}",
                defaults: new { controller = "Product", action = "RemoveProductFromCompareList" });

            endpointRouteBuilder.MapControllerRoute(name: "ClearCompareList",
                pattern: $"{lang}/clearcomparelist/",
                defaults: new { controller = "Product", action = "ClearCompareList" });

            //new RSS (file result)
            endpointRouteBuilder.MapControllerRoute(name: "NewProductsRSS",
                pattern: $"newproducts/rss",
                defaults: new { controller = "Product", action = "NewProductsRss" });

            //get state list by stateProvince ID (AJAX)
            endpointRouteBuilder.MapControllerRoute(name: "GetStatesByStateProvinceId",
                pattern: $"stateProvince/getstatesbystateProvinceid/",
                defaults: new { controller = "StateProvince", action = "GetStatesByStateProvinceId" });

            //EU Cookie law accept button handler (AJAX)
            endpointRouteBuilder.MapControllerRoute(name: "EuCookieLawAccept",
                pattern: $"eucookielawaccept",
                defaults: new { controller = "Common", action = "EuCookieLawAccept" });

            //authenticate topic (AJAX)
            endpointRouteBuilder.MapControllerRoute(name: "TopicAuthenticate",
                pattern: $"topic/authenticate",
                defaults: new { controller = "Topic", action = "Authenticate" });

            //prepare top menu (AJAX)
            endpointRouteBuilder.MapControllerRoute(name: "GetCatalogRoot",
                pattern: $"catalog/getcatalogroot",
                defaults: new { controller = "Catalog", action = "GetCatalogRoot" });

            endpointRouteBuilder.MapControllerRoute(name: "GetCatalogSubCategories",
                pattern: $"catalog/getcatalogsubcategories",
                defaults: new { controller = "Catalog", action = "GetCatalogSubCategories" });

            //Catalog products (AJAX)
            endpointRouteBuilder.MapControllerRoute(name: "GetCategoryProducts",
                pattern: $"category/products/",
                defaults: new { controller = "Catalog", action = "GetCategoryProducts" });

            endpointRouteBuilder.MapControllerRoute(name: "GetManufacturerProducts",
                pattern: $"manufacturer/products/",
                defaults: new { controller = "Catalog", action = "GetManufacturerProducts" });

            endpointRouteBuilder.MapControllerRoute(name: "GetTagProducts",
                pattern: $"tag/products",
                defaults: new { controller = "Catalog", action = "GetTagProducts" });

            endpointRouteBuilder.MapControllerRoute(name: "SearchProducts",
                pattern: $"catalog/search",
                defaults: new { controller = "Catalog", action = "SearchProducts" });

            endpointRouteBuilder.MapControllerRoute(name: "GetVendorProducts",
                pattern: $"vendor/products",
                defaults: new { controller = "Catalog", action = "GetVendorProducts" });

            //product combinations (AJAX)
            endpointRouteBuilder.MapControllerRoute(name: "GetProductCombinations",
                pattern: $"product/combinations",
                defaults: new { controller = "Product", action = "GetProductCombinations" });

            //product attributes with "upload file" type (AJAX)
            endpointRouteBuilder.MapControllerRoute(name: "UploadFileProductAttribute",
                pattern: $"uploadfileproductattribute/{{attributeId:min(0)}}",
                defaults: new { controller = "ShoppingCart", action = "UploadFileProductAttribute" });

            //checkout attributes with "upload file" type (AJAX)
            endpointRouteBuilder.MapControllerRoute(name: "UploadFileCheckoutAttribute",
                pattern: $"uploadfilecheckoutattribute/{{attributeId:min(0)}}",
                defaults: new { controller = "ShoppingCart", action = "UploadFileCheckoutAttribute" });

            //return request with "upload file" support (AJAX)
            endpointRouteBuilder.MapControllerRoute(name: "UploadFileReturnRequest",
                pattern: $"uploadfilereturnrequest",
                defaults: new { controller = "ReturnRequest", action = "UploadFileReturnRequest" });

            //activate newsletters
            endpointRouteBuilder.MapControllerRoute(name: "NewsletterActivation",
                pattern: $"{lang}/newsletter/subscriptionactivation/{{token:guid}}/{{active}}",
                defaults: new { controller = "Newsletter", action = "SubscriptionActivation" });

            //robots.txt (file result)
            endpointRouteBuilder.MapControllerRoute(name: "robots.txt",
                pattern: $"robots.txt",
                defaults: new { controller = "Common", action = "RobotsTextFile" });

            //sitemap
            endpointRouteBuilder.MapControllerRoute(name: "Sitemap",
                pattern: $"{lang}/sitemap",
                defaults: new { controller = "Common", action = "Sitemap" });

            //sitemap.xml (file result)
            endpointRouteBuilder.MapControllerRoute(name: "sitemap.xml",
                pattern: $"sitemap.xml",
                defaults: new { controller = "Common", action = "SitemapXml" });

            endpointRouteBuilder.MapControllerRoute(name: "sitemap-indexed.xml",
                pattern: $"sitemap-{{Id:min(0)}}.xml",
                defaults: new { controller = "Common", action = "SitemapXml" });

            //store closed
            endpointRouteBuilder.MapControllerRoute(name: "StoreClosed",
                pattern: $"{lang}/storeclosed",
                defaults: new { controller = "Common", action = "StoreClosed" });

            //error page
            endpointRouteBuilder.MapControllerRoute(name: "Error",
                pattern: $"error",
                defaults: new { controller = "Common", action = "Error" });

            //page not found
            endpointRouteBuilder.MapControllerRoute(name: "PageNotFound",
                pattern: $"{lang}/page-not-found",
                defaults: new { controller = "Common", action = "PageNotFound" });

            //page not found (language-agnostic fallback)
            endpointRouteBuilder.MapControllerRoute(name: "PageNotFound.NoLang",
                pattern: $"page-not-found",
                defaults: new { controller = "Common", action = "PageNotFound" });
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets a priority of route provider
        /// </summary>
        public int Priority => 0;

        #endregion
    }
}