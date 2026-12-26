using Newtonsoft.Json;

namespace SharedKernel.Settings.Messages;

public static class SmsProviderTypes
{
    public const string Kavenegar = "Kavenegar";
    public const string SmsIr = "SmsIr";
    public const string Melipayamak = "Melipayamak";

    public static readonly string[] All = { Kavenegar, SmsIr, Melipayamak };

    public static string Normalize(string value)
    {
        var v = (value ?? string.Empty).Trim();
        if (v.Equals("kavenegar", StringComparison.OrdinalIgnoreCase) || v.Contains("کاوه"))
            return Kavenegar;
        if (v.Equals("smsir", StringComparison.OrdinalIgnoreCase) ||
            v.Equals("sms.ir", StringComparison.OrdinalIgnoreCase) ||
            v.Contains("sms.ir", StringComparison.OrdinalIgnoreCase))
            return SmsIr;
        if (v.Equals("melipayamak", StringComparison.OrdinalIgnoreCase) ||
            v.Equals("meli-payamak", StringComparison.OrdinalIgnoreCase) ||
            v.Contains("ملی") || v.Contains("payamak", StringComparison.OrdinalIgnoreCase))
            return Melipayamak;
        return Kavenegar;
    }

    public static string GetPersianName(string providerType) => Normalize(providerType) switch
    {
        Kavenegar => "کاوه‌نگار (Kavenegar)",
        SmsIr => "اس‌ام‌اس دات آی‌آر (SMS.ir)",
        Melipayamak => "ملی‌پیامک (Melipayamak)",
        _ => providerType ?? string.Empty
    };
}

public static class SmsLineTypes
{
    public const string Service = "service";
    public const string Promotional = "promotional";
    public const string Shared = "shared";

    public static string GetPersianLabel(string lineType) => (lineType ?? string.Empty).Trim().ToLowerInvariant() switch
    {
        Service => "خط خدماتی",
        Promotional => "خط تبلیغاتی",
        Shared => "خط اشتراکی",
        _ => "خط عمومی"
    };
}

public class SmsSenderLine
{
    [JsonProperty("id")]
    public string Id { get; set; } = Guid.NewGuid().ToString("N")[..10];

    [JsonProperty("number")]
    public string Number { get; set; } = string.Empty;

    [JsonProperty("label")]
    public string Label { get; set; } = string.Empty;

    /// <summary>
    /// "service" | "promotional" | "shared"
    /// </summary>
    [JsonProperty("lineType")]
    public string LineType { get; set; } = SmsLineTypes.Service;

    [JsonProperty("isDefault")]
    public bool IsDefault { get; set; }

    [JsonProperty("isActive")]
    public bool IsActive { get; set; } = true;
}

public class SmsProviderConfig
{
    public const string SettingKeyPrefix = "daitech.sms.provider.";
    public const string TemplateSenderLinePrefix = "daitech.sms.template.senderline.";

    [JsonProperty("smsAccountId")]
    public int SmsAccountId { get; set; }

    [JsonProperty("providerType")]
    public string ProviderType { get; set; } = SmsProviderTypes.Kavenegar;

    [JsonProperty("displayName")]
    public string DisplayName { get; set; } = string.Empty;

    [JsonProperty("isEnabled")]
    public bool IsEnabled { get; set; } = true;

    [JsonProperty("sandboxMode")]
    public bool SandboxMode { get; set; }

