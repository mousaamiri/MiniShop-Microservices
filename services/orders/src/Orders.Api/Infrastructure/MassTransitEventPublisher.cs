using MassTransit;

using Orders.Api.Abstractions;

namespace Orders.Api.Infrastructure;

public class MassTransitEventPublisher(IPublishEndpoint publishEndpoint) : IEventPublisher
{
    public async Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken) where TEvent : class
        => await publishEndpoint.Publish(@event, cancellationToken);
}
