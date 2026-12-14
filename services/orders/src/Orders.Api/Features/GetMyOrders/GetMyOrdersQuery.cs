using MediatR;
using Orders.Api.Dtos;
using Orders.Api.Services;

namespace Orders.Api.Features.GetMyOrders;

public sealed record GetMyOrdersQuery(Guid UserId) : IRequest<IReadOnlyList<OrderDto>>;

public class GetMyOrdersQueryHandler : IRequestHandler<GetMyOrdersQuery, IReadOnlyList<OrderDto>>
{
    private readonly OrderService _orderService;

    public GetMyOrdersQueryHandler(OrderService orderService)
    {
        _orderService = orderService;
    }

    public async Task<IReadOnlyList<OrderDto>> Handle(GetMyOrdersQuery request, CancellationToken cancellationToken)
    {
        var orders = await _orderService.GetForUserAsync(request.UserId, cancellationToken);
        return orders.Select(OrderMapper.ToDto).ToList();
    }
}
