using Catalog.Api.Abstractions;
using Catalog.Api.Data;
using Catalog.Api.Dtos;
using MiniShop.Contracts.Catalog;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Api.Features.Products;

public record UpdateProductCommand(Guid Id, string Name, string? Description, decimal Price, bool IsActive)
    : IRequest<ProductDto?>;

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, ProductDto?>
{
    private readonly CatalogDbContext _dbContext;
    private readonly IEventPublisher _eventPublisher;
    private readonly TimeProvider _timeProvider;

    public UpdateProductCommandHandler(
        CatalogDbContext dbContext,
        IEventPublisher eventPublisher,
        TimeProvider timeProvider)
    {
        _dbContext = dbContext;
        _eventPublisher = eventPublisher;
        _timeProvider = timeProvider;
    }

    public async Task<ProductDto?> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _dbContext.Products
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

        if (product is null)
        {
            return null;
        }

        var now = _timeProvider.GetUtcNow().UtcDateTime;
        product.Name = request.Name.Trim();
        product.Description = request.Description;
        product.Price = request.Price;
        product.IsActive = request.IsActive;
        product.UpdatedAtUtc = now;

        await _dbContext.SaveChangesAsync(cancellationToken);

        await _eventPublisher.PublishAsync(
            new ProductUpdated(Guid.CreateVersion7(), now, product.Id, product.Name, product.Price),
            cancellationToken);

        return ProductMapper.ToDto(product);
    }
}
