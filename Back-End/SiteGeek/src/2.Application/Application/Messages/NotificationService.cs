using Application.Configuration;
using Application.Logging;
using Application.Messages.Interfaces;
using Domain;
using Domain.Defaults;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Newtonsoft.Json;
using SharedKernel.Enums;
using SharedKernel.Structs;

namespace Application.Messages;

/// <summary>
/// Notification service
/// </summary>
public partial class NotificationService : INotificationService
{
    #region Fields

    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger _logger;
    private readonly ITempDataDictionaryFactory _tempDataDictionaryFactory;
    private readonly IWorkContext _workContext;
    private readonly ISettingService _settingService;

    #endregion

    #region Ctor

    public NotificationService(IHttpContextAccessor httpContextAccessor,
        ILogger logger,
        ITempDataDictionaryFactory tempDataDictionaryFactory,
        IWorkContext workContext,
        ISettingService settingService)
    {
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
        _tempDataDictionaryFactory = tempDataDictionaryFactory;
        _workContext = workContext;
        _settingService = settingService;
    }

    #endregion

    #region Utilities

    /// <summary>
    /// Save message into TempData
    /// </summary>
    /// <param name="type">Notification type</param>
    /// <param name="message">Message</param>
    /// <param name="encode">A value indicating whether the message should not be encoded</param>
    protected virtual void PrepareTempData(NotifyType type, string message, bool encode = true)
    {
        var context = _httpContextAccessor.HttpContext;
        var tempData = _tempDataDictionaryFactory.GetTempData(context);

        //Messages have stored in a serialized list
        var messages = tempData.ContainsKey(SiteGeekMessageDefaults.NotificationListKey)
            ? JsonConvert.DeserializeObject<IList<NotifyData>>(tempData[SiteGeekMessageDefaults.NotificationListKey].ToString())
            : new List<NotifyData>();

        messages.Add(new NotifyData
        {
            Message = message,
            Type = type,
            Encode = encode
        });

        tempData[SiteGeekMessageDefaults.NotificationListKey] = JsonConvert.SerializeObject(messages);
    }

    /// <summary>
    /// Log exception
    /// </summary>
    /// <param name="exception">Exception</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected virtual async Task LogExceptionAsync(Exception exception)
    {
        if (exception == null)
            return;
        var customer = await _workContext.GetCurrentCustomerAsync();
        await _logger.ErrorAsync(exception.Message, exception, customer);
    }

    #endregion

    #region Methods

    /// <summary>
    /// Display notification
    /// </summary>
    /// <param name="type">Notification type</param>
    /// <param name="message">Message</param>
    /// <param name="encode">A value indicating whether the message should not be encoded</param>
    public virtual void Notification(NotifyType type, string message, bool encode = true)
    {
        PrepareTempData(type, message, encode);
    }

    /// <summary>
    /// Display success notification
    /// </summary>
    /// <param name="message">Message</param>
    /// <param name="encode">A value indicating whether the message should not be encoded</param>
    public virtual void SuccessNotification(string message, bool encode = true)
    {
        PrepareTempData(NotifyType.Success, message, encode);
    }

    /// <summary>
    /// Display warning notification
    /// </summary>
    /// <param name="message">Message</param>
    /// <param name="encode">A value indicating whether the message should not be encoded</param>
    public virtual void WarningNotification(string message, bool encode = true)
    {
        PrepareTempData(NotifyType.Warning, message, encode);
    }

    /// <summary>
    /// Display error notification
    /// </summary>
    /// <param name="message">Message</param>
    /// <param name="encode">A value indicating whether the message should not be encoded</param>
    public virtual void ErrorNotification(string message, bool encode = true)
    {
        PrepareTempData(NotifyType.Error, message, encode);
    }

    /// <summary>
    /// Send SMS Authentication notification
    /// </summary>
    /// <param name="phonenumber">phone number</param>
    /// <param name="code">sms code</param>
    public virtual async Task SmsAuthenticationNotification(string phonenumber, string code)
    {
        // TODO : External api usage
        //try
        //{
        //    string smsToken = await _settingService.GetSettingByKeyAsync<string>("webapifrontendsettings.smstoken");
        //    bool useDedicatedLine = await _settingService.GetSettingByKeyAsync<bool>("webapifrontendsettings.usededicatedline");
        //    string template = await _settingService.GetSettingByKeyAsync<string>("webapifrontendsettings.sharedtemplate");


        //    if (string.IsNullOrEmpty(smsToken))
        //        throw new Exception("sms token is null");
        //    var kavenegarApi = new Kavenegar.KavenegarApi(smsToken);

        //    if (!useDedicatedLine)
        //    {
        //        await kavenegarApi.VerifyLookup(phonenumber, code, template);
        //    }
        //    else
        //    {
        //        template = await _settingService.GetSettingByKeyAsync<string>("webapifrontendsettings.messagetemplate");
        //        string smsNumber = await _settingService.GetSettingByKeyAsync<string>("webapifrontendsettings.smsstaticnumber");
        //        var formatedMessage = string.Format(template, code);
        //        await kavenegarApi.Send(smsNumber, phonenumber, formatedMessage);
        //    }
        //}
        //catch (Exception ex)
        //{
        //    await _logger.InsertLogAsync(LogLevel.Warning, ex.Message, ex.StackTrace);
        //}
    }

    /// <summary>
    /// Display error notification
    /// </summary>
    /// <param name="exception">Exception</param>
    /// <param name="logException">A value indicating whether exception should be logged</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task ErrorNotificationAsync(Exception exception, bool logException = true)
    {
        if (exception == null)
            return;

        if (logException)
            await LogExceptionAsync(exception);

        ErrorNotification(exception.Message);
    }

    #endregion
}

