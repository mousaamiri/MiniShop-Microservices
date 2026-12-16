using MassTransit;

using MediatR;

using MiniShop.Contracts.Orders;

using Payments.Api.Features.CreatePayment;

namespace Payments.Api.Consumers;

public class OrderPlacedConsumer(IMediator mediator) : IConsumer<OrderPlaced>
{
    public async Task Consume(ConsumeContext<OrderPlaced> context)
    {
        var msg = context.Message;
        var command = new CreatePaymentCommand(msg.UserId, msg.OrderId, msg.TotalAmount);
        await mediator.Send(command, context.CancellationToken);
    }
}