    [JsonProperty("settings")]
    public Dictionary<string, string> Settings { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    [JsonProperty("senderLines")]
    public List<SmsSenderLine> SenderLines { get; set; } = new();

    public static string GetSettingKey(int smsAccountId) => $"{SettingKeyPrefix}{smsAccountId}";
    public static string GetTemplateSenderLineKey(int templateId) => $"{TemplateSenderLinePrefix}{templateId}";

    public string GetSetting(string key, string defaultValue = "")
    {
        if (Settings != null && Settings.TryGetValue(key, out var val) && !string.IsNullOrWhiteSpace(val))
            return val.Trim();
        return defaultValue;
    }

    public int GetTimeoutSeconds()
    {
        var raw = GetSetting("TimeoutSeconds", "15");
        return int.TryParse(raw, out var sec) && sec >= 3 && sec <= 120 ? sec : 15;
    }

    public List<SmsSenderLine> GetActiveLines()
    {
        return (SenderLines ?? new List<SmsSenderLine>())
            .Where(l => l != null && l.IsActive && !string.IsNullOrWhiteSpace(l.Number))
            .OrderByDescending(l => l.IsDefault)
            .ThenBy(l => l.Number)
            .ToList();
    }

    public string ResolveSenderNumber(string requestedLineNumber = null, string fallbackAccountSender = null)
    {
        var cleanRequested = NormalizeDigits(requestedLineNumber);
        if (!string.IsNullOrWhiteSpace(cleanRequested))
        {
            var matched = (SenderLines ?? new List<SmsSenderLine>())
                .FirstOrDefault(l => l != null && NormalizeDigits(l.Number).Equals(cleanRequested, StringComparison.OrdinalIgnoreCase));
            if (matched != null)
                return matched.Number.Trim();
            return cleanRequested;
        }

        var defaultActive = GetActiveLines().FirstOrDefault(l => l.IsDefault)
            ?? GetActiveLines().FirstOrDefault();
        if (defaultActive != null)
            return defaultActive.Number.Trim();

        return (fallbackAccountSender ?? string.Empty).Trim();
    }

    public void EnsureConsistentDefaults()
    {
        Settings ??= new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        SenderLines ??= new List<SmsSenderLine>();
        ProviderType = SmsProviderTypes.Normalize(ProviderType);

        foreach (var line in SenderLines)
        {
            if (string.IsNullOrWhiteSpace(line.Id))
                line.Id = Guid.NewGuid().ToString("N")[..10];
            line.Number = NormalizeDigits(line.Number);
            line.Label = (line.Label ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(line.LineType))
                line.LineType = SmsLineTypes.Service;
        }

        SenderLines = SenderLines
            .Where(l => !string.IsNullOrWhiteSpace(l.Number))
            .ToList();

        if (SenderLines.Count > 0)
        {
            var defaultLine = SenderLines.FirstOrDefault(l => l.IsDefault && l.IsActive)
                ?? SenderLines.FirstOrDefault(l => l.IsDefault)
                ?? SenderLines.FirstOrDefault(l => l.IsActive)
                ?? SenderLines[0];

            foreach (var l in SenderLines)
                l.IsDefault = ReferenceEquals(l, defaultLine);
        }
    }

    public static string Serialize(SmsProviderConfig config)
    {
        config ??= new SmsProviderConfig();
        config.EnsureConsistentDefaults();
        return JsonConvert.SerializeObject(config, Formatting.None);
    }

    public static SmsProviderConfig Deserialize(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return null;

        try
        {
            var cfg = JsonConvert.DeserializeObject<SmsProviderConfig>(json);
            if (cfg == null)
                return null;

            cfg.Settings = cfg.Settings != null
                ? new Dictionary<string, string>(cfg.Settings, StringComparer.OrdinalIgnoreCase)
                : new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            cfg.EnsureConsistentDefaults();
            return cfg;
        }
        catch
        {
            return null;
        }
    }

    public static string NormalizeDigits(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;

        var chars = input.Trim().ToCharArray();
        for (var i = 0; i < chars.Length; i++)
        {
            if (chars[i] >= '\u06F0' && chars[i] <= '\u06F9')
                chars[i] = (char)('0' + (chars[i] - '\u06F0'));
            else if (chars[i] >= '\u0660' && chars[i] <= '\u0669')
                chars[i] = (char)('0' + (chars[i] - '\u0660'));
        }
        return new string(chars).Trim();
    }
}

public class SmsProviderFieldOption
{
    public string Value { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
}

public class SmsProviderFieldDefinition
{
    public string Key { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    /// <summary>
    /// "text" | "password" | "number" | "select" | "checkbox"
    /// </summary>
    public string InputType { get; set; } = "text";
    public bool Required { get; set; }
    public string DefaultValue { get; set; } = string.Empty;
    public string Placeholder { get; set; } = string.Empty;
    public string HelpText { get; set; } = string.Empty;
    public string DependsOnKey { get; set; } = string.Empty;
    public string DependsOnValue { get; set; } = string.Empty;
    public List<SmsProviderFieldOption> Options { get; set; } = new();
}

public class SmsProviderSchemaDefinition
{
    public string ProviderType { get; set; } = string.Empty;
    public string PersianTitle { get; set; } = string.Empty;
    public string EnglishTitle { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string DocsUrl { get; set; } = string.Empty;
    public string DefaultBaseUrl { get; set; } = string.Empty;
    public string AuthSummary { get; set; } = string.Empty;
    public string SimpleSendEndpointSummary { get; set; } = string.Empty;
    public string TemplateSendEndpointSummary { get; set; } = string.Empty;
    public string CreditEndpointSummary { get; set; } = string.Empty;
    public string TemplateIdLabel { get; set; } = "شناسه / نام الگو";
    public string TemplateIdPlaceholder { get; set; } = string.Empty;
    public string TemplateParamsHint { get; set; } = string.Empty;
    public List<SmsProviderFieldDefinition> Fields { get; set; } = new();
}

public static class SmsProviderSchemaRegistry
{
    private static readonly IReadOnlyList<SmsProviderSchemaDefinition> Schemas = new List<SmsProviderSchemaDefinition>
    {
        new SmsProviderSchemaDefinition
        {
            ProviderType = SmsProviderTypes.Kavenegar,
            PersianTitle = "کاوه‌نگار",
            EnglishTitle = "Kavenegar",
            Description = "ارسال پیامک ساده (sms/send.json)، ارسال سریع اعتبارسنجی با الگو (verify/lookup.json) و استعلام اعتبار (account/info.json) از طریق REST API رسمی کاوه‌نگار.",
            DocsUrl = "https://kavenegar.com/rest.html",
            DefaultBaseUrl = "https://api.kavenegar.com",
            AuthSummary = "کلید API در مسیر URL (/v1/{API-KEY}/...)",
            SimpleSendEndpointSummary = "POST /v1/{API-KEY}/sms/send.json (receptor, message, sender)",
            TemplateSendEndpointSummary = "POST /v1/{API-KEY}/verify/lookup.json (receptor, template, token, token2, token3)",
            CreditEndpointSummary = "GET /v1/{API-KEY}/account/info.json",
            TemplateIdLabel = "نام الگوی اعتبارسنجی (template)",
            TemplateIdPlaceholder = "مثلاً: verify-otp",
            TemplateParamsHint = "مقادیر token، token2 و token3 را با کاما یا در هر خط وارد کنید (یا به‌صورت token=12345).",
            Fields = new List<SmsProviderFieldDefinition>
            {
                new()
                {
                    Key = "ApiKey",
                    Label = "کلید API (API-KEY)",
                    InputType = "password",
                    Required = true,
                    Placeholder = "کلید API دریافتی از پنل کاوه‌نگار",
                    HelpText = "در مسیر درخواست‌های REST کاوه‌نگار (/v1/{API-KEY}/...) استفاده می‌شود."
                },
                new()
                {
                    Key = "BaseUrl",
                    Label = "آدرس پایه وب‌سرویس (Base URL)",
                    InputType = "text",
                    Required = false,
                    DefaultValue = "https://api.kavenegar.com",
                    Placeholder = "https://api.kavenegar.com",
                    HelpText = "آدرس پیش‌فرض رسمی کاوه‌نگار. در حالت عادی نیاز به تغییر ندارد."
                },
                new()
                {
                    Key = "DefaultVerifyTemplate",
                    Label = "نام الگوی پیش‌فرض اعتبارسنجی (Lookup Template)",
                    InputType = "text",
                    Required = false,
                    Placeholder = "مثلاً: daitech-otp",
                    HelpText = "در صورت استفاده از متد verify/lookup.json بدون تعیین الگو، این الگو استفاده می‌شود."
                },
                new()
                {
                    Key = "VerifyDeliveryType",
                    Label = "نوع ارسال اعتبارسنجی (type)",
                    InputType = "select",
                    Required = false,
                    DefaultValue = "sms",
                    Options = new List<SmsProviderFieldOption>
                    {
                        new() { Value = "sms", Label = "پیامک متنی (sms)" },
                        new() { Value = "call", Label = "تماس صوتی (call)" }
                    },
                    HelpText = "نوع تحویل در متد verify/lookup.json."
                },
                new()
                {
                    Key = "TimeoutSeconds",
                    Label = "مهلت پاسخ‌دهی (ثانیه)",
                    InputType = "number",
                    Required = false,
                    DefaultValue = "15",
                    Placeholder = "15"
                }
            }
        },
        new SmsProviderSchemaDefinition
        {
            ProviderType = SmsProviderTypes.SmsIr,
            PersianTitle = "اس‌ام‌اس دات آی‌آر (SMS.ir)",
            EnglishTitle = "SMS.ir (REST v1)",
            Description = "ارسال پیامک گروهی/ساده (POST /v1/send/bulk)، ارسال سریع و خدماتی با قالب (POST /v1/send/verify) و استعلام اعتبار (GET /v1/credit) از طریق REST API نسخه ۱ sms.ir.",
            DocsUrl = "https://app.sms.ir/developer/help",
            DefaultBaseUrl = "https://api.sms.ir",
            AuthSummary = "هدر HTTP با کلید X-API-KEY",
            SimpleSendEndpointSummary = "POST /v1/send/bulk (JSON: lineNumber, messageText, mobiles[])",
            TemplateSendEndpointSummary = "POST /v1/send/verify (JSON: mobile, templateId, parameters[{name, value}])",
            CreditEndpointSummary = "GET /v1/credit",
            TemplateIdLabel = "شناسه عددی قالب (templateId)",
            TemplateIdPlaceholder = "مثلاً: 123456",
            TemplateParamsHint = "پارامترهای قالب را به‌صورت نام=مقدار در هر خط وارد کنید (مثلاً Code=48291).",
            Fields = new List<SmsProviderFieldDefinition>
            {
                new()
                {
                    Key = "ApiKey",
                    Label = "کلید API (X-API-KEY)",
                    InputType = "password",
                    Required = true,
                    Placeholder = "کلید API ساخته شده در بخش توسعه‌دهندگان sms.ir",
                    HelpText = "در هدر X-API-KEY به تمامی درخواست‌های api.sms.ir ارسال می‌شود."
                },
                new()
                {
                    Key = "BaseUrl",
                    Label = "آدرس پایه وب‌سرویس (Base URL)",
                    InputType = "text",
                    Required = false,
                    DefaultValue = "https://api.sms.ir",
                    Placeholder = "https://api.sms.ir",
                    HelpText = "آدرس رسمی REST v1 سرویس sms.ir."
                },
                new()
                {
                    Key = "DefaultTemplateId",
                    Label = "شناسه قالب پیش‌فرض ارسال سریع (templateId)",
                    InputType = "number",
                    Required = false,
                    Placeholder = "مثلاً: 100000",
                    HelpText = "شناسه عددی قالب تأییدشده در بخش ارسال سریع پنل sms.ir."
                },
                new()
                {
                    Key = "DefaultParameterName",
                    Label = "نام پارامتر پیش‌فرض در قالب",
                    InputType = "text",
                    Required = false,
                    DefaultValue = "Code",
                    Placeholder = "Code",
                    HelpText = "اگر در ارسال الگویی فقط مقدار وارد شود، با این نام پارامتر ارسال می‌گردد."
                },
                new()
                {
                    Key = "TimeoutSeconds",
                    Label = "مهلت پاسخ‌دهی (ثانیه)",
                    InputType = "number",
                    Required = false,
                    DefaultValue = "15",
                    Placeholder = "15"
                }
            }
        },
        new SmsProviderSchemaDefinition
        {
            ProviderType = SmsProviderTypes.Melipayamak,
            PersianTitle = "ملی‌پیامک",
            EnglishTitle = "Melipayamak",
            Description = "پشتیبانی کامل از هر دو نسخه رسمی وب‌سرویس ملی‌پیامک: REST کلاسیک (rest.payamak-panel.com با نام کاربری و رمز/ApiKey) و کنسول جدید (console.melipayamak.com با توکن).",
            DocsUrl = "https://www.melipayamak.com/webservice/",
            DefaultBaseUrl = "https://rest.payamak-panel.com",
            AuthSummary = "حالت کلاسیک: username + password/ApiKey | حالت کنسول جدید: Token در URL",
            SimpleSendEndpointSummary = "کلاسیک: POST /api/SendSMS/SendSMS | کنسول: POST /api/send/simple/{token}",
            TemplateSendEndpointSummary = "کلاسیک: POST /api/SendSMS/BaseServiceNumber (bodyId, text) | کنسول: POST /api/send/shared/{token} (bodyId, args[])",
            CreditEndpointSummary = "کلاسیک: POST /api/SendSMS/GetCredit | کنسول: GET /api/receive/credit/{token}",
            TemplateIdLabel = "کد متن خدماتی (bodyId)",
            TemplateIdPlaceholder = "مثلاً: 154200",
            TemplateParamsHint = "مقادیر متغیرهای متن خدماتی را با سمی‌کالن (;) یا در خطوط جداگانه وارد کنید (مثلاً: علی;48291).",
            Fields = new List<SmsProviderFieldDefinition>
            {
                new()
                {
                    Key = "ApiMode",
                    Label = "نسخه وب‌سرویس ملی‌پیامک",
                    InputType = "select",
                    Required = true,
                    DefaultValue = "ClassicRest",
                    Options = new List<SmsProviderFieldOption>
                    {
                        new() { Value = "ClassicRest", Label = "REST کلاسیک (rest.payamak-panel.com — نام کاربری و رمز/ApiKey)" },
                        new() { Value = "ConsoleApi", Label = "کنسول جدید (console.melipayamak.com — توکن API)" }
                    },
                    HelpText = "بسته به پنل ملی‌پیامک خود یکی از دو روش رسمی ارتباط را انتخاب کنید."
                },
                new()
                {
                    Key = "Username",
                    Label = "نام کاربری (Username)",
                    InputType = "text",
                    Required = true,
                    DependsOnKey = "ApiMode",
                    DependsOnValue = "ClassicRest",
                    Placeholder = "نام کاربری پنل ملی‌پیامک",
                    HelpText = "مخصوص حالت REST کلاسیک."
                },
                new()
                {
                    Key = "Password",
                    Label = "رمز عبور یا ApiKey (Password)",
                    InputType = "password",
                    Required = true,
                    DependsOnKey = "ApiMode",
                    DependsOnValue = "ClassicRest",
                    Placeholder = "رمز عبور یا کلید API ملی‌پیامک",
                    HelpText = "در REST کلاسیک می‌توانید به‌جای رمز عبور از ApiKey پنل استفاده کنید."
                },
                new()
                {
                    Key = "ApiToken",
                    Label = "توکن کنسول جدید (API Token)",
                    InputType = "password",
                    Required = true,
                    DependsOnKey = "ApiMode",
                    DependsOnValue = "ConsoleApi",
                    Placeholder = "توکن دریافتی از console.melipayamak.com",
                    HelpText = "مخصوص حالت کنسول جدید (/api/send/simple/{token})."
                },
                new()
                {
                    Key = "BaseUrl",
                    Label = "آدرس پایه وب‌سرویس (اختیاری)",
                    InputType = "text",
                    Required = false,
                    DefaultValue = "",
                    Placeholder = "خالی بگذارید تا بر اساس نسخه انتخابی تنظیم شود",
                    HelpText = "پیش‌فرض کلاسیک: https://rest.payamak-panel.com | پیش‌فرض کنسول: https://console.melipayamak.com"
                },
                new()
                {
                    Key = "DefaultBodyId",
                    Label = "کد متن خدماتی پیش‌فرض (bodyId)",
                    InputType = "number",
                    Required = false,
                    Placeholder = "مثلاً: 154200",
                    HelpText = "کد متن تأییدشده در بخش وب‌سرویس خدماتی ملی‌پیامک."
                },
                new()
                {
                    Key = "IsFlash",
                    Label = "ارسال به‌صورت فلش (isFlash)",
                    InputType = "checkbox",
                    Required = false,
                    DefaultValue = "false",
                    DependsOnKey = "ApiMode",
                    DependsOnValue = "ClassicRest",
                    HelpText = "در صورت فعال‌بودن، پیامک به‌صورت Flash روی صفحه گوشی گیرنده ظاهر می‌شود."
                },
                new()
                {
                    Key = "TimeoutSeconds",
                    Label = "مهلت پاسخ‌دهی (ثانیه)",
                    InputType = "number",
                    Required = false,
                    DefaultValue = "15",
                    Placeholder = "15"
                }
            }
        }
    };

