using Application.Logging;
using Application.Messages.Interfaces;
using Domain.Entities.Messages;

namespace Application.Messages
{
    /// <summary>
    /// SMS sender
    /// </summary>
    public partial class SMSSender : ISMSSender
    {
        #region Fields
        private readonly ILogger _logger;
        private readonly ISMSAccountService _accountService;
        private readonly IQueuedSMSService _queuedSmsService;

        #endregion

        #region Ctor

        public SMSSender(ILogger logger, ISMSAccountService smsAccountService, IQueuedSMSService queuedSmsService)
        {
            this._logger = logger;
            this._accountService = smsAccountService;
            _queuedSmsService = queuedSmsService;
        }

        #endregion

        #region Methods
        public async Task<int> SendSMSAsync(SMSAccount smsAccount, string receptor, string body, QueuedSMS queuedSms = null)
        {
            // TODO:This method should be revised

            //try
            //{
            //    Kavenegar.KavenegarApi api = new Kavenegar.KavenegarApi(smsAccount.Token);
            //    var result = await api.Send(smsAccount.SenderNumber, receptor, body);
            //    int[] statusRange = { 1, 2, 4, 5, 200 };
            //    bool statusInRange = false;
            //    foreach ( var status in statusRange )
            //    {
            //        if (result.Status == status)
            //        { 
            //            statusInRange = true;
            //            if (queuedSms != null)
            //            {
            //                queuedSms.ReferenceId = result.Messageid;
            //                queuedSms.StatusId = result.Status;
            //                await _queuedSmsService.UpdateQueuedSMSAsync(queuedSms);
            //            }
            //            break;
            //        }
            //    }
            //    if(!statusInRange)
            //    {
            //        await _logger.InsertLogAsync(Core.Domain.Logging.LogLevel.Error, "Send sms failed", result.Message);
            //        queuedSms.StatusId = 300;
            //        await _queuedSmsService.UpdateQueuedSMSAsync(queuedSms);
            //        return 0;
            //    }
            //    return 1;
            //}
            //catch (Kavenegar.Core.Exceptions.ApiException ex)
            //{
            //    await _logger.InsertLogAsync(Core.Domain.Logging.LogLevel.Error, "Send sms failed", ex.StackTrace);
            //    queuedSms.StatusId = 400;
            //    await _queuedSmsService.UpdateQueuedSMSAsync(queuedSms);
            //    return 0;
            //}
            //catch (Kavenegar.Core.Exceptions.HttpException ex)
            //{
            //    await _logger.InsertLogAsync(Core.Domain.Logging.LogLevel.Error, "Send sms failed : SMS service not available", ex.StackTrace);
            //    queuedSms.StatusId = 500;
            //    await _queuedSmsService.UpdateQueuedSMSAsync(queuedSms);
            //    return 0;
            //}
            return 0;
        }


        public async Task<int?> GetMessageStatus(QueuedSMS queuedSms)
        {
            // TODO:This method should be revised

            //if (queuedSms == null)
            //    return null;

            //var smsAccount = await _accountService.GetSMSAccountByIdAsync(queuedSms.SMSAccountId);
            //if (smsAccount == null)
            //    return null;

            //if(queuedSms.ReferenceId == 0)
            //    return null;

            //bool getStatus = false;
            //if(!queuedSms.StatusId.HasValue)
            //    getStatus = true;
            //else
            //{
            //    if(queuedSms.StatusId.Value == 1 || queuedSms.StatusId.Value == 2 || queuedSms.StatusId.Value == 4 || queuedSms.StatusId.Value == 5)
            //        getStatus = true;

            //}
            //Kavenegar.KavenegarApi api = new Kavenegar.KavenegarApi(smsAccount.Token);
            //var status = await api.Status(new List<string>() { queuedSms.ReferenceId.ToString() });
            //return (int)status.FirstOrDefault().Status;
            return 0;
        }

        #endregion
    }
}