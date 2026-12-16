using Identity.Api.Abstractions;

using MassTransit;

namespace Identity.Api.Infrastructure;

public class MassTransitEventPublisher(IPublishEndpoint publishEndpoint) : IEventPublisher
{
    public async Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken) where TEvent : class
    => await publishEndpoint.Publish(@event, cancellationToken);
}
