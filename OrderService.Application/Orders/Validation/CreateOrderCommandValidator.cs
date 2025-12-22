using FluentValidation;
using OrderService.Application.Orders.Commands.CreateOrder;

namespace OrderService.Application.Orders.Validation
{
    public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
    {
        public CreateOrderCommandValidator()
        {
            RuleFor(x => x.Order.UserId)
                .NotEmpty().WithMessage("UserId is required");

            RuleFor(x => x.Order.VinylId)
                .NotEmpty().WithMessage("VinylId is required");

            RuleFor(x => x.Order.Quantity)
                .GreaterThan(0).WithMessage("Quantity must be greater than 0");

            RuleFor(x => x.Order.UnitPrice)
                .GreaterThan(0).WithMessage("UnitPrice must be greater than 0");
        }
    }
}
