using MassTransit;

using MediatR;

using Orders.Api.Entities;
using Orders.Api.Features.UpdateOrderStatus;

using Payments.Api.Events;

namespace Orders.Api.Consumers;

public class PaymentFailedConcumer(IMediator mediator) : IConsumer<PaymentFailed>
{
    public async Task Consume(ConsumeContext<PaymentFailed> context)
    {
        var msg = context.Message;
        var command = new UpdateOrderStatusCommand(msg.OrderId, OrderStatus.Cancelled);
        await mediator.Publish(command);
    }
}
