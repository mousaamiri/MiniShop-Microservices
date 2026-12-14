using Identity.Api.Abstractions;

namespace Identity.Api.Infrastructure;

public class LoggingEventPublisher : IEventPublisher
{
    private readonly ILogger<LoggingEventPublisher> _logger;

    public LoggingEventPublisher(ILogger<LoggingEventPublisher> logger)
    {
        _logger = logger;
    }

    public Task PublishAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Domain event published: {EventType} {@DomainEvent}",
            domainEvent.GetType().Name,
            domainEvent);

        return Task.CompletedTask;
    }
}
