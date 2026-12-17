using EFDIExample.Contracts;
using FluentValidation;

namespace EFDIExample.Validators
{
    public class RefreshTokenValidator : AbstractValidator<RefreshTokenRequest>
    {
        public RefreshTokenValidator()
        {
            RuleFor(x => x.RefreshToken)
                .NotEmpty().WithMessage("Refresh token is required")
                .Length(64).WithMessage("Refresh token must be 64 characters long.");
        }
    }
}
