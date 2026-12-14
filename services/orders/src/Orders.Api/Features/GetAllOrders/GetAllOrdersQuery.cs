using MediatR;
using Orders.Api.Dtos;
using Orders.Api.Services;

namespace Orders.Api.Features.GetAllOrders;

public sealed record GetAllOrdersQuery : IRequest<IReadOnlyList<OrderDto>>;

public class GetAllOrdersQueryHandler : IRequestHandler<GetAllOrdersQuery, IReadOnlyList<OrderDto>>
{
    private readonly OrderService _orderService;

    public GetAllOrdersQueryHandler(OrderService orderService)
    {
        _orderService = orderService;
    }

    public async Task<IReadOnlyList<OrderDto>> Handle(GetAllOrdersQuery request, CancellationToken cancellationToken)
    {
        var orders = await _orderService.GetAllAsync(cancellationToken);
        return orders.Select(OrderMapper.ToDto).ToList();
    }
}
