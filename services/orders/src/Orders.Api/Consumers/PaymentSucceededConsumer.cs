using MassTransit;

using MediatR;

using MiniShop.Contracts.Payments;

using Orders.Api.Entities;
using Orders.Api.Features.UpdateOrderStatus;

namespace Orders.Api.Consumers;

public class PaymentSucceededConsumer(IMediator mediator) : IConsumer<PaymentSucceeded>
{
    public async Task Consume(ConsumeContext<PaymentSucceeded> context)
    {
        var msg = context.Message;
        var command = new UpdateOrderStatusCommand(msg.OrderId, OrderStatus.Paid);
        await mediator.Send(command, context.CancellationToken);
    }
}
