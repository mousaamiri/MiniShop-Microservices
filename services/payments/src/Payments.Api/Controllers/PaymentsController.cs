using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Payments.Api.Dtos;
using Payments.Api.Features.ConfirmPayment;
using Payments.Api.Features.CreatePayment;
using Payments.Api.Features.GetAllPayments;
using Payments.Api.Features.GetMyPayments;
using Payments.Api.Features.GetPayment;
using Payments.Api.Services;

namespace Payments.Api.Controllers;

[ApiController]
[Route("api/v1/payments")]
[Authorize]
public sealed class PaymentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PaymentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<ActionResult<PaymentDto>> Create(
        [FromBody] CreatePaymentRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreatePaymentCommand(User.GetUserId(), request.OrderId, request.Amount);
        var payment = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = payment.Id }, payment);
    }

    [HttpPost("{id:guid}/confirm")]
    public async Task<ActionResult<PaymentDto>> Confirm(
        Guid id,
        [FromQuery] bool simulateFailure,
        CancellationToken cancellationToken)
    {
        var command = new ConfirmPaymentCommand(id, User.GetUserId(), User.IsAdmin(), simulateFailure);
        var payment = await _mediator.Send(command, cancellationToken);
        return Ok(payment);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PaymentDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetPaymentQuery(id, User.GetUserId(), User.IsAdmin());
        var payment = await _mediator.Send(query, cancellationToken);
        return Ok(payment);
    }

    [HttpGet("mine")]
    public async Task<ActionResult<IReadOnlyList<PaymentDto>>> GetMine(CancellationToken cancellationToken)
    {
        var payments = await _mediator.Send(new GetMyPaymentsQuery(User.GetUserId()), cancellationToken);
        return Ok(payments);
    }

    [HttpGet]
    [Authorize(Policy = "Admin")]
    public async Task<ActionResult<IReadOnlyList<PaymentDto>>> GetAll(CancellationToken cancellationToken)
    {
        var payments = await _mediator.Send(new GetAllPaymentsQuery(), cancellationToken);
        return Ok(payments);
    }
}
