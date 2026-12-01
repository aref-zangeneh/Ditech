using Application.Authentication.MultiFactor.Models;
using FluentValidation;

namespace Application.Authentication.MultiFactor.Validators
{
    public class TokenModelValidator : AbstractValidator<TokenModel>
    {
        public TokenModelValidator()
        {
            RuleFor(x => x.Token)
                .NotEmpty().WithMessage("Field cannot be empty. Enter the code from the Google Authenticator app on your mobile phone.")
                .Length(6).WithMessage("Field must be 6 digits. Enter the code from the Google Authenticator app on your mobile phone.");
        }
    }
}