using MassTransit;

using MediatR;

using Orders.Api.Events;

using Payments.Api.Features.CreatePayment;

namespace Payments.Api.Consumers;

public class OrderPlacedConsumers(IMediator mediator) : IConsumer<OrderPlaced>
{
    public async Task Consume(ConsumeContext<OrderPlaced> context)
    {
        var msg = context.Message;
        var command = new CreatePaymentCommand(msg.UserId, msg.OrderId, msg.TotalAmount);
        await mediator.Publish(command);
    }
}
