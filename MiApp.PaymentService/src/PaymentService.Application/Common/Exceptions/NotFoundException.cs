namespace PaymentService.Application.Common.Exceptions;

public class NotFoundException : Exception
{
    public NotFoundException(string name, object key)
        : base($"{name} con id '{key}' no fue encontrado.") { }
}
