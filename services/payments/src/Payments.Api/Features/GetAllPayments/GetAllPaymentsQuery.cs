using MediatR;
using Payments.Api.Dtos;
using Payments.Api.Services;

namespace Payments.Api.Features.GetAllPayments;

public sealed record GetAllPaymentsQuery : IRequest<IReadOnlyList<PaymentDto>>;

public sealed class GetAllPaymentsHandler : IRequestHandler<GetAllPaymentsQuery, IReadOnlyList<PaymentDto>>
{
    private readonly PaymentService _paymentService;

    public GetAllPaymentsHandler(PaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    public async Task<IReadOnlyList<PaymentDto>> Handle(GetAllPaymentsQuery request, CancellationToken cancellationToken)
    {
        var payments = await _paymentService.GetAllAsync(cancellationToken);
        return PaymentMapper.ToDtoList(payments);
    }
}
