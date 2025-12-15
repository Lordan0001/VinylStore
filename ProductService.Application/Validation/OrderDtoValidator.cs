using FluentValidation;
using ProductService.Application.Dto;
using ProductService.Application.Interfaces.Repositories;

namespace ProductService.Application.Validation
{
    public class OrderDtoValidator : AbstractValidator<OrderDto>
    {
        public OrderDtoValidator(
        IVinylRepository vinylRepository)
        {

            RuleFor(x => x.VinylId)
                 .NotEqual(Guid.Empty)
                 .MustAsync(async (vinylId, _) => await vinylRepository.ExistsByIdAsync(vinylId))
                 .WithMessage("Vinyl record does not exist.");

            RuleFor(x => x.Quantity)
                .GreaterThan(0)
                .WithMessage("Quantity must be at least 1.");

            RuleFor(x => x.UnitPrice)
                .GreaterThan(0)
                .WithMessage("UnitPrice must be greater than zero.");
        }

    }
}
