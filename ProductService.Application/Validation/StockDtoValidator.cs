using FluentValidation;
using ProductService.Application.Dto;
using ProductService.Application.Interfaces.Repositories;

namespace ProductService.Application.Validation
{
    public class StockDtoValidator : AbstractValidator<StockDto>
    {
        public StockDtoValidator(IVinylRepository vinylRepository)
        {

            RuleFor(x => x.VinylId)
                .NotEqual(Guid.Empty).WithMessage("VinylId is required.")
                .MustAsync(async (vinylId, _) => await vinylRepository.ExistsByIdAsync(vinylId))
                .WithMessage("Specified vinyl id record does not exist.");

            RuleFor(x => x.Quantity)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Quantity must be greater than or equal to zero.");
        }
    }
}
