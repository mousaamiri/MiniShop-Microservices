using MassTransit;

using MediatR;

using MiniShop.Contracts.Payments;

using Orders.Api.Entities;
using Orders.Api.Features.UpdateOrderStatus;

namespace Orders.Api.Consumers;

public class PaymentFailedConsumer(IMediator mediator) : IConsumer<PaymentFailed>
{
    public async Task Consume(ConsumeContext<PaymentFailed> context)
    {
        var msg = context.Message;
        var command = new UpdateOrderStatusCommand(msg.OrderId, OrderStatus.Cancelled);
        await mediator.Send(command, context.CancellationToken);
    }
}
