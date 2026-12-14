using MediatR;
using Orders.Api.Dtos;
using Orders.Api.Services;

namespace Orders.Api.Features.GetOrderById;

public sealed record GetOrderByIdQuery(Guid OrderId, Guid UserId, bool IsAdmin) : IRequest<OrderDto>;

public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, OrderDto>
{
    private readonly OrderService _orderService;

    public GetOrderByIdQueryHandler(OrderService orderService)
    {
        _orderService = orderService;
    }

    public async Task<OrderDto> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var order = await _orderService.GetByIdAsync(request.OrderId, cancellationToken)
            ?? throw new NotFoundException($"Order '{request.OrderId}' was not found.");

        if (!request.IsAdmin && order.UserId != request.UserId)
        {
            throw new ForbiddenException("You are not allowed to access this order.");
        }

        return OrderMapper.ToDto(order);
    }
}
