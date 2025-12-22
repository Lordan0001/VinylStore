using FluentValidation;
using OrderService.Application.Users.Commands.CreateUser;

namespace OrderService.Application.Users.Validation
{
    public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
    {
        public CreateUserCommandValidator()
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
