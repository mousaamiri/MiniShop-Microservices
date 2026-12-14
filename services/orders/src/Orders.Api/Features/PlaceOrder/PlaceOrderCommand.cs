using MediatR;
using Orders.Api.Dtos;
using Orders.Api.Services;

namespace Orders.Api.Features.PlaceOrder;

public sealed record PlaceOrderCommand(Guid UserId, IReadOnlyList<OrderLine> Lines) : IRequest<OrderDto>;

public class PlaceOrderCommandHandler : IRequestHandler<PlaceOrderCommand, OrderDto>
{
    private readonly OrderService _orderService;

    public PlaceOrderCommandHandler(OrderService orderService)
    {
        _orderService = orderService;
    }

    public async Task<OrderDto> Handle(PlaceOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _orderService.PlaceOrderAsync(request.UserId, request.Lines, cancellationToken);
        return OrderMapper.ToDto(order);
    }
}
