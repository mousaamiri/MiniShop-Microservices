using MediatR;
using Payments.Api.Dtos;
using Payments.Api.Services;

namespace Payments.Api.Features.GetMyPayments;

public sealed record GetMyPaymentsQuery(Guid UserId) : IRequest<IReadOnlyList<PaymentDto>>;

public sealed class GetMyPaymentsHandler : IRequestHandler<GetMyPaymentsQuery, IReadOnlyList<PaymentDto>>
{
    private readonly PaymentService _paymentService;

    public GetMyPaymentsHandler(PaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    public async Task<IReadOnlyList<PaymentDto>> Handle(GetMyPaymentsQuery request, CancellationToken cancellationToken)
    {
        var payments = await _paymentService.GetMineAsync(request.UserId, cancellationToken);
        return PaymentMapper.ToDtoList(payments);
    }
}
