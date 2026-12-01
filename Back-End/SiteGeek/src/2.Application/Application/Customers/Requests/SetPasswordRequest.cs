using SharedKernel.Enums;

namespace Application.Customers.Requests;

/// <summary>
/// Change password request
/// </summary>
public class SetPasswordRequest
{
    /// <summary>
    /// A value indicating whether we should validate request
    /// </summary>
    public bool ValidateRequest { get; set; }

    /// <summary>
    /// Password format
    /// </summary>
    public PasswordFormat NewPasswordFormat { get; set; }

    /// <summary>
    /// New password
    /// </summary>
    public string NewPassword { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public string ConfirmNewPassword { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public string UserName { get; set; }

    /// <summary>
    /// Hashed password format (e.g. SHA1, SHA512)
    /// </summary>
    public string HashedPasswordFormat { get; set; }


    /// <summary>
    /// Ctor
    /// </summary>
    /// <param name="validateRequest">A value indicating whether we should validate request</param>
    /// <param name="userName">Username</param>
    /// <param name="newPasswordFormat">Password format</param>
    /// <param name="newPassword">New password</param>
    /// <param name="confirmNewPassword">Confirm new password</param>
    /// <param name="hashedPasswordFormat">Hashed password format</param>
    public SetPasswordRequest(bool validateRequest, string userName,
        PasswordFormat newPasswordFormat, string newPassword, string confirmNewPassword = "",
        string hashedPasswordFormat = null)
    {
        ValidateRequest = validateRequest;
        NewPasswordFormat = newPasswordFormat;
        NewPassword = newPassword;
        ConfirmNewPassword = confirmNewPassword;
        HashedPasswordFormat = hashedPasswordFormat;
        UserName = userName;
    }
}