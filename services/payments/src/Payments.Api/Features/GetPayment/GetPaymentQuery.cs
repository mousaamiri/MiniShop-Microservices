using MediatR;
using Payments.Api.Dtos;
using Payments.Api.Services;

namespace Payments.Api.Features.GetPayment;

public sealed record GetPaymentQuery(Guid PaymentId, Guid UserId, bool IsAdmin) : IRequest<PaymentDto>;

public sealed class GetPaymentHandler : IRequestHandler<GetPaymentQuery, PaymentDto>
{
    private readonly PaymentService _paymentService;

    public GetPaymentHandler(PaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    public async Task<PaymentDto> Handle(GetPaymentQuery request, CancellationToken cancellationToken)
    {
        var payment = await _paymentService.GetByIdAsync(request.PaymentId, request.UserId, request.IsAdmin, cancellationToken);
        return PaymentMapper.ToDto(payment);
    }
}
