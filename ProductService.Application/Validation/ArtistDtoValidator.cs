using FluentValidation;
using ProductService.Application.Dto;

namespace ProductService.Application.Validation
{
    public class ArtistDtoValidator : AbstractValidator<ArtistDto>
    {
        public ArtistDtoValidator()
        {

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Artist name is required.")
                .MaximumLength(100);

            RuleFor(x => x.Country)
                .NotEmpty().WithMessage("Country is required.")
                .MaximumLength(100);
        }

    }
}
