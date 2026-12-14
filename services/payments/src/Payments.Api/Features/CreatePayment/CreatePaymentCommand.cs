using MediatR;
using Payments.Api.Dtos;
using Payments.Api.Services;

namespace Payments.Api.Features.CreatePayment;

public sealed record CreatePaymentCommand(Guid UserId, Guid OrderId, decimal Amount) : IRequest<PaymentDto>;

public sealed class CreatePaymentHandler : IRequestHandler<CreatePaymentCommand, PaymentDto>
{
    private readonly PaymentService _paymentService;

    public CreatePaymentHandler(PaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    public async Task<PaymentDto> Handle(CreatePaymentCommand request, CancellationToken cancellationToken)
    {
        var payment = await _paymentService.CreateAsync(request.UserId, request.OrderId, request.Amount, cancellationToken);
        return PaymentMapper.ToDto(payment);
    }
}
