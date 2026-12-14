using Catalog.Api.Abstractions;
using Serilog;

namespace Catalog.Api.Infrastructure;

public class LoggingEventPublisher : IEventPublisher
{
    public Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default) where TEvent : class
    {
        Log.Information("Published domain event {EventName}: {@Event}", typeof(TEvent).Name, @event);
        return Task.CompletedTask;
    }
}
