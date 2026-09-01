using FluentValidation;

namespace MiApp.Application.Features.Orders.Commands.UpdateOrder;

public class UpdateOrderCommandValidator : AbstractValidator<UpdateOrderCommand>
{
    public UpdateOrderCommandValidator()
    {
        RuleFor(x => x.OrderId)
            .NotEmpty()
            .WithMessage("El ID de la orden es obligatorio");

        RuleFor(x => x.Action)
            .NotEmpty()
            .WithMessage("La acción es obligatoria")
            .Must(a => a.ToLowerInvariant() is "confirm" or "cancel")
            .WithMessage("La acción debe ser 'Confirm' o 'Cancel'");
    }
}
