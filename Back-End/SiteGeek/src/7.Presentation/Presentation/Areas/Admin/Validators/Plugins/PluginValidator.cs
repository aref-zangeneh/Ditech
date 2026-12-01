//using Application.Localization.Interfaces;
//using FluentValidation;
//using Framework.Validators;
//using Presentation.Areas.Admin.Models.Widgets;

//namespace Presentation.Areas.Admin.Validators.Plugins
//{
//    public partial class PluginValidator : BaseSiteGeekValidator<PluginModel>
//    {
//        public PluginValidator(ILocalizationService localizationService)
//        {
//            RuleFor(x => x.FriendlyName).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.Configuration.Plugins.Fields.FriendlyName.Required"));
//        }
//    }
//}