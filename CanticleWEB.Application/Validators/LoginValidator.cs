using CanticleWEB.Application.DTOs;
using FluentValidation;

namespace CanticleWEB.Application.Validators;

public class LoginValidator : AbstractValidator<LoginDto>
{
    public LoginValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("UserId is required")
            .Length(3, 50).WithMessage("UserId must be between 3 and 50 characters");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required")
            .Length(6, 100).WithMessage("Password must be between 6 and 100 characters");
    }
}
