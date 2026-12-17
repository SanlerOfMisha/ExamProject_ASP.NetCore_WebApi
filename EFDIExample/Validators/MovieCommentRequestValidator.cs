using EFDIExample.Contracts;
using FluentValidation;

namespace EFDIExample.Validators
{
    public class MovieCommentRequestValidator : AbstractValidator<MovieCommentRequest>
    {
        public MovieCommentRequestValidator()
        {
            RuleFor(x => x.Comment)
                .NotEmpty();

            RuleFor(x => x.MovieTitle)
                .NotEmpty();
        }
    }
}
