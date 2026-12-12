using API.Security;
using Application.Security;
using Domain.Entities.Common;
using Domain.Entities.Customers;
using Domain.Entities.Orders;
using Domain.Entities.Orders.Enums;
using Domain.Interfaces.Persistence;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SharedKernel.Enums;
using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IRepository<Customer> _customerRepository;
    private readonly IRepository<CustomerPassword> _customerPasswordRepository;
    private readonly IRepository<CustomerRole> _customerRoleRepository;
    private readonly IRepository<CustomerCustomerRoleMapping> _customerRoleMappingRepository;
    private readonly IRepository<ShoppingCartItem> _cartRepository;
    private readonly IRepository<RewardPointsHistory> _rewardPointsRepository;
    private readonly IRepository<GenericAttribute> _genericAttributeRepository;
    private readonly IEncryptionService _encryptionService;
    private readonly IConfiguration _configuration;
    private readonly IHostEnvironment _env;
    private readonly ILogger<AuthController> _logger;

    private static readonly ConcurrentDictionary<string, OtpRecord> _otpStore = new();
    private static readonly ConcurrentDictionary<string, VerifiedTokenRecord> _verifiedTokens = new();

    public AuthController(
        IRepository<Customer> customerRepository,
        IRepository<CustomerPassword> customerPasswordRepository,
        IRepository<CustomerRole> customerRoleRepository,
        IRepository<CustomerCustomerRoleMapping> customerRoleMappingRepository,
        IRepository<ShoppingCartItem> cartRepository,
        IRepository<RewardPointsHistory> rewardPointsRepository,
        IRepository<GenericAttribute> genericAttributeRepository,
        IEncryptionService encryptionService,
        IConfiguration configuration,
        IHostEnvironment env,
        ILogger<AuthController> logger)
    {
        _customerRepository = customerRepository;
        _customerPasswordRepository = customerPasswordRepository;
        _customerRoleRepository = customerRoleRepository;
        _customerRoleMappingRepository = customerRoleMappingRepository;
        _cartRepository = cartRepository;
        _rewardPointsRepository = rewardPointsRepository;
        _genericAttributeRepository = genericAttributeRepository;
        _encryptionService = encryptionService;
        _configuration = configuration;
        _env = env;
        _logger = logger;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        if (request == null)
            return BadRequest(new { message = "اطلاعات ثبت‌نام ارسال نشده است." });

        var firstName = (request.FirstName ?? string.Empty).Trim();
        var lastName = (request.LastName ?? string.Empty).Trim();
        var phone = NormalizePhone(request.Phone);
        var email = (request.Email ?? string.Empty).Trim().ToLowerInvariant();
        var password = request.Password ?? string.Empty;

        if (string.IsNullOrWhiteSpace(firstName))
            return BadRequest(new { message = "لطفاً نام خود را وارد کنید." });

        if (string.IsNullOrWhiteSpace(phone) && string.IsNullOrWhiteSpace(email))
            return BadRequest(new { message = "وارد کردن شماره موبایل یا ایمیل الزامی است." });

        if (!string.IsNullOrWhiteSpace(phone) && !Regex.IsMatch(phone, @"^09\d{9}$"))
            return BadRequest(new { message = "فرمت شماره موبایل معتبر نیست (مثال: ۰۹۱۲۳۴۵۶۷۸۹)." });

        if (!string.IsNullOrWhiteSpace(email) && !email.Contains('@'))
            return BadRequest(new { message = "فرمت ایمیل معتبر نیست." });

        if (password.Length < 6)
            return BadRequest(new { message = "رمز عبور باید حداقل ۶ کاراکتر باشد." });

        // Check duplicate phone or email
        var existingCustomers = await _customerRepository.GetAllAsync(
            q => q.Where(c => !c.Deleted),
            includeDeleted: false);

        if (!string.IsNullOrWhiteSpace(phone) &&
            existingCustomers.Any(c => NormalizePhone(c.Phone) == phone || NormalizePhone(c.Username) == phone))
        {
            return Conflict(new { message = "این شماره موبایل قبلاً ثبت شده است. لطفاً وارد حساب خود شوید." });
        }

        if (!string.IsNullOrWhiteSpace(email) &&
            existingCustomers.Any(c => string.Equals(c.Email, email, StringComparison.OrdinalIgnoreCase)))
        {
            return Conflict(new { message = "این ایمیل قبلاً ثبت شده است. لطفاً وارد حساب خود شوید." });
        }

        var now = DateTime.UtcNow;
        var customer = new Customer
        {
            CustomerGuid = Guid.NewGuid(),
            Username = !string.IsNullOrWhiteSpace(phone) ? phone : email,
            Email = email,
            Phone = phone,
            Firstname = firstName,
            Lastname = lastName,
            Active = true,
            Deleted = false,
            IsSystemAccount = false,
            SystemName = string.Empty,
            CreatedOnUtc = now,
            LastActivityDateUtc = now,
            LastLoginDateUtc = now,
            RegisteredInStoreId = 1,
            LastIpAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? string.Empty
        };

        await _customerRepository.InsertAsync(customer, publishEvent: false);

        // Save hashed password using SiteGeek's native IEncryptionService
        var saltKey = _encryptionService.CreateSaltKey(5);
        var hashedPassword = _encryptionService.CreatePasswordHash(password, saltKey, "SHA512");
        var customerPassword = new CustomerPassword
        {
            CustomerId = customer.Id,
            Password = hashedPassword,
            PasswordFormat = PasswordFormat.Hashed,
            PasswordSalt = saltKey,
            CreatedOnUtc = now
        };
        await _customerPasswordRepository.InsertAsync(customerPassword, publishEvent: false);

        // Assign "Registered" role so customer appears cleanly in Admin Panel
        var registeredRole = (await _customerRoleRepository.GetAllAsync(
            q => q.Where(r => r.SystemName == "Registered"))).FirstOrDefault();

        if (registeredRole != null)
        {
            await _customerRoleMappingRepository.InsertAsync(new CustomerCustomerRoleMapping
            {
                CustomerId = customer.Id,
                CustomerRoleId = registeredRole.Id
            }, publishEvent: false);
        }

        // Migrate any guest cart/wishlist items to the new account
        await MigrateGuestCartAsync(customer.Id);

        var token = AuthTokenHelper.GenerateToken(customer, _configuration);

        return Ok(new
        {
            token,
            user = await MapToUserDtoAsync(customer)
        });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (request == null)
            return BadRequest(new { message = "اطلاعات ورود ارسال نشده است." });

        var rawIdentifier = (request.Identifier ?? string.Empty).Trim();
        var password = request.Password ?? string.Empty;

        if (string.IsNullOrWhiteSpace(rawIdentifier) || string.IsNullOrWhiteSpace(password))
            return BadRequest(new { message = "شماره موبایل/ایمیل و رمز عبور الزامی است." });

        var normPhone = NormalizePhone(rawIdentifier);
        var normLower = ToAsciiDigits(rawIdentifier).Trim().ToLowerInvariant();

        var candidates = (await _customerRepository.GetAllAsync(
            q => q.Where(c => !c.Deleted && c.Active),
            includeDeleted: false)).ToList();

        var customer = candidates.FirstOrDefault(c =>
            (!string.IsNullOrWhiteSpace(normPhone) && NormalizePhone(c.Phone) == normPhone) ||
            (!string.IsNullOrWhiteSpace(c.Email) && string.Equals(c.Email.Trim(), normLower, StringComparison.OrdinalIgnoreCase)) ||
            (!string.IsNullOrWhiteSpace(c.Username) && (
                string.Equals(c.Username.Trim(), normLower, StringComparison.OrdinalIgnoreCase) ||
                (!string.IsNullOrWhiteSpace(normPhone) && NormalizePhone(c.Username) == normPhone)
            )));

        if (customer == null)
            return Unauthorized(new { message = "نام کاربری (موبایل/ایمیل) یا رمز عبور نادرست است." });

        var latestPassword = (await _customerPasswordRepository.GetAllAsync(
            q => q.Where(p => p.CustomerId == customer.Id).OrderByDescending(p => p.Id)))
            .FirstOrDefault();

        if (latestPassword == null || !VerifyPassword(latestPassword, password))
            return Unauthorized(new { message = "نام کاربری (موبایل/ایمیل) یا رمز عبور نادرست است." });

        customer.LastLoginDateUtc = DateTime.UtcNow;
        customer.LastActivityDateUtc = DateTime.UtcNow;
        await _customerRepository.UpdateAsync(customer, publishEvent: false);

        // Migrate guest cart & wishlist items to the signed-in account
        await MigrateGuestCartAsync(customer.Id);

        var token = AuthTokenHelper.GenerateToken(customer, _configuration);

        return Ok(new
        {
            token,
            user = await MapToUserDtoAsync(customer)
        });
    }

    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var customer = await GetAuthenticatedCustomerAsync();
        if (customer == null)
            return Unauthorized(new { message = "لطفاً وارد حساب کاربری خود شوید." });

        return Ok(new { user = await MapToUserDtoAsync(customer) });
    }

    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request)
    {
        var customer = await GetAuthenticatedCustomerAsync();
        if (customer == null)
            return Unauthorized(new { message = "لطفاً وارد حساب کاربری خود شوید." });

        if (request == null)
            return BadRequest(new { message = "اطلاعات پروفایل نامعتبر است." });

        var newPhone = NormalizePhone(request.Phone);
        var newEmail = (request.Email ?? string.Empty).Trim().ToLowerInvariant();

        if (!string.IsNullOrWhiteSpace(newPhone) && !Regex.IsMatch(newPhone, @"^09\d{9}$"))
            return BadRequest(new { message = "فرمت شماره موبایل معتبر نیست." });

        if (!string.IsNullOrWhiteSpace(newEmail) && !newEmail.Contains('@'))
            return BadRequest(new { message = "فرمت ایمیل معتبر نیست." });

        // Check uniqueness against other customers
        var others = (await _customerRepository.GetAllAsync(
            q => q.Where(c => !c.Deleted && c.Id != customer.Id),
            includeDeleted: false)).ToList();

        if (!string.IsNullOrWhiteSpace(newPhone) && others.Any(c => NormalizePhone(c.Phone) == newPhone))
            return Conflict(new { message = "این شماره موبایل برای حساب دیگری ثبت شده است." });

        if (!string.IsNullOrWhiteSpace(newEmail) && others.Any(c => string.Equals(c.Email, newEmail, StringComparison.OrdinalIgnoreCase)))
            return Conflict(new { message = "این ایمیل برای حساب دیگری ثبت شده است." });

        customer.Firstname = (request.FirstName ?? customer.Firstname ?? string.Empty).Trim();
        customer.Lastname = (request.LastName ?? customer.Lastname ?? string.Empty).Trim();
        if (!string.IsNullOrWhiteSpace(newPhone))
            customer.Phone = newPhone;
        if (request.Email != null)
            customer.Email = newEmail;
        if (request.NationalCode != null)
            customer.NationalCode = ToAsciiDigits(request.NationalCode).Trim();
        if (request.EconomicCode != null)
            customer.EconomicCode = ToAsciiDigits(request.EconomicCode).Trim();
        if (request.IbanNumber != null)
            customer.IBANNumber = ToAsciiDigits(request.IbanNumber).Trim();
        if (request.Company != null)
            customer.Company = request.Company.Trim();
        if (request.UseLegalInfo.HasValue)
            customer.UseLegalInfo = request.UseLegalInfo.Value;
        if (request.Gender != null)
            customer.Gender = request.Gender.Trim();

        customer.LastActivityDateUtc = DateTime.UtcNow;
        await _customerRepository.UpdateAsync(customer, publishEvent: false);

        return Ok(new
        {
            message = "اطلاعات کاربری با موفقیت ذخیره شد.",
            user = await MapToUserDtoAsync(customer)
        });
    }

    [HttpPost("logout")]
    public IActionResult Logout()
    {
        return Ok(new { ok = true });
    }

    [HttpPost("check-phone")]
    public async Task<IActionResult> CheckPhone([FromBody] CheckPhoneRequest request)
    {
        var phone = NormalizePhone(request?.Phone);
        if (!Regex.IsMatch(phone, @"^09\d{9}$"))
            return BadRequest(new { message = "فرمت شماره همراه معتبر نیست (مثال: ۰۹۱۲۳۴۵۶۷۸۹)." });

        var customer = await FindActiveCustomerByPhoneAsync(phone);
        return Ok(new
        {
            exists = customer != null,
            phone
        });
    }

    [HttpPost("otp/send")]
    public async Task<IActionResult> SendOtp([FromBody] SendOtpRequest request)
    {
        var phone = NormalizePhone(request?.Phone);
        var purpose = NormalizePurpose(request?.Purpose);

        if (!Regex.IsMatch(phone, @"^09\d{9}$"))
            return BadRequest(new { message = "فرمت شماره همراه معتبر نیست." });

        var customer = await FindActiveCustomerByPhoneAsync(phone);
        if ((purpose == "login" || purpose == "reset") && customer == null)
            return NotFound(new { message = "حسابی با این شماره همراه یافت نشد." });

        if (purpose == "signup" && customer != null)
            return Conflict(new { message = "این شماره همراه قبلاً ثبت شده است. لطفاً وارد حساب خود شوید." });

        PruneExpiredStores();
        var code = RandomNumberGenerator.GetInt32(1000, 10000).ToString();
        PruneExpiredStores();
        var key = $"{purpose}:{phone}";
        _otpStore[key] = new OtpRecord(code, DateTime.UtcNow.AddMinutes(2), 0);

        _logger.LogInformation("DaiTech OTP [{Purpose}] for {Phone}: {Code}", purpose, phone, code);

        return Ok(new
        {
            ok = true,
            expiresInSeconds = 59,
            devCode = _env.IsDevelopment() ? code : null
        });
    }

    [HttpPost("otp/verify")]
    public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpRequest request)
    {
        var phone = NormalizePhone(request?.Phone);
        var purpose = NormalizePurpose(request?.Purpose);
        var enteredCode = Regex.Replace(ToAsciiDigits(request?.Code), @"[^\d]", "");

        if (!Regex.IsMatch(phone, @"^09\d{9}$") || enteredCode.Length != 4)
            return BadRequest(new { message = "کد فعالسازی ۴ رقمی معتبر نیست." });

        PruneExpiredStores();
        var key = $"{purpose}:{phone}";
        if (!_otpStore.TryGetValue(key, out var record))
            return BadRequest(new { message = "کد فعالسازی منقضی شده یا وجود ندارد. لطفاً مجدداً درخواست دهید." });

        if (DateTime.UtcNow > record.ExpiresAtUtc)
        {
            _otpStore.TryRemove(key, out _);
            return BadRequest(new { message = "کد فعالسازی منقضی شده است. لطفاً کد جدید دریافت کنید." });
        }

        if (record.Attempts >= 5)
        {
            _otpStore.TryRemove(key, out _);
            return BadRequest(new { message = "تعداد تلاش‌های ناموفق بیش از حد مجاز است. لطفاً کد جدید دریافت کنید." });
        }

        if (!string.Equals(record.Code, enteredCode, StringComparison.Ordinal))
        {
            _otpStore[key] = record with { Attempts = record.Attempts + 1 };
            return BadRequest(new { message = "کد فعالسازی وارد شده نادرست است." });
        }

        _otpStore.TryRemove(key, out _);

        if (purpose == "login")
        {
            var customer = await FindActiveCustomerByPhoneAsync(phone);
            if (customer == null)
                return NotFound(new { message = "حسابی با این شماره همراه یافت نشد." });

            customer.LastLoginDateUtc = DateTime.UtcNow;
            customer.LastActivityDateUtc = DateTime.UtcNow;
            await _customerRepository.UpdateAsync(customer, publishEvent: false);
            await MigrateGuestCartAsync(customer.Id);

            var token = AuthTokenHelper.GenerateToken(customer, _configuration);
            return Ok(new
            {
                verified = true,
                token,
                user = await MapToUserDtoAsync(customer)
            });
        }

        var verificationToken = Convert.ToHexString(RandomNumberGenerator.GetBytes(24));
        _verifiedTokens[verificationToken] = new VerifiedTokenRecord(phone, purpose, DateTime.UtcNow.AddMinutes(10));

        return Ok(new
        {
            verified = true,
            verificationToken
        });
    }

    [HttpPost("complete-signup")]
    public async Task<IActionResult> CompleteSignup([FromBody] CompleteSignupRequest request)
    {
        var phone = NormalizePhone(request?.Phone);
        var tokenKey = (request?.VerificationToken ?? string.Empty).Trim();
        var password = request?.Password ?? string.Empty;

        if (!Regex.IsMatch(phone, @"^09\d{9}$"))
            return BadRequest(new { message = "شماره همراه معتبر نیست." });

        if (password.Length < 6)
            return BadRequest(new { message = "رمز عبور باید حداقل ۶ کاراکتر باشد." });

        if (!ValidateAndConsumeVerificationToken(tokenKey, phone, "signup"))
            return Unauthorized(new { message = "اعتبار کد تایید به پایان رسیده است. لطفاً مجدداً تلاش کنید." });

        if (await FindActiveCustomerByPhoneAsync(phone) != null)
            return Conflict(new { message = "این شماره همراه قبلاً ثبت شده است." });

        var now = DateTime.UtcNow;
        var customer = new Customer
        {
            CustomerGuid = Guid.NewGuid(),
            Username = phone,
            Email = string.Empty,
            Phone = phone,
            Firstname = string.Empty,
            Lastname = string.Empty,
            Active = true,
            Deleted = false,
            IsSystemAccount = false,
            SystemName = string.Empty,
            CreatedOnUtc = now,
            LastActivityDateUtc = now,
            LastLoginDateUtc = now,
            RegisteredInStoreId = 1,
            LastIpAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? string.Empty
        };

        await _customerRepository.InsertAsync(customer, publishEvent: false);

        var saltKey = _encryptionService.CreateSaltKey(5);
        var hashedPassword = _encryptionService.CreatePasswordHash(password, saltKey, "SHA512");
        await _customerPasswordRepository.InsertAsync(new CustomerPassword
        {
            CustomerId = customer.Id,
            Password = hashedPassword,
            PasswordFormat = PasswordFormat.Hashed,
            PasswordSalt = saltKey,
            CreatedOnUtc = now
        }, publishEvent: false);

        var registeredRole = (await _customerRoleRepository.GetAllAsync(
            q => q.Where(r => r.SystemName == "Registered"))).FirstOrDefault();

        if (registeredRole != null)
        {
            await _customerRoleMappingRepository.InsertAsync(new CustomerCustomerRoleMapping
            {
                CustomerId = customer.Id,
                CustomerRoleId = registeredRole.Id
            }, publishEvent: false);
        }

        await MigrateGuestCartAsync(customer.Id);
        var authToken = AuthTokenHelper.GenerateToken(customer, _configuration);

        return Ok(new
        {
            token = authToken,
            user = await MapToUserDtoAsync(customer)
        });
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        var phone = NormalizePhone(request?.Phone);
        var tokenKey = (request?.VerificationToken ?? string.Empty).Trim();
        var newPassword = request?.NewPassword ?? string.Empty;

        if (!Regex.IsMatch(phone, @"^09\d{9}$"))
            return BadRequest(new { message = "شماره همراه معتبر نیست." });

        if (newPassword.Length < 6)
            return BadRequest(new { message = "رمز عبور جدید باید حداقل ۶ کاراکتر باشد." });

        if (!ValidateAndConsumeVerificationToken(tokenKey, phone, "reset"))
            return Unauthorized(new { message = "اعتبار کد بازیابی به پایان رسیده است. لطفاً مجدداً تلاش کنید." });

        var customer = await FindActiveCustomerByPhoneAsync(phone);
        if (customer == null)
            return NotFound(new { message = "حسابی با این شماره همراه یافت نشد." });

        var now = DateTime.UtcNow;
        var saltKey = _encryptionService.CreateSaltKey(5);
        var hashedPassword = _encryptionService.CreatePasswordHash(newPassword, saltKey, "SHA512");
        await _customerPasswordRepository.InsertAsync(new CustomerPassword
        {
            CustomerId = customer.Id,
            Password = hashedPassword,
            PasswordFormat = PasswordFormat.Hashed,
            PasswordSalt = saltKey,
            CreatedOnUtc = now
        }, publishEvent: false);

        customer.LastActivityDateUtc = now;
        customer.LastLoginDateUtc = now;
        await _customerRepository.UpdateAsync(customer, publishEvent: false);
        await MigrateGuestCartAsync(customer.Id);

        var authToken = AuthTokenHelper.GenerateToken(customer, _configuration);
        return Ok(new
        {
            token = authToken,
            user = await MapToUserDtoAsync(customer)
        });
    }

    private async Task<Customer?> FindActiveCustomerByPhoneAsync(string normalizedPhone)
    {
        if (string.IsNullOrWhiteSpace(normalizedPhone))
            return null;

        var customers = await _customerRepository.GetAllAsync(
            q => q.Where(c => !c.Deleted && c.Active),
            includeDeleted: false);

        return customers.FirstOrDefault(c =>
            NormalizePhone(c.Phone) == normalizedPhone ||
            NormalizePhone(c.Username) == normalizedPhone);
    }

    private static string NormalizePurpose(string? raw)
    {
        return (raw ?? "login").Trim().ToLowerInvariant() switch
        {
            "signup" => "signup",
            "reset" => "reset",
            _ => "login"
        };
    }

    private static bool ValidateAndConsumeVerificationToken(string token, string phone, string expectedPurpose)
    {
        if (string.IsNullOrWhiteSpace(token))
            return false;

        if (!_verifiedTokens.TryRemove(token, out var record))
            return false;

        return DateTime.UtcNow <= record.ExpiresAtUtc
            && string.Equals(record.Phone, phone, StringComparison.Ordinal)
            && string.Equals(record.Purpose, expectedPurpose, StringComparison.Ordinal);
    }

    private static void PruneExpiredStores()
    {
        var now = DateTime.UtcNow;
        foreach (var kv in _otpStore)
        {
            if (kv.Value.ExpiresAtUtc < now)
                _otpStore.TryRemove(kv.Key, out _);
        }
        foreach (var kv in _verifiedTokens)
        {
            if (kv.Value.ExpiresAtUtc < now)
                _verifiedTokens.TryRemove(kv.Key, out _);
        }
    }

    private sealed record OtpRecord(string Code, DateTime ExpiresAtUtc, int Attempts);
    private sealed record VerifiedTokenRecord(string Phone, string Purpose, DateTime ExpiresAtUtc);

    private async Task<Customer?> GetAuthenticatedCustomerAsync()
    {
        var customerId = AuthTokenHelper.ValidateBearerHeader(Request, _configuration);
        if (!customerId.HasValue)
            return null;

        var customer = await _customerRepository.GetByIdAsync(customerId.Value, includeDeleted: false);
        if (customer == null || !customer.Active || customer.Deleted)
            return null;

        return customer;
    }

    private bool VerifyPassword(CustomerPassword saved, string enteredPassword)
    {
        if (string.IsNullOrEmpty(saved.Password))
            return false;

        return saved.PasswordFormat switch
        {
            PasswordFormat.Clear => string.Equals(saved.Password, enteredPassword, StringComparison.Ordinal),
            PasswordFormat.Encrypted => string.Equals(
                saved.Password,
                _encryptionService.EncryptText(enteredPassword),
                StringComparison.Ordinal),
            PasswordFormat.Hashed =>
                string.Equals(saved.Password, _encryptionService.CreatePasswordHash(enteredPassword, saved.PasswordSalt, "SHA512"), StringComparison.OrdinalIgnoreCase) ||
                string.Equals(saved.Password, _encryptionService.CreatePasswordHash(enteredPassword, saved.PasswordSalt, "SHA256"), StringComparison.OrdinalIgnoreCase) ||
                string.Equals(saved.Password, _encryptionService.CreatePasswordHash(enteredPassword, saved.PasswordSalt, "SHA1"), StringComparison.OrdinalIgnoreCase),
            _ => false
        };
    }

    private async Task MigrateGuestCartAsync(int targetCustomerId)
    {
        var rawGuid = Request.Headers["X-Guest-Id"].FirstOrDefault();
        if (!Guid.TryParse(rawGuid, out var guestGuid))
            return;

        var guest = (await _customerRepository.GetAllAsync(
            q => q.Where(c => c.CustomerGuid == guestGuid && !c.Deleted && c.Id != targetCustomerId),
            includeDeleted: false)).FirstOrDefault();

        if (guest == null)
            return;

        var guestItems = (await _cartRepository.GetAllAsync(
            q => q.Where(i => i.CustomerId == guest.Id))).ToList();

        if (guestItems.Count > 0)
        {
            var targetItems = (await _cartRepository.GetAllAsync(
                q => q.Where(i => i.CustomerId == targetCustomerId))).ToList();

            foreach (var item in guestItems)
            {
                var duplicate = targetItems.FirstOrDefault(t =>
                    t.ShoppingCartTypeId == item.ShoppingCartTypeId &&
                    t.ProductId == item.ProductId &&
                    string.Equals(t.AttributesXml ?? string.Empty, item.AttributesXml ?? string.Empty, StringComparison.Ordinal));

                if (duplicate != null)
                {
                    if (item.ShoppingCartTypeId == (int)ShoppingCartType.ShoppingCart)
                    {
                        duplicate.Quantity += item.Quantity;
                        duplicate.UpdatedOnUtc = DateTime.UtcNow;
                        await _cartRepository.UpdateAsync(duplicate, publishEvent: false);
                    }
                    await _cartRepository.DeleteAsync(item, publishEvent: false);
                }
                else
                {
                    item.CustomerId = targetCustomerId;
                    item.UpdatedOnUtc = DateTime.UtcNow;
                    await _cartRepository.UpdateAsync(item, publishEvent: false);
                }
            }
        }

        // Also migrate guest product satisfaction votes to the authenticated account
        var guestVoteKey = $"vote:{guest.Id}";
        var targetVoteKey = $"vote:{targetCustomerId}";
        var guestVotes = (await _genericAttributeRepository.GetAllAsync(
            q => q.Where(a => a.KeyGroup == "ProductSatisfaction" && a.Key == guestVoteKey))).ToList();

        foreach (var gv in guestVotes)
        {
            var existingTargetVote = (await _genericAttributeRepository.GetAllAsync(
                q => q.Where(a => a.KeyGroup == "ProductSatisfaction" && a.EntityId == gv.EntityId && a.Key == targetVoteKey)))
                .FirstOrDefault();

            if (existingTargetVote != null)
            {
                await _genericAttributeRepository.DeleteAsync(gv, publishEvent: false);
            }
            else
            {
                gv.Key = targetVoteKey;
                gv.CreatedOrUpdatedDateUtc = DateTime.UtcNow;
                await _genericAttributeRepository.UpdateAsync(gv, publishEvent: false);
            }
        }
    }

    private static string ToAsciiDigits(string? input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;

        var sb = new StringBuilder(input.Length);
        foreach (var ch in input)
        {
            if (ch >= '\u06F0' && ch <= '\u06F9')
                sb.Append((char)('0' + (ch - '\u06F0')));
            else if (ch >= '\u0660' && ch <= '\u0669')
                sb.Append((char)('0' + (ch - '\u0660')));
            else
                sb.Append(ch);
        }
        return sb.ToString();
    }

    private static string NormalizePhone(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return string.Empty;

        var digits = Regex.Replace(ToAsciiDigits(raw), @"[^\d]", "");
        if (digits.StartsWith("98") && digits.Length == 12)
            digits = "0" + digits[2..];
        else if (digits.StartsWith("9") && digits.Length == 10)
            digits = "0" + digits;

        return digits;
    }

    private async Task<UserProfileDto> MapToUserDtoAsync(Customer c)
    {
        var dto = MapToUserDto(c);
        var history = (await _rewardPointsRepository.GetAllAsync(
            q => q.Where(r => r.CustomerId == c.Id).OrderByDescending(r => r.Id))).ToList();
        var latest = history.FirstOrDefault();
        var balance = Math.Max(0, latest?.PointsBalance ?? history.Sum(h => h.Points));
        dto.PointsBalance = balance;
        dto.TierName = balance >= 2000 ? "سطح طلایی" : balance >= 500 ? "سطح نقره‌ای" : "سطح برنزی";
        return dto;
    }

    private static UserProfileDto MapToUserDto(Customer c) => new()
    {
        Id = c.Id,
        FirstName = c.Firstname ?? string.Empty,
        LastName = c.Lastname ?? string.Empty,
        FullName = $"{c.Firstname} {c.Lastname}".Trim(),
        Phone = c.Phone ?? string.Empty,
        Email = c.Email ?? string.Empty,
        Username = c.Username ?? string.Empty,
        NationalCode = c.NationalCode ?? string.Empty,
        EconomicCode = c.EconomicCode ?? string.Empty,
        IbanNumber = c.IBANNumber ?? string.Empty,
        Company = c.Company ?? string.Empty,
        UseLegalInfo = c.UseLegalInfo ?? false,
        Gender = c.Gender ?? string.Empty,
        TierName = "سطح برنزی"
    };

    public sealed class RegisterRequest
    {
        [JsonProperty("firstName")]
        public string FirstName { get; set; } = string.Empty;
        [JsonProperty("lastName")]
        public string LastName { get; set; } = string.Empty;
        [JsonProperty("phone")]
        public string Phone { get; set; } = string.Empty;
        [JsonProperty("email")]
        public string Email { get; set; } = string.Empty;
        [JsonProperty("password")]
        public string Password { get; set; } = string.Empty;
    }

    public sealed class LoginRequest
    {
        [JsonProperty("identifier")]
        public string Identifier { get; set; } = string.Empty;
        [JsonProperty("password")]
        public string Password { get; set; } = string.Empty;
    }

    public sealed class UpdateProfileRequest
    {
        [JsonProperty("firstName")]
        public string? FirstName { get; set; }
        [JsonProperty("lastName")]
        public string? LastName { get; set; }
        [JsonProperty("phone")]
        public string? Phone { get; set; }
        [JsonProperty("email")]
        public string? Email { get; set; }
        [JsonProperty("nationalCode")]
        public string? NationalCode { get; set; }
        [JsonProperty("economicCode")]
        public string? EconomicCode { get; set; }
        [JsonProperty("ibanNumber")]
        public string? IbanNumber { get; set; }
        [JsonProperty("company")]
        public string? Company { get; set; }
        [JsonProperty("useLegalInfo")]
        public bool? UseLegalInfo { get; set; }
        [JsonProperty("gender")]
        public string? Gender { get; set; }
    }

    public sealed class UserProfileDto
    {
        [JsonProperty("id")]
        public int Id { get; set; }
        [JsonProperty("firstName")]
        public string FirstName { get; set; } = string.Empty;
        [JsonProperty("lastName")]
        public string LastName { get; set; } = string.Empty;
        [JsonProperty("fullName")]
        public string FullName { get; set; } = string.Empty;
        [JsonProperty("phone")]
        public string Phone { get; set; } = string.Empty;
        [JsonProperty("email")]
        public string Email { get; set; } = string.Empty;
        [JsonProperty("username")]
        public string Username { get; set; } = string.Empty;
        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; } = string.Empty;
        [JsonProperty("economicCode")]
        public string EconomicCode { get; set; } = string.Empty;
        [JsonProperty("ibanNumber")]
        public string IbanNumber { get; set; } = string.Empty;
        [JsonProperty("company")]
        public string Company { get; set; } = string.Empty;
        [JsonProperty("useLegalInfo")]
        public bool UseLegalInfo { get; set; }
        [JsonProperty("gender")]
        public string Gender { get; set; } = string.Empty;
        [JsonProperty("pointsBalance")]
        public int PointsBalance { get; set; }
        [JsonProperty("tierName")]
        public string TierName { get; set; } = "سطح برنزی";
    }

    public sealed class CheckPhoneRequest
    {
        [JsonProperty("phone")]
        public string Phone { get; set; } = string.Empty;
    }

    public sealed class SendOtpRequest
    {
        [JsonProperty("phone")]
        public string Phone { get; set; } = string.Empty;
        [JsonProperty("purpose")]
        public string Purpose { get; set; } = "login";
    }

    public sealed class VerifyOtpRequest
    {
        [JsonProperty("phone")]
        public string Phone { get; set; } = string.Empty;
        [JsonProperty("code")]
        public string Code { get; set; } = string.Empty;
        [JsonProperty("purpose")]
        public string Purpose { get; set; } = "login";
    }

    public sealed class CompleteSignupRequest
    {
        [JsonProperty("phone")]
        public string Phone { get; set; } = string.Empty;
        [JsonProperty("verificationToken")]
        public string VerificationToken { get; set; } = string.Empty;
        [JsonProperty("password")]
        public string Password { get; set; } = string.Empty;
    }

    public sealed class ResetPasswordRequest
    {
        [JsonProperty("phone")]
        public string Phone { get; set; } = string.Empty;
        [JsonProperty("verificationToken")]
        public string VerificationToken { get; set; } = string.Empty;
        [JsonProperty("newPassword")]
        public string NewPassword { get; set; } = string.Empty;
    }
}
