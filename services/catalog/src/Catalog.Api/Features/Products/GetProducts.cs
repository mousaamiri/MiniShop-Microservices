using Catalog.Api.Data;
using Catalog.Api.Dtos;
using Catalog.Api.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Api.Features.Products;

public record GetProductsQuery(int Page, int PageSize) : IRequest<ProductListDto>;

public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, ProductListDto>
{
    private readonly CatalogDbContext _dbContext;

    public GetProductsQueryHandler(CatalogDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<ProductListDto> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = Pagination.ClampPageSize(request.PageSize);

        var query = _dbContext.Products
            .AsNoTracking()
            .Where(product => product.IsActive)
            .OrderBy(product => product.CreatedAtUtc);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new ProductListDto(items.Select(ProductMapper.ToDto).ToList(), page, pageSize, totalCount);
    }
}
