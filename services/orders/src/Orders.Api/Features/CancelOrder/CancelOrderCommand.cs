using MediatR;
using Orders.Api.Dtos;
using Orders.Api.Services;

namespace Orders.Api.Features.CancelOrder;

public sealed record CancelOrderCommand(Guid OrderId, Guid UserId, bool IsAdmin) : IRequest<OrderDto>;

public class CancelOrderCommandHandler : IRequestHandler<CancelOrderCommand, OrderDto>
{
    private readonly OrderService _orderService;

    public CancelOrderCommandHandler(OrderService orderService)
    {
        _orderService = orderService;
    }

    public async Task<OrderDto> Handle(CancelOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _orderService.GetByIdAsync(request.OrderId, cancellationToken)
            ?? throw new NotFoundException($"Order '{request.OrderId}' was not found.");

        if (!request.IsAdmin && order.UserId != request.UserId)
        {
            throw new ForbiddenException("You are not allowed to cancel this order.");
        }

        var cancelled = await _orderService.CancelAsync(order, cancellationToken);
        return OrderMapper.ToDto(cancelled);
    }
}
