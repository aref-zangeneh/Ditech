import fs from 'node:fs';
import path from 'node:path';
import assert from 'node:assert/strict';

const root = path.resolve(path.dirname(new URL(import.meta.url).pathname), '..');
const read = (rel) => fs.readFileSync(path.join(root, rel), 'utf8');

console.log('Running Multi-Provider Dynamic SMS System static & architecture verification...');

// 1. Dynamic Provider Models & Schema Registry
const models = read('src/0.SharedKernel/SharedKernel/Settings/Messages/SmsProviderModels.cs');
for (const token of [
  'Kavenegar', 'SmsIr', 'Melipayamak',
  'SmsSenderLine', 'SmsProviderConfig', 'SmsProviderSchemaRegistry',
  'https://api.kavenegar.com', 'https://api.sms.ir', 'https://rest.payamak-panel.com',
  'ClassicRest', 'ConsoleApi', 'ValidateConfig', 'ResolveSenderNumber'
]) {
  assert.ok(models.includes(token), `SmsProviderModels.cs must contain ${token}`);
}
console.log('  [PASS] 1. Dynamic Provider Schema Registry defines Kavenegar, SMS.ir & Melipayamak (Classic + Console) + Multi-Line model');

// 2. Kavenegar Official REST Provider
const kavenegar = read('src/2.Application/Application/Messages/Providers/KavenegarSmsProvider.cs');
assert.match(kavenegar, /\/v1\/.*\/sms\/send\.json/, 'Kavenegar must call /v1/{ApiKey}/sms/send.json');
assert.match(kavenegar, /\/v1\/.*\/verify\/lookup\.json/, 'Kavenegar must call /v1/{ApiKey}/verify/lookup.json');
assert.match(kavenegar, /\/v1\/.*\/account\/info\.json/, 'Kavenegar must call /v1/{ApiKey}/account/info.json');
assert.match(kavenegar, /\/v1\/.*\/sms\/status\.json/, 'Kavenegar must call /v1/{ApiKey}/sms/status.json');
assert.match(kavenegar, /new\("sender"/, 'Kavenegar must pass selected sender line');
console.log('  [PASS] 2. KavenegarSmsProvider implements sms/send, verify/lookup, account/info & status');

// 3. SMS.ir Official REST v1 Provider
const smsir = read('src/2.Application/Application/Messages/Providers/SmsIrSmsProvider.cs');
assert.match(smsir, /X-API-KEY/, 'SmsIr must authenticate via X-API-KEY header');
assert.match(smsir, /\/v1\/send\/bulk/, 'SmsIr must call POST /v1/send/bulk');
assert.match(smsir, /\/v1\/send\/verify/, 'SmsIr must call POST /v1/send/verify');
assert.match(smsir, /\/v1\/credit/, 'SmsIr must call GET /v1/credit');
assert.match(smsir, /lineNumber/, 'SmsIr bulk send must pass numeric lineNumber');
console.log('  [PASS] 3. SmsIrSmsProvider implements X-API-KEY auth, /v1/send/bulk, /v1/send/verify & /v1/credit');

// 4. Melipayamak Official REST (Classic + Console) Provider
const meli = read('src/2.Application/Application/Messages/Providers/MelipayamakSmsProvider.cs');
assert.match(meli, /\/api\/SendSMS\/SendSMS/, 'Melipayamak ClassicRest must call /api/SendSMS/SendSMS');
assert.match(meli, /\/api\/SendSMS\/BaseServiceNumber/, 'Melipayamak ClassicRest must call /api/SendSMS/BaseServiceNumber');
assert.match(meli, /\/api\/SendSMS\/GetCredit/, 'Melipayamak ClassicRest must call /api/SendSMS/GetCredit');
assert.match(meli, /\/api\/send\/simple\//, 'Melipayamak ConsoleApi must call /api/send/simple/{token}');
assert.match(meli, /\/api\/send\/shared\//, 'Melipayamak ConsoleApi must call /api/send/shared/{token}');
assert.match(meli, /\/api\/receive\/credit\//, 'Melipayamak ConsoleApi must call /api/receive/credit/{token}');
console.log('  [PASS] 4. MelipayamakSmsProvider implements both Classic REST and Console API endpoints');

// 5. Dispatcher, SMSSender, SMSAccountService, WorkflowSMSService & DI
const dispatcher = read('src/2.Application/Application/Messages/Providers/SmsGatewayDispatcher.cs');
assert.match(dispatcher, /NormalizeIranMobile/, 'Dispatcher must normalize Iranian mobile numbers');
assert.match(dispatcher, /IsValidIranMobile/, 'Dispatcher must validate Iranian mobile numbers');
assert.match(dispatcher, /ResolveSenderNumber/, 'Dispatcher must resolve selected sender line');

const smsSender = read('src/2.Application/Application/Messages/SMSSender.cs');
assert.match(smsSender, /_dispatcher\.SendDirectAsync/, 'SMSSender must delegate to ISmsGatewayDispatcher');
assert.doesNotMatch(smsSender, /TODO:This method should be revised/, 'SMSSender placeholder TODO must be replaced');

const accSvc = read('src/2.Application/Application/Messages/SMSAccountService.cs');
assert.doesNotMatch(accSvc, /query\.FirstAsync\(\)/, 'SMSAccountService.GetIsDefaultSMSAccount must not crash with FirstAsync()');

const startup = read('src/5.Framework/Framework/Infrastructure/SiteGeekStartup.cs');
for (const reg of ['ISmsProviderConfigService', 'KavenegarSmsProvider', 'SmsIrSmsProvider', 'MelipayamakSmsProvider', 'ISmsGatewayDispatcher']) {
  assert.ok(startup.includes(reg), `SiteGeekStartup.cs must register ${reg}`);
}
console.log('  [PASS] 5. Dispatcher, SMSSender, SMSAccountService & DI registrations verified');

// 6. Admin Controllers, Menu, and Views
const smsCtrl = read('src/7.Presentation/Presentation/Areas/Admin/Controllers/SMSController.cs');
assert.match(smsCtrl, /public virtual async Task<IActionResult> Send\(/, 'SMSController must expose GET Send page');
assert.match(smsCtrl, /public virtual async Task<IActionResult> SendAjax\(/, 'SMSController must expose POST SendAjax endpoint');
assert.match(smsCtrl, /public virtual async Task<IActionResult> CheckCredit\(/, 'SMSController must expose POST CheckCredit endpoint');
assert.match(smsCtrl, /public virtual async Task<IActionResult> GetProviderLines\(/, 'SMSController must expose GET GetProviderLines endpoint');
assert.doesNotMatch(smsCtrl, /ManageEmailAccounts/, 'SMSController.Delete must check ManageSMSAccounts, not ManageEmailAccounts');

const menu = read('src/5.Framework/Framework/Menu/AdminMenu.cs');
assert.match(menu, /GetMenuItemUrl\("SMS",\s*"Send"\)/, 'AdminMenu must include Send SMS menu item');

const editView = read('src/7.Presentation/Presentation/Areas/Admin/Views/SMS/_CreateOrUpdate.cshtml');
assert.match(editView, /dt-sms-provider-cards/, 'SMS Edit view must render dynamic provider cards');
assert.match(editView, /dt-sms-dynamic-fields/, 'SMS Edit view must render dynamic settings fields');
assert.match(editView, /dt-sms-lines-table/, 'SMS Edit view must render multi-line sender table');
assert.match(editView, /btn-add-sms-line/, 'SMS Edit view must allow adding multiple sender numbers');
assert.match(editView, /btn-check-sms-credit/, 'SMS Edit view must include live credit check button');

const sendView = read('src/7.Presentation/Presentation/Areas/Admin/Views/SMS/Send.cshtml');
assert.match(sendView, /send-sms-provider/, 'SMS Send view must allow selecting provider');
assert.match(sendView, /send-sms-line/, 'SMS Send view must allow selecting sender number of chosen provider');
assert.match(sendView, /dt-send-result-card/, 'SMS Send view must display dispatch report');

const tplView = read('src/7.Presentation/Presentation/Areas/Admin/Views/SMSTemplate/_CreateOrUpdate.cshtml');
assert.match(tplView, /SenderLineNumber/, 'SMSTemplate view must allow selecting sender line for chosen provider');
console.log('  [PASS] 6. Admin Controllers, Sidebar Menu, Dynamic Settings View, Send SMS Hub & Template Line Selector verified');

console.log('\nALL Multi-Provider Dynamic SMS static & architecture tests PASSED!');
