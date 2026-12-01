using Application.Common.Interfaces;
using Application.Events.OneTimePassword;
using Domain.Interfaces;
using SharedKernel.Defaults;
using System.Security.Claims;

namespace Infrastructure.EventConsumers;

/// <summary>
/// Facebook authentication event consumer (used for saving customer fields on registration)
/// </summary>
public partial class OneTimePasswordAuthenticationEventConsumer : IConsumer<CustomerAutoRegisteredByExternalMethodEvent>
{
    #region Fields

    private readonly IGenericAttributeService _genericAttributeService;

    #endregion

    #region Ctor

    public OneTimePasswordAuthenticationEventConsumer(IGenericAttributeService genericAttributeService)
    {
        _genericAttributeService = genericAttributeService;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Handle event
    /// </summary>
    /// <param name="eventMessage">Event message</param>
    public async Task HandleEventAsync(CustomerAutoRegisteredByExternalMethodEvent eventMessage)
    {
        if (eventMessage?.Customer == null || eventMessage.AuthenticationParameters == null)
            return;

        //handle event only for this authentication method
        if (!eventMessage.AuthenticationParameters.ProviderSystemName.Equals(OneTimePasswordAuthenticationDefaults.SystemName))
            return;

        //store some of the customer fields
        var firstName = eventMessage.AuthenticationParameters.Claims?.FirstOrDefault(claim => claim.Type == ClaimTypes.GivenName)?.Value;
        if (!string.IsNullOrEmpty(firstName))
            await _genericAttributeService.SaveAttributeAsync(eventMessage.Customer, SiteGeekCustomerDefaults.FirstNameAttribute, firstName);

        var lastName = eventMessage.AuthenticationParameters.Claims?.FirstOrDefault(claim => claim.Type == ClaimTypes.Surname)?.Value;
        if (!string.IsNullOrEmpty(lastName))
            await _genericAttributeService.SaveAttributeAsync(eventMessage.Customer, SiteGeekCustomerDefaults.LastNameAttribute, lastName);
    }

    #endregion
}
