using Payments.Api.Abstractions;

namespace Payments.Api.Infrastructure;

public sealed class LoggingEventPublisher : IEventPublisher
{
    private readonly ILogger<LoggingEventPublisher> _logger;

    public LoggingEventPublisher(ILogger<LoggingEventPublisher> logger)
    {
        _logger = logger;
    }

    public Task PublishAsync<T>(T domainEvent, CancellationToken cancellationToken = default)
        where T : class
    {
        _logger.LogInformation("Domain event published: {EventType} {@DomainEvent}", typeof(T).Name, domainEvent);
        return Task.CompletedTask;
    }
}
