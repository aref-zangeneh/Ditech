using Application.Localization.Interfaces;
using Domain;
using Domain.Entities.Catalog;
using Domain.Interfaces.Persistence;
using FluentValidation;
using Framework.Validators;
using Presentation.Areas.Admin.Models.Catalog;

namespace Presentation.Areas.Admin.Validators.Catalog
{
    public partial class ProductReviewValidator : BaseSiteGeekValidator<ProductReviewModel>
    {
        public ProductReviewValidator(ILocalizationService localizationService, ISiteGeekDataProvider dataProvider, IWorkContext workContext)
        {
            var isLoggedInAsVendor = workContext.GetCurrentVendorAsync().Result != null;
            //vendor can edit "Reply text" only
            if (!isLoggedInAsVendor)
            {
                //RuleFor(x => x.Title).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.Catalog.ProductReviews.Fields.Title.Required"));
                RuleFor(x => x.ReviewText).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.Catalog.ProductReviews.Fields.ReviewText.Required"));
            }

            SetDatabaseValidationRules<ProductReview>(dataProvider);
        }
    }
}