    public static IReadOnlyList<SmsProviderSchemaDefinition> GetAll() => Schemas;

    public static SmsProviderSchemaDefinition GetByType(string providerType)
    {
        var norm = SmsProviderTypes.Normalize(providerType);
        return Schemas.FirstOrDefault(s => s.ProviderType.Equals(norm, StringComparison.OrdinalIgnoreCase)) ?? Schemas[0];
    }

    public static List<string> ValidateConfig(SmsProviderConfig config)
    {
        var errors = new List<string>();
        if (config == null)
        {
            errors.Add("تنظیمات سرویس پیامکی ارسال نشده است.");
            return errors;
        }

        config.EnsureConsistentDefaults();
        var schema = GetByType(config.ProviderType);

        if (string.IsNullOrWhiteSpace(config.DisplayName))
            errors.Add("عنوان نمایشی حساب پیامکی الزامی است.");

        foreach (var field in schema.Fields)
        {
            if (!field.Required)
                continue;

            if (!string.IsNullOrWhiteSpace(field.DependsOnKey))
            {
                var depField = schema.Fields.FirstOrDefault(f => f.Key.Equals(field.DependsOnKey, StringComparison.OrdinalIgnoreCase));
                var actualDep = config.GetSetting(field.DependsOnKey, depField?.DefaultValue ?? string.Empty);
                if (!actualDep.Equals(field.DependsOnValue, StringComparison.OrdinalIgnoreCase))
                    continue;
            }

            if (string.IsNullOrWhiteSpace(config.GetSetting(field.Key)))
                errors.Add($"فیلد «{field.Label}» برای سرویس {schema.PersianTitle} الزامی است.");
        }

        var customBaseUrl = config.GetSetting("BaseUrl");
        if (!string.IsNullOrWhiteSpace(customBaseUrl))
        {
            if (!Uri.TryCreate(customBaseUrl, UriKind.Absolute, out var uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                errors.Add("آدرس پایه وب‌سرویس (Base URL) باید یک آدرس معتبر http یا https باشد.");
            }
        }

        if (config.SenderLines == null || config.SenderLines.Count == 0)
        {
            errors.Add("حداقل یک شماره خط ارسال‌کننده برای این سرویس پیامکی تعریف کنید.");
        }
        else
        {
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var line in config.SenderLines)
            {
                var num = SmsProviderConfig.NormalizeDigits(line.Number);
                if (string.IsNullOrWhiteSpace(num))
                {
                    errors.Add("شماره خط ارسال‌کننده نمی‌تواند خالی باشد.");
                    continue;
                }
                if (num.Length < 4 || num.Length > 20 || !num.All(c => char.IsDigit(c) || c == '+'))
                {
                    errors.Add($"شماره خط «{num}» معتبر نیست (باید شامل ۴ تا ۲۰ رقم باشد).");
                }
                if (!seen.Add(num))
                {
                    errors.Add($"شماره خط «{num}» به‌صورت تکراری برای این سرویس تعریف شده است.");
                }
            }

            if (!config.SenderLines.Any(l => l.IsActive))
                errors.Add("حداقل یک شماره خط باید در وضعیت فعال باشد.");
        }

        return errors;
    }
}
