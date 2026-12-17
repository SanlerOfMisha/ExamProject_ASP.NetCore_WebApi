using EFDIExample.Contracts;
using FluentValidation;

namespace EFDIExample.Validators
{
    public class MovieRequestValidator : AbstractValidator<MovieRequest>
    {
        public MovieRequestValidator()
        {
            RuleFor(x => x.Description).NotEmpty();
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.Genre).NotEmpty();
            RuleFor(x => x.MovieUrl).NotEmpty();
            RuleFor(x => x.Director).NotEmpty();
            RuleFor(x => x.PosterUrl).NotEmpty();
            RuleFor(x => x.Country).NotEmpty();
        }
    }
}
