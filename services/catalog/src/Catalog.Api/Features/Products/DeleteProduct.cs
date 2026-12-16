using Catalog.Api.Abstractions;
using Catalog.Api.Data;
using MiniShop.Contracts.Catalog;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Api.Features.Products;

public record DeleteProductCommand(Guid Id) : IRequest<bool>;

public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, bool>
{
    private readonly CatalogDbContext _dbContext;
    private readonly IEventPublisher _eventPublisher;
    private readonly TimeProvider _timeProvider;

    public DeleteProductCommandHandler(
        CatalogDbContext dbContext,
        IEventPublisher eventPublisher,
        TimeProvider timeProvider)
    {
        _dbContext = dbContext;
        _eventPublisher = eventPublisher;
        _timeProvider = timeProvider;
    }

    public async Task<bool> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _dbContext.Products
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

        if (product is null)
        {
            return false;
        }

        if (!product.IsActive)
        {
            return true;
        }

        var now = _timeProvider.GetUtcNow().UtcDateTime;
        product.IsActive = false;
        product.UpdatedAtUtc = now;

        await _dbContext.SaveChangesAsync(cancellationToken);

        await _eventPublisher.PublishAsync(
            new ProductDeactivated(Guid.CreateVersion7(), now, product.Id),
            cancellationToken);

        return true;
    }
}
