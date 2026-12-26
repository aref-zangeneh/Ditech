using Application.Messages.Interfaces;
using Application.Messages.Providers;
using Domain.Entities.Messages;
using Framework.Models.Extensions;
using Newtonsoft.Json;
using Presentation.Areas.Admin.Infrastructure.Mapper.Extensions;
using Presentation.Areas.Admin.Models.Messages;
using SharedKernel.Extensions.Data;
using SharedKernel.Settings.Messages;

namespace Presentation.Areas.Admin.Factories
{
    /// <summary>
    /// Represents the dynamic multi-provider SMS account model factory implementation.
    /// </summary>
    public partial class SMSAccountModelFactory : ISMSAccountModelFactory
    {
        private readonly SMSAccountSettings _smsAccountSettings;
        private readonly ISMSAccountService _smsAccountService;
        private readonly ISmsProviderConfigService _configService;

        public SMSAccountModelFactory(
            ISMSAccountService smsAccountService,
            SMSAccountSettings smsAccountSettings,
            ISmsProviderConfigService configService)
        {
            _smsAccountService = smsAccountService;
            _smsAccountSettings = smsAccountSettings;
            _configService = configService;
        }

        public virtual Task<SMSAccountSearchModel> PrepareSMSAccountSearchModelAsync(SMSAccountSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            searchModel.SetGridPageSize();
            return Task.FromResult(searchModel);
        }

        public virtual async Task<SMSAccountListModel> PrepareSMSAccountListModelAsync(SMSAccountSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            var smsAccounts = (await _smsAccountService.GetAllSMSAccountsAsync()).ToPagedList(searchModel);

            var model = await new SMSAccountListModel().PrepareToGridAsync(searchModel, smsAccounts, () =>
            {
                return smsAccounts.SelectAwait(async smsAccount =>
                {
                    var smsAccountModel = smsAccount.ToModel<SMSAccountModel>();
                    var cfg = await _configService.GetConfigAsync(smsAccount);

                    smsAccountModel.OperatorName = !string.IsNullOrWhiteSpace(cfg?.DisplayName)
                        ? cfg.DisplayName
                        : smsAccount.OperatorName;
                    smsAccountModel.ProviderType = cfg?.ProviderType ?? SmsProviderTypes.Kavenegar;
                    smsAccountModel.ProviderDisplayTitle = SmsProviderTypes.GetPersianName(smsAccountModel.ProviderType);
                    smsAccountModel.IsEnabled = cfg?.IsEnabled ?? true;
                    smsAccountModel.SandboxMode = cfg?.SandboxMode ?? false;

                    var lines = cfg?.SenderLines ?? new List<SmsSenderLine>();
                    var activeLines = cfg?.GetActiveLines() ?? new List<SmsSenderLine>();
                    smsAccountModel.SenderLines = lines;
                    smsAccountModel.SenderLinesCount = activeLines.Count;

                    var defaultNum = cfg?.ResolveSenderNumber(null, smsAccount.SenderNumber) ?? smsAccount.SenderNumber;
                    smsAccountModel.SenderNumber = defaultNum;

                    if (lines.Count > 0)
                    {
                        var shown = lines.Take(3).Select(l =>
                            l.IsDefault ? $"{l.Number} ★" : l.Number);
                        smsAccountModel.SenderLinesSummary = string.Join(" ، ", shown) +
                            (lines.Count > 3 ? $" (+{lines.Count - 3} خط دیگر)" : string.Empty);
                    }
                    else
                    {
                        smsAccountModel.SenderLinesSummary = smsAccount.SenderNumber;
                    }

                    smsAccountModel.StatusSummary = !smsAccountModel.IsEnabled
                        ? "غیرفعال"
                        : (smsAccountModel.SandboxMode ? "فعال (آزمایشی / Sandbox)" : "فعال");

                    smsAccountModel.Token = string.Empty; // never expose raw token in list grid
                    smsAccountModel.IsDefault = smsAccount.IsDefault;
                    smsAccountModel.IsDefaultSMSAccount = smsAccount.Id == _smsAccountSettings.DefaultSMSAccountId || smsAccount.IsDefault;

                    return smsAccountModel;
                });
            });

            return model;
        }

        public virtual async Task<SMSAccountModel> PrepareSMSAccountModelAsync(
            SMSAccountModel model,
            SMSAccount smsAccount,
            bool excludeProperties = false)
        {
            model ??= new SMSAccountModel();

            if (smsAccount != null && !excludeProperties)
            {
                model = smsAccount.ToModel<SMSAccountModel>();
                var cfg = await _configService.GetConfigAsync(smsAccount);

                model.OperatorName = !string.IsNullOrWhiteSpace(cfg?.DisplayName) ? cfg.DisplayName : smsAccount.OperatorName;
                model.ProviderType = cfg?.ProviderType ?? SmsProviderTypes.Kavenegar;
                model.ProviderDisplayTitle = SmsProviderTypes.GetPersianName(model.ProviderType);
                model.IsEnabled = cfg?.IsEnabled ?? true;
                model.SandboxMode = cfg?.SandboxMode ?? false;
                model.ProviderSettings = cfg?.Settings ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                model.SenderLines = cfg?.SenderLines ?? new List<SmsSenderLine>();
                model.SenderLinesCount = cfg?.GetActiveLines().Count ?? 0;
                model.SenderNumber = cfg?.ResolveSenderNumber(null, smsAccount.SenderNumber) ?? smsAccount.SenderNumber;
                model.IsDefaultSMSAccount = smsAccount.Id == _smsAccountSettings.DefaultSMSAccountId || smsAccount.IsDefault;
                model.ProviderSettingsJson = JsonConvert.SerializeObject(model.ProviderSettings);
                model.SenderLinesJson = JsonConvert.SerializeObject(model.SenderLines);
                model.SendTestFromLine = model.SenderNumber;
            }
            else if (smsAccount == null && !excludeProperties)
            {
                model.ProviderType = SmsProviderTypes.Kavenegar;
                model.IsEnabled = true;
                model.SandboxMode = false;
                model.ProviderSettings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    ["BaseUrl"] = SmsProviderSchemaRegistry.GetByType(SmsProviderTypes.Kavenegar).DefaultBaseUrl,
                    ["VerifyDeliveryType"] = "sms",
                    ["TimeoutSeconds"] = "15"
                };
                model.SenderLines = new List<SmsSenderLine>
                {
                    new()
                    {
                        Number = string.Empty,
                        Label = "خط خدماتی اصلی",
                        LineType = SmsLineTypes.Service,
                        IsDefault = true,
                        IsActive = true
                    }
                };
                model.ProviderSettingsJson = JsonConvert.SerializeObject(model.ProviderSettings);
                model.SenderLinesJson = JsonConvert.SerializeObject(model.SenderLines);
            }
            else if (smsAccount != null && excludeProperties)
            {
                // Preserve existing lines for Test SMS panel if validation failed on edit
                if (model.SenderLines == null || model.SenderLines.Count == 0)
                {
                    var cfg = await _configService.GetConfigAsync(smsAccount);
                    model.SenderLines = cfg?.SenderLines ?? new List<SmsSenderLine>();
                }
            }

            if (string.IsNullOrWhiteSpace(model.SendTestMessage))
                model.SendTestMessage = "سلام، این یک پیامک آزمایشی از پنل مدیریت دای‌تک است.";

            model.ProviderSchemasJson = JsonConvert.SerializeObject(SmsProviderSchemaRegistry.GetAll());
            return model;
        }
    }
}
