using Domain.Entities.Messages;

namespace Application.Messages.Interfaces;

/// <summary>
/// Represents a service for managing SMS templates.
/// </summary>
public partial interface ISMSTemplateService
{
    /// <summary>
    /// Inserts a new SMS template.
    /// </summary>
    /// <param name="smsTemplate">The SMS template to insert.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task InsertSMSTemplateAsync(SMSTemplate smsTemplate);

    /// <summary>
    /// Updates an existing SMS template.
    /// </summary>
    /// <param name="smsTemplate">The SMS template to update.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task UpdateSMSTemplateAsync(SMSTemplate smsTemplate);

    /// <summary>
    /// Deletes an SMS template.
    /// </summary>
    /// <param name="smsTemplate">The SMS template to delete.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains a tuple indicating success and an optional error message.
    /// </returns>
    Task<Tuple<bool, string>> DeleteSMSTemplateAsync(SMSTemplate smsTemplate);

    /// <summary>
    /// Gets an SMS template by its identifier.
    /// </summary>
    /// <param name="smsTemplateId">The SMS template identifier.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the SMS template.
    /// </returns>
    Task<SMSTemplate> GetSMSTemplateByIdAsync(int smsTemplateId);

    /// <summary>
    /// Gets SMS templates by name and optionally filtered by store identifier.
    /// </summary>
    /// <param name="smsTemplateName">The name of the SMS template.</param>
    /// <param name="storeId">The store identifier; pass null to ignore store filtering.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the list of matching SMS templates.
    /// </returns>
    Task<IList<SMSTemplate>> GetSMSTemplatesByNameAsync(string smsTemplateName, int? storeId = null);

    /// <summary>
    /// Gets SMS templates by SMS account identifier and optionally filtered by store identifier.
    /// </summary>
    /// <param name="smsAccountId">The SMS account identifier.</param>
    /// <param name="storeId">The store identifier; pass null to ignore store filtering.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the list of matching SMS templates.
    /// </returns>
    Task<IList<SMSTemplate>> GetSMSTemplatesBySMSAccountIdAsync(int smsAccountId, int? storeId = null);

    /// <summary>
    /// Gets all SMS templates.
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the list of all SMS templates.
    /// </returns>
    Task<IList<SMSTemplate>> GetAllSMSTemplatesAsync();

    /// <summary>
    /// Clears the cache for SMS templates.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task ClearCacheAsync();
}