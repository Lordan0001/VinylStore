using FluentValidation;
using ProductService.Application.Dto;
using ProductService.Application.Interfaces.Repositories;


namespace ProductService.Application.Validation
{
    public class VinylDtoValidator : AbstractValidator<VinylDto>
    {
        public VinylDtoValidator(IAlbumRepository albumRepository)
        {

            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(200);

            RuleFor(x => x.Description)
                .MaximumLength(1000)
                .When(x => x.Description != null);

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Price must be greater than zero.");

            RuleFor(x => x.AlbumId)
                .NotEqual(Guid.Empty)
                .MustAsync(async (albumId, _) => await albumRepository.ExistsByIdAsync(albumId))
                .WithMessage("Album id does not exist.");
        }
    }
}
