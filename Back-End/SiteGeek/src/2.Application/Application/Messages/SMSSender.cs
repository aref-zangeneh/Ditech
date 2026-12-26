using Application.Logging;
using Application.Messages.Interfaces;
using Application.Messages.Providers;
using Domain.Entities.Messages;

namespace Application.Messages
{
    /// <summary>
    /// Multi-provider SMS sender backed by Kavenegar, SMS.ir and Melipayamak providers.
    /// </summary>
    public partial class SMSSender : ISMSSender
    {
        private readonly ILogger _logger;
        private readonly ISMSAccountService _accountService;
        private readonly IQueuedSMSService _queuedSmsService;
        private readonly ISmsGatewayDispatcher _dispatcher;

        public SMSSender(
            ILogger logger,
            ISMSAccountService smsAccountService,
            IQueuedSMSService queuedSmsService,
            ISmsGatewayDispatcher dispatcher)
        {
            _logger = logger;
            _accountService = smsAccountService;
            _queuedSmsService = queuedSmsService;
            _dispatcher = dispatcher;
        }

        public async Task<int> SendSMSAsync(SMSAccount smsAccount, string receptor, string body, QueuedSMS queuedSms = null)
        {
            var senderOverride = queuedSms != null && !string.IsNullOrWhiteSpace(queuedSms.From) && queuedSms.From.All(c => char.IsDigit(c) || c == '+')
                ? queuedSms.From
                : null;

            var result = await _dispatcher.SendDirectAsync(smsAccount, senderOverride, receptor, body, queuedSms);
            return result.Success ? 1 : 0;
        }

        public async Task<int?> GetMessageStatus(QueuedSMS queuedSms)
        {
            if (queuedSms == null || queuedSms.ReferenceId == 0)
                return null;

            var status = await _dispatcher.GetDeliveryStatusAsync(queuedSms);
            if (status.Success && status.StatusCode.HasValue)
            {
                queuedSms.StatusId = status.StatusCode.Value;
                await _queuedSmsService.UpdateQueuedSMSAsync(queuedSms);
                return status.StatusCode.Value;
            }

            return queuedSms.StatusId;
        }
    }
}
