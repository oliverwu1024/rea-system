
using FluentValidation;
using Recam.Service.DTOs;

namespace Recam.Service.Validators;

public class LoginRequestValidator: AbstractValidator<LoginRequestDto>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Email format is invalid.");
        
        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required");
    }
}
