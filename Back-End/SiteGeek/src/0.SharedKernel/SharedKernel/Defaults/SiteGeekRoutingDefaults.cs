namespace SharedKernel.Defaults;

/// <summary>
/// Represents default values related to routing
/// </summary>
public static partial class SiteGeekRoutingDefaults
{
    #region Route names

    public static partial class RouteName
    {
        public static partial class Generic
        {
            /// <summary>
            /// Gets the generic route name
            /// </summary>
            public static string GenericUrl => "GenericUrl";

            /// <summary>
            /// Gets the generic route (with language code e.g. en/) name
            /// </summary>
            public static string GenericUrlWithLanguageCode => "GenericUrlWithLanguageCode";

            /// <summary>
            /// Gets the generic catalog route (with language code e.g. en/) name
            /// </summary>
            public static string GenericCatalogUrl => "GenericCatalogUrl";

            /// <summary>
            /// Gets the generic catalog route name 
            /// </summary>
            public static string GenericCatalogUrlWithLanguageCode => "GenericCatalogUrlWithLanguageCode";

            /// <summary>
            /// Gets the generic product catalog route name
            /// </summary>
            public static string ProductCatalog => "ProductCatalog";

            /// <summary>
            /// Gets the generic product route name
            /// </summary>
            public static string Product => "ProductDetails";

            /// <summary>
            /// Gets the generic category route name
            /// </summary>
            public static string Category => "Category";

            /// <summary>
            /// Gets the generic manufacturer route name
            /// </summary>
            public static string Manufacturer => "Manufacturer";

            /// <summary>
            /// Gets the generic vendor route name
            /// </summary>
            public static string Vendor => "Vendor";

            /// <summary>
            /// Gets the generic news item route name
            /// </summary>
            public static string NewsItem => "NewsItem";

            /// <summary>
            /// Gets the generic blog post route name
            /// </summary>
            public static string BlogPost => "BlogPost";

            /// <summary>
            /// Gets the generic topic route name
            /// </summary>
            public static string Topic => "TopicDetails";

            /// <summary>
            /// Gets the generic product tag route name
            /// </summary>
            public static string ProductTag => "ProductsByTag";
        }
    }

    #endregion

    #region Route values keys

    public static partial class RouteValue
    {
        /// <summary>
        /// Gets default key for action field
        /// </summary>
        public static string ActionFieldKey => "action";

        /// <summary>
        /// Gets default key for controller field
        /// </summary>
        public static string ControllerFieldKey => "controller";

        /// <summary>
        /// Gets default key for permanent redirect field
        /// </summary>
        public static string PermanentRedirectFieldKey => "permanentRedirect";

        /// <summary>
        /// Gets default key for url field
        /// </summary>
        public static string UrlFieldKey => "url";

        /// <summary>
        /// Gets default key for blogpost id field
        /// </summary>
        public static string BlogPostIdFieldKey => "blogpostId";

        /// <summary>
        /// Gets default key for category id field
        /// </summary>
        public static string CategoryIdFieldKey => "categoryid";

        public static string FestivalIdFieldKey => "festivalId";

        /// <summary>
        /// Gets default key for manufacturer id field
        /// </summary>
        public static string ManufacturerIdFieldKey => "manufacturerid";

        /// <summary>
        /// Gets default key for newsitem id field
        /// </summary>
        public static string NewsItemIdFieldKey => "newsitemId";

        /// <summary>
        /// Gets default key for product id field
        /// </summary>
        public static string ProductIdFieldKey => "productid";

        /// <summary>
        /// Gets default key for product tag id field
        /// </summary>
        public static string ProducttagIdFieldKey => "productTagId";

        /// <summary>
        /// Gets default key for se name field
        /// </summary>
        public static string SeNameFieldKey => "sename";

        /// <summary>
        /// Gets default key for topic id field
        /// </summary>
        public static string TopicIdFieldKey => "topicid";

        /// <summary>
        /// Gets default key for vendor id field
        /// </summary>
        public static string VendorIdFieldKey => "vendorid";

        /// <summary>
        /// Gets default key for action route value
        /// </summary>
        public static string Action => "action";

        /// <summary>
        /// Gets default key for controller route value
        /// </summary>
        public static string Controller => "controller";

        /// <summary>
        /// Gets default key for permanent redirect route value
        /// </summary>
        public static string PermanentRedirect => "permanentRedirect";

        /// <summary>
        /// Gets default key for url route value
        /// </summary>
        public static string Url => "url";

        /// <summary>
        /// Gets default key for blogpost id route value
        /// </summary>
        public static string BlogPostId => "blogpostId";

        /// <summary>
        /// Gets default key for category id route value
        /// </summary>
        public static string CategoryId => "categoryid";

        /// <summary>
        /// Gets default key for manufacturer id route value
        /// </summary>
        public static string ManufacturerId => "manufacturerid";

        /// <summary>
        /// Gets default key for newsitem id route value
        /// </summary>
        public static string NewsItemId => "newsitemId";

        /// <summary>
        /// Gets default key for product id route value
        /// </summary>
        public static string ProductId => "productid";

        /// <summary>
        /// Gets default key for product tag id route value
        /// </summary>
        public static string ProductTagId => "productTagId";

        /// <summary>
        /// Gets default key for topic id route value
        /// </summary>
        public static string TopicId => "topicid";

        /// <summary>
        /// Gets default key for vendor id route value
        /// </summary>
        public static string VendorId => "vendorid";

        /// <summary>
        /// Gets language route value
        /// </summary>
        public static string Language => "language";

        /// <summary>
        /// Gets default key for se name route value
        /// </summary>
        public static string SeName => "SeName";

        /// <summary>
        /// Gets default key for catalog route value
        /// </summary>
        public static string CatalogSeName => "CatalogSeName";
    }

    #endregion

    /// <summary>
    /// Gets language route value
    /// </summary>
    public static string LanguageRouteValue => "language";

    /// <summary>
    /// Gets language parameter transformer
    /// </summary>
    public static string LanguageParameterTransformer = "lang";

}