using EFDIExample.Contracts;
using FluentValidation;

namespace EFDIExample.Validators
{
    public class IndentityLoginValidator : AbstractValidator<IdentityLoginRequest>
    {
        public IndentityLoginValidator()
        {
            RuleFor(x => x.Login)
                .NotEmpty()
                .MinimumLength(3)
                .MaximumLength(50);

            RuleFor(x => x.Password)
                .NotEmpty()
                .MinimumLength(6)
                .MaximumLength(100);

        }
    }
}
