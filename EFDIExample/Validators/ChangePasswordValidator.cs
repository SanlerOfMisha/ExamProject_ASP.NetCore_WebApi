using EFDIExample.Contracts;
using FluentValidation;

namespace EFDIExample.Validators
{
    public class ChangePasswordValidator : AbstractValidator<ChangePasswordRequest>
    {
        public ChangePasswordValidator()
        {
            RuleFor(x => x.CurrentPassword)
                .NotEmpty().WithMessage("Current password is required")
                .MinimumLength(6).WithMessage("Current password must be at least 6 characters long");

            RuleFor(x => x.NewPassword)
                .NotEmpty().WithMessage("Current password is required")
                .MinimumLength(6).WithMessage("Current password must be at least 6 characters long");
            RuleFor(x => x.ConfirmPassword)
                .Equal(x => x.NewPassword).WithMessage("Confirm password must match the new password.");
            
        }
    }
}
