using MassTransit;

using MediatR;

using Orders.Api.Entities;
using Orders.Api.Features.UpdateOrderStatus;

using Payments.Api.Events;

namespace Orders.Api.Consumers;

public class PaymentSucceededConcumer(IMediator mediator) : IConsumer<PaymentSucceeded>
{
    public async Task Consume(ConsumeContext<PaymentSucceeded> context)
    {
        var msg = context.Message;
        var command = new UpdateOrderStatusCommand(msg.OrderId, OrderStatus.Paid);
        await mediator.Publish(command);
    }
}
