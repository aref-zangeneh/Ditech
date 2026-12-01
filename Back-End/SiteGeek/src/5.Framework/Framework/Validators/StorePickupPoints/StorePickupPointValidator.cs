using Application.Localization.Interfaces;
using FluentValidation;
using Framework.Models.StorePickupPoints;


namespace Framework.Validators.StorePickupPoints;

public partial class StorePickupPointValidator : BaseSiteGeekValidator<StorePickupPointModel>
{
    public StorePickupPointValidator(ILocalizationService localizationService)
    {
        // Latitude
        RuleFor(model => model.Latitude)
            .InclusiveBetween(-90, 90)
            .WithMessageAwait(localizationService.GetResourceAsync("Widgets.Pickup.PickupInStore.Fields.Latitude.InvalidRange"))
            .When(model => model.Latitude.HasValue);
        RuleFor(model => model.Latitude)
            .Must(latitude => latitude.HasValue)
            .WithMessageAwait(localizationService.GetResourceAsync("Widgets.Pickup.PickupInStore.Fields.Latitude.IsNullWhenLongitudeHasValue"))
            .When(model => model.Longitude.HasValue);
        RuleFor(model => model.Latitude)
            .Custom((latitude, context) =>
            {
                if (latitude.HasValue && !IsValidScalePrecision(latitude.Value, 18, 8))
                {
                    context.AddFailure(localizationService.GetResourceAsync("Widgets.Pickup.PickupInStore.Fields.Latitude.InvalidPrecision").Result);
                }
            });

        // Longitude
        RuleFor(model => model.Longitude)
            .InclusiveBetween(-180, 180)
            .WithMessageAwait(localizationService.GetResourceAsync("Widgets.Pickup.PickupInStore.Fields.Longitude.InvalidRange"))
            .When(model => model.Longitude.HasValue);
        RuleFor(model => model.Longitude)
            .Must(longitude => longitude.HasValue)
            .WithMessageAwait(localizationService.GetResourceAsync("Widgets.Pickup.PickupInStore.Fields.Longitude.IsNullWhenLatitudeHasValue"))
            .When(model => model.Latitude.HasValue);
        RuleFor(model => model.Longitude)
            .Custom((longitude, context) =>
            {
                if (longitude.HasValue && !IsValidScalePrecision(longitude.Value, 18, 8))
                {
                    context.AddFailure(localizationService.GetResourceAsync("Widgets.Pickup.PickupInStore.Fields.Longitude.InvalidPrecision").Result);
                }
            });
    }

    private bool IsValidScalePrecision(decimal value, int precision, int scale)
    {
        var stringValue = value.ToString(System.Globalization.CultureInfo.InvariantCulture);
        var parts = stringValue.Split('.');
        var integerPartLength = parts[0].Length;
        var fractionalPartLength = parts.Length > 1 ? parts[1].Length : 0;

        return integerPartLength + fractionalPartLength <= precision && fractionalPartLength <= scale;
    }
}

