using MediatR;
using Orders.Api.Dtos;
using Orders.Api.Entities;
using Orders.Api.Services;

namespace Orders.Api.Features.UpdateOrderStatus;

public sealed record UpdateOrderStatusCommand(Guid OrderId, OrderStatus Status) : IRequest<OrderDto>;

public class UpdateOrderStatusCommandHandler : IRequestHandler<UpdateOrderStatusCommand, OrderDto>
{
    private readonly OrderService _orderService;

    public UpdateOrderStatusCommandHandler(OrderService orderService)
    {
        _orderService = orderService;
    }

    public async Task<OrderDto> Handle(UpdateOrderStatusCommand request, CancellationToken cancellationToken)
    {
        var order = await _orderService.GetByIdAsync(request.OrderId, cancellationToken)
            ?? throw new NotFoundException($"Order '{request.OrderId}' was not found.");

        var updated = await _orderService.ChangeStatusAsync(order, request.Status, cancellationToken);
        return OrderMapper.ToDto(updated);
    }
}
