using Domain.Entities.Customers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using SharedKernel.Defaults;
using SharedKernel.Infrastructure;
using SharedKernel.Settings.WebApi;

namespace Framework.API.Helpers;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class AuthorizeAttribute : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var settings = EngineContext.Current.Resolve<WebApiCommonSettings>();
        if (settings.DeveloperMode)
            return;

        //get action and controller names
        var actionDescriptor = context.ActionDescriptor as ControllerActionDescriptor;
        var actionName = actionDescriptor?.ActionName;
        var controllerName = actionDescriptor?.ControllerName;

        if (string.IsNullOrEmpty(actionName) || string.IsNullOrEmpty(controllerName))
            return;

        //don't validate on the 'GetToken' method
        if (controllerName.Equals("Authenticate", StringComparison.InvariantCultureIgnoreCase) &&
            (actionName.Equals("GetToken", StringComparison.InvariantCultureIgnoreCase) ||
             actionName.Equals("GetVerificationCode", StringComparison.InvariantCultureIgnoreCase)))
        {
            return;
        }

        //don't validate on 'sitemap' method
        if (controllerName.Equals("Common", StringComparison.InvariantCultureIgnoreCase) &&
            (actionName.Equals("SitemapXml", StringComparison.InvariantCultureIgnoreCase) ||
             actionName.Equals("Sitemap", StringComparison.InvariantCultureIgnoreCase)))
        {
            return;
        }


        if (context.HttpContext.Items[WebApiCommonDefaults.CustomerKey] is not Customer)
            // not logged in
            context.Result = new JsonResult(new { message = "Unauthorized" }) { StatusCode = StatusCodes.Status401Unauthorized };
    }
}
