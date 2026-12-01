using Application.Customers.Interfaces;
using Domain.Entities.Customers;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using SharedKernel.Defaults;
using SharedKernel.Exceptions;
using SharedKernel.Settings.Customers;
using System.Security.Claims;

namespace Application.Authentication;

/// <summary>
/// Represents service using cookie middleware for the authentication
/// </summary>
public partial class CookieAuthenticationService : IAuthenticationService
{
    #region Fields

    private readonly CustomerSettings _customerSettings;
    private readonly ICustomerService _customerService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private Customer _cachedCustomer;

    #endregion

    #region Ctor

    public CookieAuthenticationService(CustomerSettings customerSettings,
        ICustomerService customerService,
        IHttpContextAccessor httpContextAccessor)
    {
        _customerSettings = customerSettings;
        _customerService = customerService;
        _httpContextAccessor = httpContextAccessor;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Sign in
    /// </summary>
    /// <param name="customer">Customer</param>
    /// <param name="isPersistent">Whether the authentication session is persisted across multiple requests</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task SignInAsync(Customer customer, bool isPersistent)
    {
        if (customer == null)
            throw new ArgumentNullException(nameof(customer));

        //create claims for customer's username and email
        var claims = new List<Claim>();

        if (!string.IsNullOrEmpty(customer.Username))
            claims.Add(new Claim(ClaimTypes.Name, customer.Username, ClaimValueTypes.String, SiteGeekAuthenticationDefaults.ClaimsIssuer));

        if (!string.IsNullOrEmpty(customer.Email))
            claims.Add(new Claim(ClaimTypes.Email, customer.Email, ClaimValueTypes.Email, SiteGeekAuthenticationDefaults.ClaimsIssuer));

        //create principal for the current authentication scheme
        var userIdentity = new ClaimsIdentity(claims, SiteGeekAuthenticationDefaults.AuthenticationScheme);
        var userPrincipal = new ClaimsPrincipal(userIdentity);

        //set value indicating whether session is persisted and the time at which the authentication was issued
        var authenticationProperties = new AuthenticationProperties
        {
            IsPersistent = isPersistent,
            IssuedUtc = DateTime.UtcNow
        };
        //sign in
        await _httpContextAccessor.HttpContext.SignInAsync(SiteGeekAuthenticationDefaults.AuthenticationScheme, userPrincipal, authenticationProperties);


        //cache authenticated customer
        _cachedCustomer = customer;
    }

    /// <summary>
    /// Sign out
    /// </summary>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task SignOutAsync()
    {
        //reset cached customer
        _cachedCustomer = null;

        //and sign out from the current authentication scheme
        await _httpContextAccessor.HttpContext.SignOutAsync(SiteGeekAuthenticationDefaults.AuthenticationScheme);
    }

    /// <summary>
    /// Get authenticated customer
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the customer
    /// </returns>
    public virtual async Task<Customer> GetAuthenticatedCustomerAsync()
    {
        //whether there is a cached customer
        if (_cachedCustomer != null)
            return _cachedCustomer;

        //try to get authenticated user identity
        var authenticateResult = await _httpContextAccessor.HttpContext.AuthenticateAsync(SiteGeekAuthenticationDefaults.AuthenticationScheme);
        if (!authenticateResult.Succeeded)
            return null;

        Customer customer = null;
        if (_customerSettings.UsernamesEnabled)
        {
            //try to get customer by username
            var usernameClaim = authenticateResult.Principal.FindFirst(claim => claim.Type == ClaimTypes.Name
                && claim.Issuer.Equals(SiteGeekAuthenticationDefaults.ClaimsIssuer, StringComparison.InvariantCultureIgnoreCase));
            if (usernameClaim != null)
                customer = await _customerService.GetCustomerByUsernameAsync(usernameClaim.Value);
        }
        else
        {
            //try to get customer by email
            var emailClaim = authenticateResult.Principal.FindFirst(claim => claim.Type == ClaimTypes.Email
                && claim.Issuer.Equals(SiteGeekAuthenticationDefaults.ClaimsIssuer, StringComparison.InvariantCultureIgnoreCase));
            if (emailClaim != null)
                customer = await _customerService.GetCustomerByEmailAsync(emailClaim.Value);
        }

        //whether the found customer is available
        if (customer == null || !customer.Active || customer.RequireReLogin || customer.Deleted || !await _customerService.IsRegisteredAsync(customer))
            return null;

        //cache authenticated customer
        _cachedCustomer = customer;

        return _cachedCustomer;
    }

    //TODO: Analyze
    public Task<bool> IsMultiFactorAuthenticationEnabledAsync(Customer customer)
    {
        throw new NotImplementedException();
    }


    /// <summary>
    /// Determines whether multi-factors authentication (MFA) is currently enabled and available for use.
    /// </summary>
    /// <param name="customerId">customer identifier</param>
    /// <returns>a bool indicating if Multi factor authentication is enabled or not</returns>
    /// <exception cref="SiteGeekException"></exception>
    public virtual async Task<bool> IsMultiFactorAuthenticationEnabledAsync(int customerId)
    {
        var customer = await _customerService.GetCustomerByIdAsync(customerId);

        if (customer == null)
            throw new SiteGeekException("The customer was not found");

        return customer.IsMultiFactorAuthenticationEnabled ?? false;
    }

    #endregion
}
