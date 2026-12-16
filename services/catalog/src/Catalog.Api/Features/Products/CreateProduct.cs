using Catalog.Api.Abstractions;
using Catalog.Api.Data;
using Catalog.Api.Dtos;
using Catalog.Api.Entities;
using MiniShop.Contracts.Catalog;
using MediatR;

namespace Catalog.Api.Features.Products;

public record CreateProductCommand(string Name, string? Description, decimal Price) : IRequest<ProductDto>;

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, ProductDto>
{
    private readonly CatalogDbContext _dbContext;
    private readonly IEventPublisher _eventPublisher;
    private readonly TimeProvider _timeProvider;

    public CreateProductCommandHandler(
        CatalogDbContext dbContext,
        IEventPublisher eventPublisher,
        TimeProvider timeProvider)
    {
        _dbContext = dbContext;
        _eventPublisher = eventPublisher;
        _timeProvider = timeProvider;
    }

    public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var now = _timeProvider.GetUtcNow().UtcDateTime;
        var product = new Product
        {
            Id = Guid.CreateVersion7(),
            Name = request.Name.Trim(),
            Description = request.Description,
            Price = request.Price,
            IsActive = true,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        _dbContext.Products.Add(product);
        await _dbContext.SaveChangesAsync(cancellationToken);

        await _eventPublisher.PublishAsync(
            new ProductCreated(Guid.CreateVersion7(), now, product.Id, product.Name, product.Price),
            cancellationToken);

        return ProductMapper.ToDto(product);
    }
}
