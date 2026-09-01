using FluentValidation;

namespace MiApp.Application.Features.Auth.Commands.Login;

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(c => c.Email)
            .NotEmpty().WithMessage("El email es obligatorio.")
            .EmailAddress().WithMessage("El formato del email es inválido.");

        RuleFor(c => c.Password)
            .NotEmpty().WithMessage("La contraseña es obligatoria.");
    }
}
