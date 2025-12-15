using FluentValidation;
using ProductService.Application.Dto;
using ProductService.Application.Interfaces.Repositories;

namespace ProductService.Application.Validation
{
    public class AlbumDtoValidator : AbstractValidator<AlbumDto>
    {
        public AlbumDtoValidator(IArtistRepository artistRepository)
        {
            RuleFor(x => x.Title)
                .NotEmpty()
                .MaximumLength(200);

            RuleFor(x => x.ArtistId)
                .NotEqual(Guid.Empty)
                .MustAsync(async (artistId, _) => await artistRepository.ExistsByIdAsync(artistId))
                .WithMessage("Artist does not exist.");
        }
    }
}