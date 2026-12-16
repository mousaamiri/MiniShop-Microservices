using Catalog.Api.Abstractions;

using MassTransit;

namespace Catalog.Api.Infrastructure;

public class MassTransitEventPublisher (IPublishEndpoint publishEndpoint): IEventPublisher
{
    public async Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default) where TEvent : class
    => await publishEndpoint.Publish(@event, cancellationToken);
}
