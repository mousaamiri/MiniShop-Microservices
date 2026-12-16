using MassTransit;

using Payments.Api.Abstractions;

namespace Payments.Api.Infrastructure;

public class MassTransitEventPublisher(IPublishEndpoint publishEndpoint) : IEventPublisher
{
    public async Task PublishAsync<T>(T domainEvent, CancellationToken cancellationToken = default) where T : class
   => await publishEndpoint.Publish(domainEvent, cancellationToken);
}
