using MediatR;
using Payments.Api.Dtos;
using Payments.Api.Services;

namespace Payments.Api.Features.ConfirmPayment;

public sealed record ConfirmPaymentCommand(Guid PaymentId, Guid UserId, bool IsAdmin, bool SimulateFailure)
    : IRequest<PaymentDto>;

public sealed class ConfirmPaymentHandler : IRequestHandler<ConfirmPaymentCommand, PaymentDto>
{
    private readonly PaymentService _paymentService;

    public ConfirmPaymentHandler(PaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    public async Task<PaymentDto> Handle(ConfirmPaymentCommand request, CancellationToken cancellationToken)
    {
        var payment = await _paymentService.ConfirmAsync(
            request.PaymentId,
            request.UserId,
            request.IsAdmin,
            request.SimulateFailure,
            cancellationToken);

        return PaymentMapper.ToDto(payment);
    }
}
