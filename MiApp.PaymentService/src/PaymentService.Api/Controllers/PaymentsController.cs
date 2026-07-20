using MediatR;
using Microsoft.AspNetCore.Mvc;
using PaymentService.Application.Features.Payments.Commands.ProcessPayment;
using PaymentService.Application.Features.Payments.Queries.GetAllPayments;
using PaymentService.Application.Features.Payments.Queries.GetPaymentById;

namespace PaymentService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PaymentsController(IMediator mediator) => _mediator = mediator;

    /// <summary>
    /// Procesa un pago: recibe { orderId, amount } y devuelve { status, transactionId }.
    /// Regla: se aprueba si el monto es menor a 100.000; si no, se rechaza.
    /// </summary>
    [HttpPost("process")]
    [ProducesResponseType(typeof(ProcessPaymentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Process(
        [FromBody] ProcessPaymentCommand cmd, CancellationToken ct)
    {
        var result = await _mediator.Send(cmd, ct);
        return Ok(result);
    }

    /// <summary>Lista todos los pagos procesados (auditoría).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<PaymentDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetAllPaymentsQuery(), ct);
        return Ok(result);
    }

    /// <summary>Obtiene un pago por su Id.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(PaymentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetPaymentByIdQuery(id), ct);
        return Ok(result);
    }
}
