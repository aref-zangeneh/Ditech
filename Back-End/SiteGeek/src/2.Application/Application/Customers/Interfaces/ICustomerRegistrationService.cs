using Application.Customers.Requests;
using Application.Customers.Results;
using Domain.Entities.Customers;
using Domain.Entities.Customers.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Application.Customers.Interfaces;

/// <summary>
/// Represents a customer registration and authentication service
/// </summary>
public partial interface ICustomerRegistrationService
{
    /// <summary>
    /// Validates customer credentials.
    /// </summary>
    /// <param name="usernameOrEmail">The username or email provided by the customer.</param>
    /// <param name="password">The plain-text password.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the customer login result.
    /// </returns>
    Task<CustomerLoginResults> ValidateCustomerAsync(string usernameOrEmail, string password);

    /// <summary>
    /// Registers a new customer.
    /// </summary>
    /// <param name="request">The customer registration request.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the customer registration result.
    /// </returns>
    Task<CustomerRegistrationResult> RegisterCustomerAsync(CustomerRegistrationRequest request);

    /// <summary>
    /// Records a registration-related SMS message edit for the customer.
    /// </summary>
    /// <param name="customer">The customer whose SMS message is being edited.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task RegisterSMSMessageEditAsync(Customer customer);

    /// <summary>
    /// Changes the password for a customer.
    /// </summary>
    /// <param name="request">The password change request.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the result of the change password operation.
    /// </returns>
    Task<ChangePasswordResult> ChangePasswordAsync(ChangePasswordRequest request);

    /// <summary>
    /// Sets a new password for the customer (e.g., for first-time setup or reset).
    /// </summary>
    /// <param name="request">The password setting request.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the result of the set password operation.
    /// </returns>
    Task<SetPasswordResult> SetPasswordAsync(SetPasswordRequest request);

    /// <summary>
    /// Signs in the specified customer.
    /// </summary>
    /// <param name="customer">The customer to sign in.</param>
    /// <param name="returnUrl">The URL to redirect to after sign-in.</param>
    /// <param name="isPersist">Whether to persist the login (remember me).</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the result of the sign-in process as an action result.
    /// </returns>
    Task<IActionResult> SignInCustomerAsync(Customer customer, string returnUrl, bool isPersist = false);

    /// <summary>
    /// Sets a new email address for the customer.
    /// </summary>
    /// <param name="customer">The customer instance.</param>
    /// <param name="newEmail">The new email address to assign.</param>
    /// <param name="requireValidation">Whether to require email validation before applying.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task SetEmailAsync(Customer customer, string newEmail, bool requireValidation);

    /// <summary>
    /// Sets a new username for the customer.
    /// </summary>
    /// <param name="customer">The customer instance.</param>
    /// <param name="newUsername">The new username to assign.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task SetUsernameAsync(Customer customer, string newUsername);
}
