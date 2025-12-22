using FluentValidation;
using OrderService.Application.Users.Commands.UpdateUser;

namespace OrderService.Application.Users.Validation
{
    public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
    {
        public UpdateUserCommandValidator()
        {
            RuleFor(x => x.User.UserName)
                .NotEmpty().WithMessage("UserName is required")
                .MaximumLength(100).WithMessage("UserName must not exceed 100 characters");

            RuleFor(x => x.User.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Invalid email format");
        }
    }
}
