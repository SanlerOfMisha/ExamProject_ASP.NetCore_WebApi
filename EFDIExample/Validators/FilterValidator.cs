using EFDIExample.Contracts;
using FluentValidation;

namespace EFDIExample.Validators
{
    public class FilterValidator:AbstractValidator<FilterRequest>
    {
        public FilterValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(50);
            RuleFor(x => x.Description).NotEmpty().MaximumLength(50);
            RuleFor(x => x.Country).NotEmpty().MaximumLength(50);
            RuleFor(x => x.Key).NotEmpty().MaximumLength(50);
            RuleFor(x => x.Genre).NotEmpty().MaximumLength(50);
        }
    }
}
